using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider2D))]//12/14~15
public class CardDeploymentSlot : MonoBehaviour
{
    private Sprite _cardSprite;
    private bool _isCreatedCard = false;//풀에서 카드를 이미 가져왔는지에 대한 여부   
    private GameObject _childCardPrefab = null;//배치된건 없기에 null로 초기화
    private bool isDeployed = false;//카드가 배치되었는지 확인
    private bool isEnemyCardDeployed = false;//적군의 카드가 배치되었는지 여부 / 적군의 카드가 배치되어 있으면 상호작용 제한
    public bool IsDeployed { get; set; }
    public bool IsEnemyCardDeployed { get; set; }

    public void OnDeployCard(GameObject cardObject)
    {
        if(!_isCreatedCard){
            _childCardPrefab = ObjectPooling.Instance.GetObject("Card");//카드 오브젝트를 풀에서 가져옴
            _childCardPrefab.transform.SetParent(transform);//카드 오브젝트의 부모를 이 스크립트의 오브젝트로 만들고
            _childCardPrefab.transform.localPosition = Vector3.zero;//위치는 (0, 0, 0)
            _childCardPrefab.transform.localScale = Vector3.one;
            _isCreatedCard = true;//중복 생성 제한 및 재사용을 위해서
        }
        
        if (cardObject.TryGetComponent(out Card card) && _childCardPrefab.TryGetComponent(out Card cardPrefab))
        {
            cardPrefab.cardSo = card.cardSo;//_childCardPrefab의 cardSo필드를 cardObject의 cardSo필드로 변경
            _childCardPrefab.GetComponent<SpriteRenderer>().sprite = cardPrefab.cardSo.sprite;//스프라이트는 cardSo에 있는 sprite로 변경
            isDeployed = true;
        }
    }

    public void ClearSlot()
    {
        if (_isCreatedCard)
        {
            ObjectPooling.Instance.ReturnObject("Card", _childCardPrefab);
            _childCardPrefab = null;
            _isCreatedCard = false;
            isDeployed = false;
        }
    }

    public void OnEnemyDeployCard() //적군용 카드 베치
    {
        
    }
    
}