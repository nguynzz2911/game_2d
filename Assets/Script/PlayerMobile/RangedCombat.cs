using UnityEngine;
using System.Collections;

public class RangedCombat : PlayerCombatMobile // <--- KẾ THỪA
{
    [Header("Ranged Settings")]
    public Transform firePoint;

    [Header("Prefabs Đạn")]
    public GameObject bullet1Prefab;
    public GameObject bullet2Prefab;
    public GameObject bullet3Prefab; // <--- MỚI THÊM (Đạn Skill 3)

    [Header("Độ trễ khi bắn (Khớp với Animation)")]
    public float shootDelay1 = 0.35f;
    public float shootDelay2 = 1.35f;
    public float shootDelay3 = 2.0f; // <--- MỚI THÊM

    // --- GHI ĐÈ SKILL 1 (BẮN ĐẠN 1) ---
    public override void PerformSkill1()
    {
        animator.SetTrigger("Skill1");
        Debug.Log("Ranged: Bắn đạn 1!");
        StartCoroutine(ShootBullet(bullet1Prefab, shootDelay1));
    }

    // --- GHI ĐÈ SKILL 2 (BẮN ĐẠN 2) ---
    public override void PerformSkill2()
    {
        animator.SetTrigger("Skill2");
        Debug.Log("Ranged: Bắn đạn 2!");
        StartCoroutine(ShootBullet(bullet2Prefab, shootDelay2));
    }

    // --- GHI ĐÈ SKILL 3 (BẮN ĐẠN 3 / ULTI) --- <--- PHẦN BẠN THIẾU
    public override void PerformSkill3()
    {
        animator.SetTrigger("Skill3"); // Nhớ tạo Trigger "Skill3" trong Animator nha!
        Debug.Log("Ranged: Bắn Ulti (Đạn 3)!");
        StartCoroutine(ShootBullet(bullet3Prefab, shootDelay3));
    }

    // --- LOGIC BẮN ĐẠN CHUNG ---
    IEnumerator ShootBullet(GameObject bulletPrefab, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (bulletPrefab != null && firePoint != null)
        {
            Quaternion bulletRotation = firePoint.rotation;

            // Xử lý quay đạn nếu nhân vật đang quay trái
            if (transform.localScale.x < 0)
            {
                bulletRotation *= Quaternion.Euler(0, 180f, 0);
            }

            Instantiate(bulletPrefab, firePoint.position, bulletRotation);
        }
        else
        {
            Debug.LogWarning("Chưa gắn Bullet Prefab hoặc FirePoint!");
        }
    }
}