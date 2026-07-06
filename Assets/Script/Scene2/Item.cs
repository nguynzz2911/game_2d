using UnityEngine;  
using System.Collections.Generic;
using System.Collections;

public class Item : MonoBehaviour
{
    [SerializeField] private string itemName;  
    [SerializeField] private int quantity;
    [SerializeField] private Sprite sprite;
    private InventoryManager inventoryManager;
    void Start()
    {
        inventoryManager = GameObject.Find("CanvasSetting").GetComponent<InventoryManager>();
    }

public void OnTriggerEnter2D(Collider2D other)
{
    // Lưu ý: Đối với OnTriggerEnter2D, tham số là Collider2D
    // và bạn nên dùng "other" thay vì "collision"
    if (other.gameObject.tag == "Player")
    {
        Debug.Log(itemName);
        inventoryManager.AddItem(itemName, sprite, quantity);
        Destroy(gameObject);
    }
}
}