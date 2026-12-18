using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public UIManager uiManager;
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
        Debug.Log("실행은 됨");
        if (context.canceled)
        {
            Debug.Log("입력이 해제됨");
            var pointer = (Pointer)context.control.device;
            Vector3 screenPosition = pointer.position.ReadValue();
            Debug.Log(screenPosition);
            //Vector3 ray = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>()); 오류
            Vector3 ray = Camera.main.ScreenToWorldPoint(
                new Vector3(screenPosition.x, screenPosition.y, 10f));
            
            RaycastHit2D hit = Physics2D.Raycast(ray, Vector2.zero, Mathf.Infinity,  LayerMask.GetMask("OverUI"));
            Debug.Log(hit.collider);
            if (hit.collider != null)
            {
                Debug.Log(hit.collider.tag);
                Debug.Log(hit.collider.TryGetComponent<Card>(out var i));
                if (hit.collider.CompareTag("Card") && hit.collider.TryGetComponent(out Card card))
                {
                    _selectedCard = card.gameObject;
                    uiManager.CreateCardInfoUI(card.cardSo, (Vector2)ray);
                    Debug.Log("카드 UI 활성화");
                }
                else if (hit.collider.CompareTag("Deployable") 
                    && hit.collider.TryGetComponent(out CardDeploymentSlot cardDeploymentSlot) 
                    && _selectedCard != null)
                {//Deployable태그를 달아야 하고 CardDeploymentSlot을 가져야 하고 선택되었던 카드가 있어야 함
                    cardDeploymentSlot.OnDeployCard(_selectedCard);
                    uiManager.ReturnInfoUI();
                    _selectedCard = null;//배치되었으니 선택되었던 카드는 제거
                    Debug.Log("카드 배치 성공");
                }
            }
            else
            {
                if (_selectedCard != null)
                {
                    uiManager.ReturnInfoUI();//만약 다른 곳(카드나 배치공간이 아닌 배경 및 카드 사이 공간)을 클릭한다면 카드 정보 UI만 제거
                    _selectedCard = null;//선택이 취소됨
                    Debug.Log("카드 선택 취소");
                }
            }
        }
    }
    
    //추후 홀드시 들어서 옮길수 있는 기능도 추가
}
