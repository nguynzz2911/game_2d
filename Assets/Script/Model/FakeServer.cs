using UnityEngine;

public static class FakeServer
{
    // Hàm này giả lập việc Server trả về dữ liệu của người chơi
    public static string GetPlayerJSON()
    {
        // Đây là chuỗi JSON. Trong thực tế, cái này tải từ URL về.
        // Cấu trúc nó phải khớp với file UserData.cs bạn vừa tạo.

        string json = @"
        {
            ""username"": ""DragonSlayerVN"",
            ""level"": 15,
            ""gold"": 9999,
            ""maxHealth"": 300,
            ""currentHealth"": 200,
            ""currentMapID"": 1,
            ""characterType"": 0
        }";

        Debug.Log("Server: Đã gửi dữ liệu về Client!");
        return json;
    }
}