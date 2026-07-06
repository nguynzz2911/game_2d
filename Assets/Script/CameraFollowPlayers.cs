using UnityEngine;

public class CameraFollowPlayers : MonoBehaviour
{
    // --- 1. THAM CHIẾU ---
    public Transform player1;
    public Transform player2;
    
    // Tham chiếu đến 2 bức tường vô hình bạn vừa tạo
    public Transform leftWall;
    public Transform rightWall;

    // --- 2. CÀI ĐẶT CAMERA ---
    [Header("Camera Settings")]
    public Vector3 offset;         // Offset Z để camera lùi ra (ví dụ: 0, 0, -10)
    public float smoothSpeed = 0.125f; // Tốc độ camera di chuyển
    public float padding = 3f;         // Khoảng đệm (padding) ở mép camera
    
    [Header("Camera Zoom")]
    public float minZoom = 5f;     // Kích thước nhỏ nhất (khi 2 player gần nhau)
    public float maxZoom = 5f;    // Kích thước lớn nhất (khi 2 player xa nhau)

    private Camera cam;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        // Đặt vị trí tường lần đầu
        UpdateWallPositions();
    }

    // Dùng LateUpdate để camera di chuyển SAU KHI player đã di chuyển
    void LateUpdate()
    {
        // Nếu thiếu 1 trong 2 player thì không làm gì cả
        if (player1 == null || player2 == null)
        {
            return;
        }

        // --- 1. DI CHUYỂN CAMERA (Pan) ---
        // Lấy vị trí trung điểm của 2 player
        Vector3 midpoint = (player1.position + player2.position) / 2f;
        Vector3 targetPosition = midpoint + offset;
        
        // Di chuyển camera mượt mà đến vị trí trung điểm
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed);

        // --- 2. ZOOM CAMERA (Zoom) ---
        // Tính khoảng cách giữa 2 player (chỉ cần trục X và Y)
        float distanceX = Mathf.Abs(player1.position.x - player2.position.x);
        float distanceY = Mathf.Abs(player1.position.y - player2.position.y);
        
        // Tính kích thước camera (orthographicSize) cần thiết
        
        // Tính size cần thiết để vừa chiều rộng (X)
        float requiredSizeX = (distanceX + padding) * 0.5f / cam.aspect;
        // Tính size cần thiết để vừa chiều cao (Y)
        float requiredSizeY = (distanceY + padding) * 0.5f;
        
        // Lấy size lớn hơn (để đảm bảo cả 2 đều nằm trong camera)
        float targetZoom = Mathf.Max(requiredSizeX, requiredSizeY);

        // Giới hạn zoom trong khoảng min/max
        float newZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        
        // Zoom camera mượt mà
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, newZoom, smoothSpeed);
        
        // --- 3. CẬP NHẬT VỊ TRÍ TƯỜNG ---
        UpdateWallPositions();
    }

    void UpdateWallPositions()
    {
        // Tính toán chiều rộng và chiều cao của camera
        float camHeight = cam.orthographicSize * 2;
        float camWidth = camHeight * cam.aspect;

        // Lấy vị trí mép trái và mép phải của camera
        float leftEdge = transform.position.x - camWidth / 2;
        float rightEdge = transform.position.x + camWidth / 2;

        // Đặt 2 bức tường vào đúng 2 mép camera
        // (0.5f là một nửa độ dày của tường (vì size X = 1))
        leftWall.position = new Vector3(leftEdge - 0.5f, transform.position.y, 0);
        rightWall.position = new Vector3(rightEdge + 0.5f, transform.position.y, 0);
        
        // (Tùy chọn) Cập nhật chiều cao của tường cho bằng camera
        Vector2 wallSize = leftWall.GetComponent<BoxCollider2D>().size;
        leftWall.GetComponent<BoxCollider2D>().size = new Vector2(wallSize.x, camHeight);
        rightWall.GetComponent<BoxCollider2D>().size = new Vector2(wallSize.x, camHeight);
    }
}