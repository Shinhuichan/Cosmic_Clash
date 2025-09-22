// TribeUI.cs — 버튼/라벨을 UIManager의 그룹에서 조회
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TribeUI : MonoBehaviour
{
    [System.Serializable]
    public struct TribeEntry
    {
        public TribeType type;
        public string buttonKey; // 그룹 안 버튼 이름
        public string labelKey;  // (선택) 그룹 안 라벨 이름
    }

    [Header("UIManager 그룹 이름")]
    [SerializeField] private string group = "TribeUI";

    [Header("Tribe 엔트리(버튼/라벨 키)")]
    [SerializeField] private List<TribeEntry> tribes;

    [Header("선택 완료 시 비활성 색상")]
    [SerializeField] private Color disabledColor = new(0.3f, 0.3f, 0.3f);
    [SerializeField] private Color disabledTextColor = new(0.7f, 0.7f, 0.7f);

    [Header("선택 끝난 뒤 숨길 루트(선택)")]
    [SerializeField] private GameObject panelRoot;

    private readonly Dictionary<TribeType, Button> _btn = new();
    private readonly Dictionary<TribeType, TextMeshProUGUI> _lbl = new();

    private void OnEnable() => StartCoroutine(BindAfterUIReady());

    private System.Collections.IEnumerator BindAfterUIReady()
    {
        while (UIManager.I == null) yield return null; // UIManager 준비 대기
        yield return null;                              // 한 프레임 여유

        _btn.Clear(); _lbl.Clear();

        foreach (var e in tribes)
        {
            var b = UIManager.I.GetButton(group, e.buttonKey);
            if (b == null)
            {
                Debug.LogWarning($"[TribeUI] Button not found: {group}.{e.buttonKey}");
                continue;
            }
            _btn[e.type] = b;
            b.onClick.RemoveAllListeners();
            var captured = e.type;
            b.onClick.AddListener(() => OnClickTribe(captured));

            if (!string.IsNullOrEmpty(e.labelKey))
            {
                var t = UIManager.I.GetText(group, e.labelKey);
                if (t) _lbl[e.type] = t;
            }
        }

        // 후공이면 AI가 먼저 선택
        if (GameManager.I != null && GameManager.I.IsTurnDecided && !GameManager.I.human.isFirst)
            AIPickFirst();

        RefreshInteractable();
    }

    private void OnClickTribe(TribeType t)
    {
        if (GameManager.I == null) return;
        if (!GameManager.I.IsTribeSelectable(t)) return;

        GameManager.I.SetHumanTribe(t);
        SetDisabledVisual(t);

        if (!GameManager.I.ai.hasTribe) AIPickRemaining();

        TryCloseWhenDone();
    }

    private void AIPickFirst()
    {
        if (GameManager.I == null || GameManager.I.ai.hasTribe) return;
        var pick = GetRandomAvailable();
        GameManager.I.SetAITribe(pick);
        SetDisabledVisual(pick);
    }

    private void AIPickRemaining()
    {
        var pick = GetRandomAvailable();
        GameManager.I.SetAITribe(pick);
        SetDisabledVisual(pick);
    }

    private TribeType GetRandomAvailable()
    {
        var list = new List<TribeType>();
        foreach (var e in tribes)
            if (GameManager.I.IsTribeSelectable(e.type))
                list.Add(e.type);

        if (list.Count == 0) return TribeType.Frioz;
        return list[Random.Range(0, list.Count)];
    }

    private void SetDisabledVisual(TribeType t)
    {
        if (_btn.TryGetValue(t, out var b))
        {
            b.interactable = false;
            var colors = b.colors; colors.disabledColor = disabledColor; b.colors = colors;
        }
        if (_lbl.TryGetValue(t, out var l)) l.color = disabledTextColor;
    }

    private void RefreshInteractable()
    {
        foreach (var e in tribes)
        {
            bool available = GameManager.I == null || GameManager.I.IsTribeSelectable(e.type);
            if (_btn.TryGetValue(e.type, out var b)) b.interactable = available;
            if (!available) SetDisabledVisual(e.type);
        }
    }

    private void TryCloseWhenDone()
    {
        if (GameManager.I == null) return;
        if (GameManager.I.human.hasTribe && GameManager.I.ai.hasTribe)
            (panelRoot ? panelRoot : gameObject).SetActive(false);
    }
}