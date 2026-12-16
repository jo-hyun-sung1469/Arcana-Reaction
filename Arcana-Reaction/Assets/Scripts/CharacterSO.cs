using UnityEngine;

[CreateAssetMenu(menuName = "Character/Character")]
public class CharacterSO : ScriptableObject
{
    public int hp;
    public int maxHp;
    public int slowdown;//슬라이더와 연결할 필드
    public int buffDuration;
    public int debuffDuration;
}