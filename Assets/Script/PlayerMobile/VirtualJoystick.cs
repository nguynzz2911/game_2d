using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Cài đặt hình ảnh")]
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;

    [Header("Cấu hình")]
    [Tooltip("Bật cái này lên: Chỉ cần kéo nhẹ hoặc kéo chéo là nhân vật chạy Max tốc độ luôn (giống bấm phím).")]
    public bool isSnappy = true; // <--- TÍNH NĂNG MỚI BẠN CẦN

    [Range(0f, 1f)] public float handleRange = 1f;
    [Range(0f, 1f)] public float deadZone = 0.1f;

    [Header("Giá trị trả về (Read Only)")]
    public Vector2 InputDirection;

    private Vector2 baseSize;
    private Vector2 inputVector;

    private void Start()
    {
        InputDirection = Vector2.zero;
        baseSize = background.sizeDelta * 0.5f;
        handle.anchoredPosition = Vector2.zero;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out pos))
        {
            // 1. Chuẩn hóa vị trí chạm (-1 đến 1)
            pos.x = (pos.x / baseSize.x);

            // Mẹo: Dù người dùng kéo lên trên (pos.y cao), ta vẫn chỉ lấy pos.x
            // Nhưng ta không giới hạn pos.y = 0 ngay ở đây để tính toán hướng cho chuẩn.

            // 2. Tính toán Vector
            // Ở đây ta chỉ quan tâm trục X cho InputDirection
            inputVector = new Vector2(pos.x, 0);

            // Giới hạn nút Handle không chạy ra khỏi vòng tròn nền
            if (inputVector.magnitude > 1.0f)
            {
                inputVector = inputVector.normalized;
            }

            // 3. XỬ LÝ HÌNH ẢNH (NÚT)
            // Nút vẫn chạy ngang trên đường ray (nhìn cho gọn)
            handle.anchoredPosition = new Vector2(
                inputVector.x * baseSize.x * handleRange,
                0
            );

            // 4. XỬ LÝ LOGIC DI CHUYỂN (QUAN TRỌNG)
            if (Mathf.Abs(pos.x) > deadZone)
            {
                if (isSnappy)
                {
                    // [CHẾ ĐỘ DỨT KHOÁT - THEO YÊU CẦU CỦA BẠN]
                    // Chỉ cần pos.x dương -> Trả về 1 (Phải)
                    // Chỉ cần pos.x âm -> Trả về -1 (Trái)
                    // Bất chấp bạn kéo chéo lên trời hay xuống đất, miễn là lệch phải thì sẽ là 1.
                    InputDirection = new Vector2(pos.x > 0 ? 1 : -1, 0);
                }
                else
                {
                    // [Chế độ cũ - Mượt mà]
                    // Kéo ít đi chậm, kéo nhiều đi nhanh
                    InputDirection = inputVector;
                }
            }
            else
            {
                InputDirection = Vector2.zero;
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        InputDirection = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }
}