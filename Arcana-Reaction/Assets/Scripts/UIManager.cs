using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GameObject _infoUI;
    
    public void CreateCardInfoUI(CardSO cardSo, Vector2 position)
    {
        CreateCardInfoUI(cardSo, (Vector3)position);
    }

    public void CreateCardInfoUI(CardSO cardSo, Vector3 position)
    {
        if (cardSo == null || ObjectPooling.Instance == null)
        {
            return;
        }

        if (_infoUI == null)
        {
            _infoUI = ObjectPooling.Instance.GetObject("UI");
        }

        if (_infoUI != null && _infoUI.TryGetComponent(out CardClickInteraction cardClickInteraction))
        {
            cardClickInteraction.ShowCardInfo(cardSo, position);
        }
    }

    public void ReturnInfoUI()
    {
        if (_infoUI == null)
        {
            return;
        }

        ObjectPooling.Instance.ReturnObject("UI", _infoUI);
        _infoUI = null;
    }

    public void ShowWinUI()
    {
        
    }
}
