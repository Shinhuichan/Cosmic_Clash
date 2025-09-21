// Drag3D.cs
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider))]
public class Drag3D : MonoBehaviour
{
    public enum PlaneMode
    {
        GroundY,     // y = planeHeight 인 수평 바닥 평면
        CustomPlane, // customPlaneNormal / planeHeight 로 정의한 평면
        CameraPlane  // 카메라를 바라보는 화면 평면(잡은 시점의 깊이에 맞춤)
    }

    [Header("Plane")]
    public PlaneMode planeMode = PlaneMode.GroundY;
    public float planeHeight = 0f;              // GroundY / CustomPlane 용
    public Vector3 customPlaneNormal = Vector3.up; // CustomPlane 법선
    public float cameraPlaneDepth = 3f;         // CameraPlane: 카메라 앞 거리

    [Header("Options")]
    public bool ignoreWhenOverUI = true;        // UI 위에선 드래그 시작 안 함
    public bool lockX = false, lockY = true, lockZ = false; // 이동 축 고정 (기본 Y 고정)
    public bool useGridSnap = false;
    public float gridSize = 0.5f;

    [Tooltip("이동을 제한할 AABB(로컬 기준). 사용하지 않으려면 useBoundsLimit = false.")]
    public bool useBoundsLimit = false;
    public Bounds localLimitBounds = new Bounds(Vector3.zero, new Vector3(10, 10, 10));

    [Header("Raycast")]
    public Camera cam;              // 비워두면 Camera.main
    public LayerMask raycastMask = ~0; // OnMouseDown을 쓰면 무시됨. Raycast 모드로 바꾸고 싶으면 사용.

    // 내부 상태
    bool dragging;
    Vector3 grabOffset;             // 잡은 순간: 오브젝트 중심 - 히트 지점(평면상)
    float grabbedDepth;             // CameraPlane용
    Plane dragPlane;

    void Awake()
    {
        if (!cam) cam = Camera.main;
    }

    // OnMouseDown/Up은 Collider 필요. (간단하고 안정적)
    void OnMouseDown()
    {
        if (ignoreWhenOverUI && EventSystem.current && EventSystem.current.IsPointerOverGameObject())
            return;

        if (cam == null) return;

        // 드래그 평면 구성
        dragPlane = BuildPlane();

        // 레이-평면 교차로 '잡은 위치' 계산
        var ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!dragPlane.Raycast(ray, out var dist)) return;

        var hitPoint = ray.GetPoint(dist);

        // 오브젝트 기준 오프셋 저장 (잡은 지점을 유지하기 위함)
        grabOffset = transform.position - hitPoint;

        // CameraPlane일 때는 깊이 고정값을 기록 (시작 시점의 카메라-오브젝트 거리)
        if (planeMode == PlaneMode.CameraPlane)
        {
            grabbedDepth = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);
        }

        dragging = true;
    }

    void OnMouseUp()
    {
        dragging = false;
    }

    void Update()
    {
        if (!dragging || cam == null) return;

        // 드래그 중 평면 재계산(특히 CameraPlane은 카메라가 움직일 수 있으므로)
        dragPlane = BuildPlane();

        var ray = cam.ScreenPointToRay(Input.mousePosition);
        if (!dragPlane.Raycast(ray, out var dist)) return;

        var planePoint = ray.GetPoint(dist);
        var target = planePoint + grabOffset;

        // 축 고정 적용
        var p = transform.position;
        var newPos = new Vector3(
            lockX ? p.x : target.x,
            lockY ? p.y : target.y,
            lockZ ? p.z : target.z
        );

        // 그리드 스냅
        if (useGridSnap && gridSize > 0f)
        {
            if (!lockX) newPos.x = Mathf.Round(newPos.x / gridSize) * gridSize;
            if (!lockY) newPos.y = Mathf.Round(newPos.y / gridSize) * gridSize;
            if (!lockZ) newPos.z = Mathf.Round(newPos.z / gridSize) * gridSize;
        }

        // 경계 제한 (로컬 기준 Bounds → 월드로 변환해 제한)
        if (useBoundsLimit)
        {
            // 간단 버전: 경계의 중심을 기준으로 월드 AABB 구축
            var centerW = transform.parent ? transform.parent.TransformPoint(localLimitBounds.center) : localLimitBounds.center;
            var ext = localLimitBounds.extents;
            var minW = centerW - ext;
            var maxW = centerW + ext;

            newPos.x = Mathf.Clamp(newPos.x, minW.x, maxW.x);
            newPos.y = Mathf.Clamp(newPos.y, minW.y, maxW.y);
            newPos.z = Mathf.Clamp(newPos.z, minW.z, maxW.z);
        }

        transform.position = newPos;
    }

    Plane BuildPlane()
    {
        switch (planeMode)
        {
            case PlaneMode.GroundY:
                return new Plane(Vector3.up, Vector3.up * planeHeight);

            case PlaneMode.CustomPlane:
                var n = customPlaneNormal.sqrMagnitude > 0.0001f ? customPlaneNormal.normalized : Vector3.up;
                return new Plane(n, n * planeHeight);

            case PlaneMode.CameraPlane:
                // 카메라 앞쪽으로 일정 깊이의 평면 (깊이는 처음 잡았을 때 기준 유지)
                var forward = cam.transform.forward;
                var origin = cam.transform.position + forward * (grabbedDepth > 0 ? grabbedDepth : cameraPlaneDepth);
                return new Plane(forward, origin);

            default:
                return new Plane(Vector3.up, Vector3.zero);
        }
    }
}
