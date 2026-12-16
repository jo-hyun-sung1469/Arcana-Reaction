using System;
using System.Collections.Generic;
using UnityEngine;

//카드는 종류별로가 아닌 공통 오브젝트를 생성후 붙이는 식으로 제작
//UI는 다른점 없음
public class ObjectPooling : MonoBehaviour
{
    [NonSerialized] private Dictionary<string, Queue<GameObject>> _objectPool = new Dictionary<string, Queue<GameObject>>();
    [SerializeField] private GameObject poolCardItem;
    [SerializeField] private int cardCnt = 30;
    [SerializeField] private Canvas cardInfoUIItem;
    [SerializeField] private int infoUICnt = 2;

    public static ObjectPooling Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    public void Start()
    {
        CreatePool();
    }

    private void CreatePool()//종류 상관 없이 생성
    {
        _objectPool.Add("Card", new Queue<GameObject>());
        _objectPool.Add("UI", new Queue<GameObject>());
        for (int i = 0; i < cardCnt; i++)
        {
            GameObject obj = Instantiate(poolCardItem);
            obj.SetActive(false);
            _objectPool["Card"].Enqueue(obj);
        }

        for (int i = 0; i < infoUICnt; i++)
        {
            Canvas ui = Instantiate(cardInfoUIItem);
            ui.worldCamera = Camera.main;
            ui.gameObject.SetActive(false);
            _objectPool["UI"].Enqueue(ui.gameObject);
        }
    }

    public GameObject GetObject(string key)
    {
        if (_objectPool.ContainsKey(key))
        {
            if (_objectPool[key].Count > 0)
            {
                GameObject obj = _objectPool[key].Dequeue();
                obj.SetActive(true);
                return obj;
            }
            else
            {
                switch (key)
                {
                    case "Card" : GameObject obj = Instantiate(poolCardItem); return obj;
                    case "UI" : Canvas ui = Instantiate(cardInfoUIItem); ui.worldCamera = Camera.main; return ui.gameObject;
                    default : Debug.Log("Key는 존재하지만 반환할 값이 없습니다"); return null;
                }
            }
        }
        else
        {
            Debug.Log($"key값을 가진 Queue가 없습니다 {key}");   
            return null;
        }
    }
    
    public void ReturnObject(string key, GameObject obj)
    {
        if (_objectPool.ContainsKey(key))
        {
            obj.SetActive(false);
            _objectPool[key].Enqueue(obj);
        }
    }
}
    