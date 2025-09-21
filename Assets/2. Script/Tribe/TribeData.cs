using UnityEngine;
using System.Collections.Generic;
using CustomInspector;

public enum TribeType
{
    Frioz = 0,
    Timet,
    Illia,
    Ghilliaeh
}

[System.Serializable]
public struct CardData
{
    [Preview] public Sprite cardSprite;
    public int power;
    public int count;
}

[CreateAssetMenu(fileName = "TribeData", menuName = "Tribe")]
public class TribeData : ScriptableObject
{
    public TribeType tribeName;
    public List<CardData> usingDeck;
    [TextArea(5, 8)] public string story;
    [TextArea(5, 8)] public string description;
}