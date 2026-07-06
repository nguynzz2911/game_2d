using UnityEngine;



public class InventoryManager : MonoBehaviour
{
    public GameObject inventoryMenu;
    private bool menuActived;
    public ItemSlot[] itemSlot;
    void Start()
    {
        if (inventoryMenu != null)
        {
            inventoryMenu.SetActive(false);
            menuActived = false;
        }
    }

    public void AddItem(string itemName, Sprite itemSprite, int quantity)
    {
        if (itemName == "Coin")
        {
            if (GameManager.instance != null && GameManager.instance.currentUser != null)
            {
                GameManager.instance.currentUser.gold += quantity;
                Debug.Log($"💰 Đã nhặt {quantity} Coin. Tổng vàng: {GameManager.instance.currentUser.gold}");
                GameManager.instance.SaveToPlayerPrefs();
            }
            return;
        }

        for (int i = 0; i < itemSlot.Length; i++)
        {
            if (itemSlot[i].isFull && itemSlot[i].itemName == itemName)
            {
                itemSlot[i].quantity += quantity;
                itemSlot[i].quantityText.text = itemSlot[i].quantity.ToString();
                UpdateDataToGameManager(itemName, quantity);
                return; // <--- KẾT THÚC LUÔN, KHÔNG CHẠY XUỐNG DƯỚI NỮA
            }
        }

        bool isAddedToUI = false;
        for (int i = 0; i < itemSlot.Length; i++)
        {
            if (!itemSlot[i].isFull)
            {
                itemSlot[i].AddItem(itemName, itemSprite, quantity);
                isAddedToUI = true;
                break;
            }
        }

        if (isAddedToUI)
        {
            UpdateDataToGameManager(itemName, quantity);
        }
        else
        {
            return;
        }
    }

    private void UpdateDataToGameManager(string id, int amount)
    {
        if (GameManager.instance == null || GameManager.instance.currentUser == null) return;
        if (id == "Coin")
        {
            GameManager.instance.currentUser.gold += 100;
            GameManager.instance.SaveToPlayerPrefs();
            return;
        }

        if (GameManager.instance.currentUser.inventory == null)
        {
            GameManager.instance.currentUser.inventory = new System.Collections.Generic.List<InventoryItemData>();
        }

        var userInventory = GameManager.instance.currentUser.inventory;

        InventoryItemData existingItem = userInventory.Find(x => x.itemId == id);

        if (existingItem != null)
        {
            existingItem.count += amount;
            Debug.Log($"Đã cập nhật Data: {id} hiện có {existingItem.count} cái");
        }
        else
        {
            InventoryItemData newItem = new InventoryItemData();
            newItem.itemId = id;
            newItem.count = amount;

            newItem.metaData = "";

            userInventory.Add(newItem);
        }

        GameManager.instance.SaveToPlayerPrefs();
    }
    public void ToggleInventoryMenu()
    {
        if (menuActived)
        {
            Time.timeScale = 1;
            inventoryMenu.SetActive(false);
            menuActived = false;
        }
        else
        {
            // Đang đóng -> Mở
            Debug.Log("Mở Inventory"); // Thêm dòng này
            inventoryMenu.SetActive(true);
            Time.timeScale = 0;
            menuActived = true;
        }
    }
}   