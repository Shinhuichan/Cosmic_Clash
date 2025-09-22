// TurnUI.cs — UIManager 그룹 접근 버전
using UnityEngine;
using TMPro;

public class TurnUI : MonoBehaviour
{
    [Header("UIManager 그룹/키")]
    [SerializeField] private string group = "TurnUI";   // UIManager의 uiName
    [SerializeField] private string labelKey = "TurnText"; // 그룹 안의 요소 이름

    [Header("표시 문자열")]
    [SerializeField] private string undecidedText = "???";
    [SerializeField] private string firstText     = "선 공";
    [SerializeField] private string secondText    = "후 공";

    [Header("무결정 깜빡임")]
    [SerializeField] private bool blinkEnabled = true;
    [SerializeField] private float blinkDuration = 0.8f;
    [SerializeField, Range(0f, 1f)] private float blinkMinAlpha = 0.35f;
    [SerializeField, Range(0f, 1f)] private float blinkMaxAlpha = 1f;

    [Header("옵션: 살짝 스케일 펌핑")]
    [SerializeField] private bool pulseScale = false;
    [SerializeField, Range(0f, 0.25f)] private float pulseAmount = 0.08f;

    private TextMeshProUGUI label;
    private Color _origColor;
    private Vector3 _origScale;

    private void Start() => StartCoroutine(InitAndRun());

    private System.Collections.IEnumerator InitAndRun()
    {
        // UIManager 준비 대기
        while (UIManager.I == null) yield return null;

        label = UIManager.I.GetText(group, labelKey);
        if (label == null)
        {
            Debug.LogWarning($"[TurnUI] '{group}.{labelKey}' 텍스트를 찾지 못했습니다.");
            yield break;
        }

        _origColor = label.color;
        _origScale = label.rectTransform.localScale;

        SetText(undecidedText);
        StartCoroutine(TurnCheckLoop());
        if (blinkEnabled) StartCoroutine(BlinkLoop());
    }

    private System.Collections.IEnumerator TurnCheckLoop()
    {
        var wait = new WaitForSeconds(1f);

        while (true)
        {
            if (GameManager.I == null)
            {
                SetText(undecidedText);
                yield return wait;
                continue;
            }

            if (!GameManager.I.IsTurnDecided)
            {
                SetText(undecidedText);
            }
            else
            {
                var t = GameManager.I.CurrentTurn;
                SetText(t == GameManager.TurnOrder.PlayerFirst ? firstText : secondText);
                break; // 결정되면 종료
            }

            yield return wait;
        }

        StopBlinkAndRestore();
    }

    private System.Collections.IEnumerator BlinkLoop()
    {
        float t = 0f;
        while (GameManager.I == null || !GameManager.I.IsTurnDecided)
        {
            t += Time.unscaledDeltaTime / blinkDuration;
            float pingpong = Mathf.PingPong(t, 1f);
            float a = Mathf.Lerp(blinkMinAlpha, blinkMaxAlpha, pingpong);

            var c = label.color; c.a = a; label.color = c;

            if (pulseScale)
            {
                float s = 1f + (pingpong - 0.5f) * 2f * pulseAmount; // 1±pulseAmount
                label.rectTransform.localScale = _origScale * s;
            }
            yield return null;
        }
        StopBlinkAndRestore();
    }

    private void StopBlinkAndRestore()
    {
        label.color = new Color(_origColor.r, _origColor.g, _origColor.b, 1f);
        label.rectTransform.localScale = _origScale;
    }

    private void SetText(string s) { if (label != null && label.text != s) label.text = s; }
}