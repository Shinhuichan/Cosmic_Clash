using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

#region Data Models (변경 없음)
[System.Serializable]
public struct TextTool { public string textName; public TextMeshProUGUI text; }
[System.Serializable]
public struct ImageTool { public string imageName; public Image image; }
[System.Serializable]
public struct ButtonTool { public string buttonName; public Button button; }

[System.Serializable]
public struct UITool
{
    public string uiName;               // 그룹 이름(필수, 중복 불가)
    public List<TextTool>   text;
    public List<ImageTool>  image;
    public List<ButtonTool> button;
}
#endregion

public class UIManager : SingletonBehaviour<UIManager>
{
    protected override bool IsDontDestroy() => true;

    [Header("Register UI in Inspector (그룹 단위 등록)")]
    [SerializeField] private List<UITool> ui;

    // 그룹 → (요소 이름 → 컴포넌트)
    private class GroupMaps
    {
        public readonly Dictionary<string, TextMeshProUGUI> texts  = new();
        public readonly Dictionary<string, Image>           images = new();
        public readonly Dictionary<string, Button>          buttons= new();
    }

    private readonly Dictionary<string, GroupMaps> _groups = new();

    protected override void Awake()
    {
        base.Awake();
        _groups.Clear();

        if (ui == null) return;

        foreach (var group in ui)
        {
            if (string.IsNullOrEmpty(group.uiName))
            {
                Debug.LogWarning("[UIManager] uiName이 비었습니다. 이 그룹은 스킵됩니다.");
                continue;
            }
            if (_groups.ContainsKey(group.uiName))
            {
                Debug.LogWarning($"[UIManager] uiName '{group.uiName}' 이(가) 중복됩니다. 이 그룹은 스킵됩니다.");
                continue;
            }

            var maps = new GroupMaps();
            _groups[group.uiName] = maps;

            // Text
            if (group.text != null)
            {
                foreach (var t in group.text)
                {
                    if (string.IsNullOrEmpty(t.textName) || t.text == null) continue;
                    maps.texts[t.textName] = t.text; // 그룹 내 중복은 마지막 것이 덮어씀
                }
            }
            // Image
            if (group.image != null)
            {
                foreach (var im in group.image)
                {
                    if (string.IsNullOrEmpty(im.imageName) || im.image == null) continue;
                    maps.images[im.imageName] = im.image;
                }
            }
            // Button
            if (group.button != null)
            {
                foreach (var bt in group.button)
                {
                    if (string.IsNullOrEmpty(bt.buttonName) || bt.button == null) continue;
                    maps.buttons[bt.buttonName] = bt.button;
                }
            }
        }
    }

    // ===== 그룹 존재 여부 =====
    public bool HasGroup(string group) => _groups.ContainsKey(group);

    // ===== Text API =====
    public TextMeshProUGUI GetText(string group, string name)
        => _groups.TryGetValue(group, out var g) && g.texts.TryGetValue(name, out var t) ? t : null;

    public bool TrySetText(string group, string name, string value)
    {
        var tmp = GetText(group, name);
        if (tmp != null) { tmp.text = value; return true; }
        Debug.LogWarning($"[UIManager] Text not found: {group}.{name}");
        return false;
    }

    public bool TrySetTextColor(string group, string name, Color color)
    {
        var tmp = GetText(group, name);
        if (tmp != null) { tmp.color = color; return true; }
        Debug.LogWarning($"[UIManager] Text not found for color: {group}.{name}");
        return false;
    }

    // ===== Image API =====
    public Image GetImage(string group, string name)
        => _groups.TryGetValue(group, out var g) && g.images.TryGetValue(name, out var i) ? i : null;

    public bool TrySetSprite(string group, string name, Sprite sprite, bool preserveNativeSize = false)
    {
        var img = GetImage(group, name);
        if (img != null) { img.sprite = sprite; if (preserveNativeSize) img.SetNativeSize(); return true; }
        Debug.LogWarning($"[UIManager] Image not found: {group}.{name}");
        return false;
    }

    public bool TrySetImageColor(string group, string name, Color color)
    {
        var img = GetImage(group, name);
        if (img != null) { img.color = color; return true; }
        Debug.LogWarning($"[UIManager] Image not found for color: {group}.{name}");
        return false;
    }

    // ===== Button API =====
    public Button GetButton(string group, string name)
        => _groups.TryGetValue(group, out var g) && g.buttons.TryGetValue(name, out var b) ? b : null;

    public bool TrySetInteractable(string group, string name, bool interactable)
    {
        var b = GetButton(group, name);
        if (b != null) { b.interactable = interactable; return true; }
        Debug.LogWarning($"[UIManager] Button not found: {group}.{name}");
        return false;
    }

    public bool TrySetOnClick(string group, string name, UnityAction action, bool clear = true)
    {
        var b = GetButton(group, name);
        if (b != null)
        {
            if (clear) b.onClick.RemoveAllListeners();
            if (action != null) b.onClick.AddListener(action);
            return true;
        }
        Debug.LogWarning($"[UIManager] Button not found for onClick: {group}.{name}");
        return false;
    }

    // ===== Common Active Toggle =====
    public bool TrySetActive(string group, string name, bool active)
    {
        if (_groups.TryGetValue(group, out var g))
        {
            if (g.texts.TryGetValue(name, out var t)) { t.gameObject.SetActive(active); return true; }
            if (g.images.TryGetValue(name, out var i)) { i.gameObject.SetActive(active); return true; }
            if (g.buttons.TryGetValue(name, out var b)) { b.gameObject.SetActive(active); return true; }
        }
        Debug.LogWarning($"[UIManager] UI element not found for active toggle: {group}.{name}");
        return false;
    }

    // ===== 편의 오버로드: "Group.Key" 또는 "Group/Key" 한 문자열로 =====
    public TextMeshProUGUI GetText(string compositeKey)
    {
        if (TrySplitKey(compositeKey, out var g, out var n)) return GetText(g, n);
        return null;
    }
    public Image  GetImage(string compositeKey)
    {
        if (TrySplitKey(compositeKey, out var g, out var n)) return GetImage(g, n);
        return null;
    }
    public Button GetButton(string compositeKey)
    {
        if (TrySplitKey(compositeKey, out var g, out var n)) return GetButton(g, n);
        return null;
    }

    public bool TrySetText(string compositeKey, string value)
        => TrySplitKey(compositeKey, out var g, out var n) && TrySetText(g, n, value);

    public bool TrySetImageColor(string compositeKey, Color color)
        => TrySplitKey(compositeKey, out var g, out var n) && TrySetImageColor(g, n, color);

    public bool TrySetInteractable(string compositeKey, bool interactable)
        => TrySplitKey(compositeKey, out var g, out var n) && TrySetInteractable(g, n, interactable);

    public bool TrySetOnClick(string compositeKey, UnityAction action, bool clear = true)
        => TrySplitKey(compositeKey, out var g, out var n) && TrySetOnClick(g, n, action, clear);

    public bool TrySetActive(string compositeKey, bool active)
        => TrySplitKey(compositeKey, out var g, out var n) && TrySetActive(g, n, active);

    private static bool TrySplitKey(string key, out string group, out string name)
    {
        group = name = null;
        if (string.IsNullOrEmpty(key)) return false;

        int dot = key.IndexOf('.');
        int slash = key.IndexOf('/');
        int sep = (dot >= 0 && slash >= 0) ? Mathf.Min(dot, slash) : Mathf.Max(dot, slash);
        if (sep <= 0) return false;

        group = key.Substring(0, sep);
        name  = key.Substring(sep + 1);
        return !string.IsNullOrEmpty(group) && !string.IsNullOrEmpty(name);
    }
}