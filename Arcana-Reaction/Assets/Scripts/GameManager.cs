using System.Collections.Generic;
using  UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour//게임 진행 관련해서 작성
{
    private Queue<CardSO> arrangeCard = new Queue<CardSO>();
    [SerializeField] private CharacterSO[] enemys;
    [SerializeField] private Image[] cardDeploymentArea = new Image[4];
    
    private bool[] enemyCardMap = new bool[4];
    
    public static GameManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TurnStart()
    {
//        enemyCardMap =   
    }

    public CharacterSO FacingEmeny()
    {
        int randomEnemy = Random.Range(0, enemys.Length);
        return enemys[randomEnemy];
    }

}