using System;
using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(menuName = "Card/CardData")]
public class CardSO : ScriptableObject
{
    public string cardName;
    public int damage;
    public int coolTime;
    public Rarity rarity;
    [CanBeNull] public string effect;//일반 효과(출혈 등)
    [CanBeNull] public string elementEffect;//원소 효과
    public string description;
    public Sprite sprite;
    
}

class EffectDescriptionClass
{
    [Header("일반 효과/디버프")]
    public string bleeding;
    public string thornDefense;
    public string additionalDamage;
}

public enum Rarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}