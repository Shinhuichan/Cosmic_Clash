using UnityEngine;
using System.Collections.Generic;

public class CardManager : SingletonBehaviour<CardManager>
{
    protected override bool IsDontDestroy() => false;

    [Header("Data")]
    public List<TribeData> tribes;

    [Header("Prefab/Parent")]
    public GameObject cardPrefab;

    [Tooltip("Tribe 인덱스별 카드가 생성될 부모(옵션). tribes.Count와 길이를 맞추면 1:1 매핑됨.")]
    public List<Transform> cardParents;

    public Transform fallbackParent;

    [Header("Limits (Optional)")]
    [Tooltip("각 CardData 당 최대 생성 개수 (0 이하면 무제한)")]
    public int maxPerCard = 0;

    protected override void Awake()
    {
        base.Awake();

        if (tribes == null || tribes.Count == 0)
            Debug.LogWarning("[CardManager] Tribe 리스트가 비었거나 null입니다.");

        if (cardPrefab == null)
            Debug.LogError("[CardManager] Card Prefab이 null입니다.");

        if (cardParents != null && cardParents.Count > 0 && cardParents.Count != tribes.Count)
            Debug.LogWarning($"[CardManager] cardParents.Count({cardParents.Count}) != tribes.Count({tribes.Count}). " +
                             "부모가 지정되지 않은 트라이브는 fallbackParent 또는 씬 루트에 생성됩니다.");
    }

    private void Start()
    {
        GenerateAllCards();
    }

    /// <summary>
    /// 모든 Tribe의 usingDeck을 돌며 카드를 생성하고 데이터 바인딩
    /// </summary>
    public void GenerateAllCards()
    {
        if (cardPrefab == null || tribes == null) return;

        for (int i = 0; i < tribes.Count; i++)
            GenerateCardsForTribe(i);
    }

    /// <summary>
    /// 특정 인덱스의 Tribe만 생성 (CardData.count 반영)
    /// </summary>
    public void GenerateCardsForTribe(int tribeIndex)
    {
        if (cardPrefab == null || tribes == null) return;
        if (tribeIndex < 0 || tribeIndex >= tribes.Count) return;

        var tribe = tribes[tribeIndex];
        if (tribe == null || tribe.usingDeck == null || tribe.usingDeck.Count == 0) return;

        var parent = GetParentForIndex(tribeIndex);

        foreach (var data in tribe.usingDeck)
        {
            // count 검증
            int targetCount = data.count;
            if (targetCount <= 0) continue; // 0 또는 음수면 생성 안 함
            if (maxPerCard > 0) targetCount = Mathf.Min(targetCount, maxPerCard);

            for (int i = 0; i < targetCount; i++)
            {
                var go = Instantiate(cardPrefab, parent);
                var card = go.GetComponent<Card>();
                if (card == null)
                {
                    Debug.LogError("[CardManager] 생성된 프리팹에 Card 스크립트가 없습니다.");
                    Destroy(go);
                    break;
                }
                card.SetData(data);
            }
        }
    }

    /// <summary>
    /// tribeIndex에 해당하는 부모 Transform 반환
    /// 우선순위: cardParents[tribeIndex] → fallbackParent → null(씬 루트)
    /// </summary>
    private Transform GetParentForIndex(int tribeIndex)
    {
        if (cardParents != null && tribeIndex >= 0 && tribeIndex < cardParents.Count)
        {
            var t = cardParents[tribeIndex];
            if (t != null) return t;
        }
        if (fallbackParent != null) return fallbackParent;
        return null;
    }
}
