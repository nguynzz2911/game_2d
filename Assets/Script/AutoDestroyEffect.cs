using UnityEngine;
public class AutoDestroyEffect : MonoBehaviour
{
    // Lấy độ dài của animation từ Animator
    void Start()
    {
        // Lấy độ dài của clip animation đầu tiên (và duy nhất)
        float animLength = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;
        // Hủy GameObject này sau khi animation chạy xong
        Destroy(gameObject, animLength);
    }
}