using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardClickIntercation : MonoBehaviour
{
    [SerializeField] private Image InfoUI;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private TextMeshProUGUI effectDescription;
    [SerializeField] private TextMeshProUGUI elementDescription;
    public void ShowCardInfo(CardSO cardSO, Vector2 position)
    {
        description.text = cardSO.description;
        
        if(cardSO.effect != null)
            effectDescription.text = cardSO.effect;
        if(cardSO.elementEffect != null)
            elementDescription.text = cardSO.elementEffect;
        InfoUI.gameObject.transform.position = position;
    }
    
}
