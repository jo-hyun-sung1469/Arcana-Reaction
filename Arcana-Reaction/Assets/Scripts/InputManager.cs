using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    [FormerlySerializedAs("uiManager")]
    [SerializeField] private UIManager _uiManager;
    private GameObject _selectedCard = null;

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


    public void OnClick(InputAction.CallbackContext context)
    {
        if (!context.canceled || !(context.control.device is Pointer pointer))
        {
            return;
        }

        Camera inputCamera = Camera.main;
        if (inputCamera == null || _uiManager == null)
        {
            return;
        }

        // 깊이가 다른 카드와 슬롯을 고정 거리 대신 실제 Collider2D 위치로 검사한다.
        Ray ray = inputCamera.ScreenPointToRay(pointer.position.ReadValue());
        //Perspective 카메라로 Raycast는 z축의 위치가 달라지면 화면과 좌표가 달라짐(x,y축으로만 발사)
        //GetRayIntersection은 화면안쪽으로 광선을 발사(z축으로)하기에 오브젝트가 다른 z축 위치에 있어도 문제 없음
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, LayerMask.GetMask("OverUI"));
        if (hit.collider != null)
        {
            if (hit.collider.CompareTag("Card") && hit.collider.TryGetComponent(out Card card)
                && card.cardSo != null)
            {
                _selectedCard = card.gameObject;
                Vector3 hitPosition = new Vector3(hit.point.x, hit.point.y, hit.collider.transform.position.z);
                _uiManager.CreateCardInfoUI(card.cardSo, hitPosition);
            }
            else if (hit.collider.CompareTag("Deployable")
                && hit.collider.TryGetComponent(out CardDeploymentSlot cardDeploymentSlot)
                && _selectedCard != null
                && cardDeploymentSlot.TryDeployCard(_selectedCard))
            {
                _uiManager.ReturnInfoUI();
                _selectedCard = null;
            }
        }
        else if (_selectedCard != null)
        {
            _uiManager.ReturnInfoUI();
            _selectedCard = null;
        }
    }
}
