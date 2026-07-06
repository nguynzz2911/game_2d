using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    // Biến này để định danh (Ví dụ: CongLang_A, CongRung_B...)
    public string spawnID;

    // Vẽ cái vòng tròn xanh để dễ nhìn thấy trong Scene
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}