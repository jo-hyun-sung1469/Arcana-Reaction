using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(menuName = "Card/CardData")]
public class CardSO : ScriptableObject
{
    public string cardName;
    public int damage;
    public int coolTime;
    [CanBeNull] public string effect;//일반 효과(출혈 등)
    [CanBeNull] public string elementEffect;//원소 효과
    public string description;
    public Sprite sprite;
    
}

