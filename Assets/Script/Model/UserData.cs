using System;
using System.Collections.Generic;

[System.Serializable]
public class UserData
{
    public string username;      // Tên người chơi
    public int level;            // Cấp độ
    public int gold;             // Vàng
    public int maxHealth;   
    public int currentHealth;
    public int currentMapID;
    public int characterType;
    public string currentSceneName;
    public float posX;
    public float posY;
    public float posZ;
    public List<InventoryItemData> inventory;
    public int highestUnlockedLevel;
}