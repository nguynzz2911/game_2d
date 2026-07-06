using UnityEngine;

public class Coffer : MonoBehaviour
{
    // Rương đã mở (prefab Coffer2)
    public GameObject openedCofferPrefab;

    // Chìa khóa (prefab Key)
    public GameObject keyPrefab;

    private bool opened = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Kiểm tra xem đã mở chưa và va chạm với Player
        if (!opened && collision.CompareTag("Player"))
        {
            opened = true;

            // 2. Gọi hàm để thay thế rương và tạo chìa khóa
            OpenChestAndSpawnKey();
        }
    }

    private void OpenChestAndSpawnKey()
    {
        // Tạo prefab rương đã mở (ảnh tĩnh hoặc anim mở 1 lần)
        Instantiate(
            openedCofferPrefab,
            transform.position,
            Quaternion.identity
        );

        // Spawn key ở trên rương
        Instantiate(
            keyPrefab,
            transform.position + Vector3.up * 0.8f,
            Quaternion.identity
        );

        // Xóa rương cũ
        Destroy(gameObject);
    }

}