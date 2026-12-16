using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GameObject infoUI;
    
    public void CreateCardInfoUI(CardSO cardSo)
    {
        if(infoUI == null)
            infoUI = ObjectPooling.Instance.GetObject("UI");//카드 정보를 알려주는 UI가 없다면 풀에서 꺼내옴
       
        if(infoUI.TryGetComponent(out CardClickIntercation cardClickIntercation))
            cardClickIntercation.ShowCardInfo(cardSo);
    }

    public void ReturnInfoUI()
    {
        ObjectPooling.Instance.ReturnObject("UI", infoUI);//없앨때 사용
    }

    public void ShowWinUI()
    {
        
    }
}