using System.Collections.Generic;
using UnityEngine;

public class Enemy : Character
{
    //총 6턴씩 순환하게 만들기 위해 Dictionary로 만들어 key % 6 으로 순환하게 제작
    public Dictionary<int, bool[]> enemyCardsMap =  new Dictionary<int, bool[]>();

    void Awake()
    {
        
        bool[][] patterns =
        {
            EnemyCardMap.firstCardsMap,
            EnemyCardMap.secondCardsMap,
            EnemyCardMap.thirdCardsMap,
            EnemyCardMap.fourthCardsMap,
            EnemyCardMap.fifthCardsMap,
            EnemyCardMap.sixthCardsMap
        };
        for (int i = 0; i < 6; i++)
        {
            enemyCardsMap.Add(i, patterns[i]);
        }
    }
    
    
}

struct EnemyCardMap
{
    //bool값으로 해서 GameManager에 넘켜 다시 CardDeploymentSlot의 isEnemyCardDeployed를 ture로 바꿔 재치 못하게 설정
    public static bool[] firstCardsMap = { false, true, false, true};//false가 플레이어 배치, true가 적 배치
    public static bool[] secondCardsMap = { true, false, false, true};
    public static bool[] thirdCardsMap = { false, false, true, true};
    public static bool[] fourthCardsMap = { false, true, true, false};
    public static bool[] fifthCardsMap = { true, false, true, false};
    public static bool[] sixthCardsMap = { true, true, false, false};
}
