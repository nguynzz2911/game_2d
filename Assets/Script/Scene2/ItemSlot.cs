using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    public string itemName;
    public int quantity;
    public Sprite itemSprite;
    public bool isFull;

    private PlayerCombatMobile playerCombat;

    // Hằng số hồi máu
    public const int HEAL_AMOUNT = 50;

    [SerializeField] public TMP_Text quantityText;
    [SerializeField] private Image itemImage;

    void Start()
    {
       
    }

    public void AddItem(string itemName, Sprite itemSprite, int quantity)
    {
        if (itemName == "Coin")
        {
            return;
        }
        Debug.Log("add item");
        this.itemName = itemName;
        this.itemSprite = itemSprite;
        this.quantity = quantity;
        this.isFull = true;

        itemImage.sprite = itemSprite;
        itemImage.enabled = true;
        itemImage.color = Color.white;

        Debug.Log("Item added! Quantity: " + quantity);

        quantityText.text = quantity.ToString();
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        Debug.Log("de su dung");
        UseItem();
    }

    private void UseItem()
    {

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Debug.Log("Day la player " + player);
        if (player != null)
        {
            playerCombat = player.GetComponent<PlayerCombatMobile>();
        }
        Debug.Log("Item name " + playerCombat);
        if (itemName.Trim() == "Buff")
        {
            Debug.Log("buoc 2");
            if (playerCombat != null)
            {
                playerCombat.Heal(HEAL_AMOUNT);
                Debug.Log("Mobile: Used Heart, healed " + HEAL_AMOUNT);

                // 4. Giảm số lượng
                quantity--;
                quantityText.text = quantity.ToString();

                // 5. Kiểm tra nếu hết vật phẩm thì xóa slot
                if (quantity <= 0)
                {
                    ClearSlot();
                }
            }
            else
            {
                Debug.LogError("PlayerCombat component not found on Player!");
            }
        }
        else
        {
            Debug.Log("Item " + itemName + " cannot be used.");
        }

    }

    public void ClearSlot()
    {
        itemName = "";
        quantity = 0;
        itemSprite = null;
        isFull = false;

        itemImage.sprite = null;
        itemImage.enabled = false;
        itemImage.color = Color.white;
        quantityText.text = "";
    }
}