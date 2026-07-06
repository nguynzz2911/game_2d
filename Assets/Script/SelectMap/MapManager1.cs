using UnityEngine;

public class MapManager1 : MonoBehaviour
{
    public LevelItem levelItemPrefab; // Nhớ kéo Prefab vào đây
    public Transform contentHolder;   // Nhớ kéo object Content vào đây

    // Config để test
    public int totalLevels = 6;       // Tổng cộng 6 màn (để test lướt cho đã)
    public int currentLevel = 3;      // Đang đứng ở màn 3 (nghĩa là 1, 2 đã qua)

    void Start()
    {
        GenerateTestMap();
    }

    void GenerateTestMap()
    {
        // Xóa sạch các item cũ (nếu có) để tránh bị nhân đôi
        foreach (Transform child in contentHolder)
        {
            Destroy(child.gameObject);
        }

        // Vòng lặp tạo 6 màn chơi
        for (int i = 1; i <= totalLevels; i++)
        {
            LevelItem newItem = Instantiate(levelItemPrefab, contentHolder);

            // 1. Tính toán trạng thái
            // Màn nào nhỏ hơn hoặc bằng 3 thì MỞ, lớn hơn 3 thì KHÓA
            bool isUnlocked = (i <= currentLevel);

            // 2. Tính toán số sao (Fake dữ liệu)
            int stars = 0;
            if (i < currentLevel)
            {
                // Màn 1, 2 đã qua -> Cho full 3 sao để test đẹp
                stars = 3;
            }
            else if (i == currentLevel)
            {
                // Màn 3 đang chơi -> 0 sao
                stars = 0;
            }
            // Màn 4, 5, 6 bị khóa -> Tự động 0 sao

            // 3. Đẩy dữ liệu vào Prefab
        }
    }
}