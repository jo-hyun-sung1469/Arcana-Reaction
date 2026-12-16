using UnityEngine;

public class Character : MonoBehaviour, IDamageable
{
    public CharacterSO character;
    public IEffect[] effect = new IEffect[2];//버프/디버프
    private int hp;
    
    
    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Dead();
        }
    }

    public void Dead()
    {
        //죽으면 보상 UI 생성 턴 진행 중에 죽으면 부여된 효과 제거 및 턴 진행 정지 후 보상UI 생성
    }
}