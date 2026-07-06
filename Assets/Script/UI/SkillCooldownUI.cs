using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class SkillCooldownUI : MonoBehaviour
{
    [Header("CÀI ĐẶT RIÊNG CHO NÚT NÀY")]
    public float cooldownTime = 1.0f; // Bạn điền số giây vào đây (VD: 0.5 cho Skill 1)

    [Header("KÉO UI VÀO ĐÂY")]
    public GameObject darkOverlay;       
    public TextMeshProUGUI cooldownText; 
    public Button myButton;              

    private bool isCooldown = false;
    private float timer;

    void Start()
    {
        if (myButton == null) myButton = GetComponent<Button>();
        ResetState();
    }

    void Update()
    {
        if (isCooldown)
        {
            timer -= Time.deltaTime;

            if (cooldownText != null)
                cooldownText.text = Mathf.Ceil(timer).ToString();

            if (timer <= 0)
            {
                EndCooldown();
            }
        }
    }

    // Hàm này sẽ được gọi trực tiếp từ sự kiện OnClick của nút
    public void OnPressButton()
    {
        // Nếu đang cooldown thì không làm gì cả
        if (isCooldown) return;

        isCooldown = true;
        timer = cooldownTime;

        // 1. Khóa nút
        if (myButton != null) myButton.interactable = false;

        // 2. Bật overlay
        if (darkOverlay != null) darkOverlay.SetActive(true);

        // 3. Bật số
        if (cooldownText != null)
        {
            cooldownText.gameObject.SetActive(true);
            cooldownText.text = cooldownTime.ToString();
        }
    }

    void EndCooldown()
    {
        ResetState();
    }

    void ResetState()
    {
        isCooldown = false;
        timer = 0;
        if (myButton != null) myButton.interactable = true;
        if (darkOverlay != null) darkOverlay.SetActive(false);
        if (cooldownText != null) cooldownText.gameObject.SetActive(false);
    }
}