using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class CardDeploymentSlot : MonoBehaviour
{
    private GameObject _childCardPrefab;
    public bool IsDeployed { get; set; }
    public bool IsEnemyCardDeployed { get; set; }

    /// <summary>
    /// 배치할 수 없으면 선택을 유지할 수 있도록 실패 여부를 반환한다.
    /// </summary>
    public bool TryDeployCard(GameObject cardObject)
    {
        //적의 카드가 배치 되었는지, 받아온 매개변수가 null이 아닌지, Card, SpriteRenderer 컴포넌트가 있는지, card.cardSo가 있는지 확인
        if (IsEnemyCardDeployed || cardObject == null
            || !cardObject.TryGetComponent(out Card card) || card.cardSo == null
            || !cardObject.TryGetComponent(out SpriteRenderer sourceRenderer))
        {
            return false;
        }

        // SO에 이미지가 없는 기존 카드도 현재 보이는 이미지로 배치한다.
        Sprite sprite = card.cardSo.sprite != null ? card.cardSo.sprite : sourceRenderer.sprite;
        if (sprite == null || ObjectPooling.Instance == null)
        {
            return false;
        }

        if (_childCardPrefab == null)
        {
            GameObject pooledCard = ObjectPooling.Instance.GetObject("Card");
            if (pooledCard == null)//풀에서도 못꺼낸다면
            {
                return false;
            }

            _childCardPrefab = pooledCard;
        }

        if (!_childCardPrefab.TryGetComponent(out Card deployedCard)//해당컴포넌트가 없다면 제거
            || !_childCardPrefab.TryGetComponent(out SpriteRenderer deployedRenderer))
        {
            ClearSlot();
            return false;
        }

        deployedCard.cardSo = card.cardSo;
        deployedRenderer.sprite = sprite;
        deployedRenderer.enabled = true;
        deployedRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
        deployedRenderer.sortingOrder = sourceRenderer.sortingOrder;

        Transform cardTransform = _childCardPrefab.transform;
        cardTransform.SetParent(transform, false);
        cardTransform.localPosition = Vector3.zero;
        cardTransform.localRotation = Quaternion.identity;

        if (transform is RectTransform slotRect)
        {
            // SpriteRenderer는 UI 크기를 상속하지 않으므로 슬롯 크기에 맞춰 환산한다.
            Vector3 spriteSize = sprite.bounds.size;
            cardTransform.localScale = new Vector3(
                slotRect.rect.width / spriteSize.x,
                slotRect.rect.height / spriteSize.y,
                1f);
        }
        else
        {
            // 자기 스케일과 부모 스케일이 곱해진 값(lossyScale)끼리 나눠 원래 크기를 유지한다.
            Vector3 sourceScale = cardObject.transform.lossyScale;
            Vector3 parentScale = transform.lossyScale;
            cardTransform.localScale = new Vector3(
                sourceScale.x / parentScale.x,
                sourceScale.y / parentScale.y,
                sourceScale.z / parentScale.z);
        }

        IsDeployed = true;
        return true;
    }

    public void ClearSlot()
    {
        if (_childCardPrefab != null)
        {
            _childCardPrefab.transform.SetParent(null, true);
            ObjectPooling.Instance.ReturnObject("Card", _childCardPrefab);
            _childCardPrefab = null;
        }

        IsDeployed = false;
    }

    public void OnEnemyDeployCard()
    {
        
    }
    
}
