using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class CardClickInteraction : MonoBehaviour
{
    [FormerlySerializedAs("InfoUI")]//연결한 데이터가 사라지지 않게 하기 위한 속성
    [SerializeField] private Image _infoUI;
    [FormerlySerializedAs("description")]
    [SerializeField] private TextMeshProUGUI _description;
    [FormerlySerializedAs("effectDescription")]
    [SerializeField] private TextMeshProUGUI _effectDescription;
    [FormerlySerializedAs("elementDescription")]
    [SerializeField] private TextMeshProUGUI _elementDescription;

    private Canvas _canvas;

    public void ShowCardInfo(CardSO cardSO, Vector2 position)
    {
        ShowCardInfo(cardSO, (Vector3)position);
    }

    /// <summary>
    /// 카드 정보를 갱신하고 깊이를 포함한 월드 좌표에 정보 창을 표시한다.
    /// </summary>
    public void ShowCardInfo(CardSO cardSO, Vector3 position)
    {
        if (cardSO == null || _infoUI == null || _description == null
            || _effectDescription == null || _elementDescription == null)
        {
            return;
        }

        if (_canvas == null && !TryGetComponent(out _canvas))
        {
            return;
        }

        Camera worldCamera = Camera.main;
        if (worldCamera == null)
        {
            return;
        }

        // 카드를 그리는 Overlay 카메라가 정보 UI를 덮지 않도록 화면 UI로 표시한다.
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.worldCamera = null;
        _canvas.sortingOrder = 100;
        Canvas.ForceUpdateCanvases();

        _description.text = cardSO.description ?? string.Empty;
        // 풀에서 재사용할 때 이전 카드의 효과 설명이 남지 않도록 매번 덮어쓴다.
        _effectDescription.text = cardSO.effect ?? string.Empty;
        _elementDescription.text = cardSO.elementEffect ?? string.Empty;

        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(worldCamera, position);
        RectTransform parentRect = _infoUI.rectTransform.parent as RectTransform;
        if (parentRect != null && RectTransformUtility.ScreenPointToWorldPointInRectangle(
            parentRect, screenPosition, null, out Vector3 worldPosition))
        {
            _infoUI.rectTransform.position = worldPosition;
        }
    }
    
}
