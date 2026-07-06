using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SimpleSnap : MonoBehaviour, IEndDragHandler
{
    public ScrollRect scrollRect;
    public HorizontalLayoutGroup layoutGroup;

    public void OnEndDrag(PointerEventData eventData)
    {
        // Logic tính toán vị trí gần nhất để "hít" vào
        // (Phần này hơi nâng cao, nếu bạn cần mình sẽ viết chi tiết sau)
        // Hiện tại bạn cứ dùng Scroll View mặc định cho chạy được đã nhé.
    }
}