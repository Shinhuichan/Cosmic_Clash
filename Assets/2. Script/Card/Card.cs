using UnityEngine;
using CustomInspector;
using TMPro;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    [Header("Data Setep")]
    [ReadOnly] public CardData cardData;

    [Header("UI Setup")]
    [SerializeField] private Image cardImage;
    [SerializeField] private TextMeshProUGUI power;

    /// <summary>
    /// Card의 Data를 할당해준다.
    /// </summary>
    public void SetData(CardData data)
    {
        cardData = data;
        if (cardImage) cardImage.sprite = cardData.cardSprite;
        if (power) power.text = cardData.power.ToString();
    }
}