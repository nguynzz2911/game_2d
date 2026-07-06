using UnityEngine;
using System.Collections.Generic;
// using NUnit.Framework.Interfaces; // Bạn có thể bỏ dòng này nếu không dùng test

public class InventoryUI : MonoBehaviour
{
    // Kéo cái GameObject "InventorySlots" (cha của các ItemSlot) vào đây
    public Transform itemsParent;

    // Mảng chứa các slot
    private ItemSlot[] slots;

    // --- 1. KHAI BÁO CẤU TRÚC ĐỂ CẤU HÌNH TRÊN INSPECTOR ---
    [System.Serializable]
    public struct ItemDefinition
    {
        public string id;     
        public Sprite icon;    
    }

    [Header("--- CẤU HÌNH DANH SÁCH ITEM ---")]
    // Bạn bấm dấu + ở đây để thêm các cặp [ID - Hình Ảnh]
    public List<ItemDefinition> allItems;

    void Start()
    {
        slots = itemsParent.GetComponentsInChildren<ItemSlot>(true);

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (GameManager.instance == null || GameManager.instance.currentUser == null) return;

        List<InventoryItemData> inventoryData = GameManager.instance.currentUser.inventory;

        // Duyệt qua tất cả các slot trên màn hình
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < inventoryData.Count)
            {
                // --- TRƯỜNG HỢP CÓ ITEM ---
                InventoryItemData item = inventoryData[i];

                // 2. TÌM HÌNH ẢNH TỪ LIST (Thay cho Resources.Load)
                Sprite icon = GetSpriteById(item.itemId);

                if (icon == null)
                {
                    Debug.LogWarning($"⚠️ Cảnh báo: Chưa gắn hình cho Item ID: '{item.itemId}' trong InventoryUI.");
                }

                slots[i].AddItem(item.itemId, icon, item.count);
            }
            else
            {
                // --- TRƯỜNG HỢP SLOT TRỐNG ---
                slots[i].ClearSlot();
            }
        }
    }

    private Sprite GetSpriteById(string searchId)
    {
        foreach (var def in allItems)
        {
            // Dùng Trim() để tránh lỗi thừa dấu cách (ví dụ "Heart " vs "Heart")
            if (def.id.Trim() == searchId.Trim())
            {
                return def.icon;
            }
        }
        return null; // Không tìm thấy
    }
}