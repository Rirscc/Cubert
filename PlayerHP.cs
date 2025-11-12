using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    
    private float health; 
    private float lerpTime; 
    [Header("Health Bar")]
    public float maxHealth = 100f; 
    public float chipSpeed = 2f;
    public Image frontHealthBar;
    public Image backHealthBar;
    public TextMeshProUGUI healthText;
    [Header("Damage Overlay")]
    public Image overlay;
    public float duration;
    public float fadeSpeed;

    private float durationTimer;

    private float currentHealth;


    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;

        //currentHealth = maxHealth;

        overlay.color = new Color(overlay.color.r, overlay.color.g, overlay.color.b, 0);
    
    }

    // Update is called once per frame
    void Update()
    {
        health = Mathf.Clamp(health,0,maxHealth);  //// จำกัดค่า health ให้อยู่ระหว่าง 0 และ maxHealth
        UpdateHealthUI();
        if(overlay.color.a > 0) //// ตรวจสอบว่า overlay มีค่าความโปร่งใส (alpha) มากกว่า 0 หรือไม่
        {
            if (health < 30)
                return;
            durationTimer += Time.deltaTime;
            if(durationTimer > duration)
            {
                float tempAlpha = overlay.color.a;
                tempAlpha -= Time.deltaTime * fadeSpeed;
                overlay.color = new Color(overlay.color.r,overlay.color.g,overlay.color.b,tempAlpha);
            }
        }
    }

    public void UpdateHealthUI()
    {
        // รับค่าปัจจุบันของ fillAmount จาก frontHealthBar และ backHealthBar
        float fillF = frontHealthBar.fillAmount;
        float fillB = backHealthBar.fillAmount;
        // คำนวณสัดส่วนของ health เทียบกับ maxHealth
        float hFraction = health / maxHealth;
        //ใช้เพื่อทำหลอดเลือดของผู้เล่น
        if(fillB > hFraction)
        {
            frontHealthBar.fillAmount = hFraction;
            backHealthBar.color = Color.red;
            lerpTime += Time.deltaTime;
            float percentComplete = lerpTime / chipSpeed;
            backHealthBar.fillAmount = Mathf.Lerp(fillB,hFraction,percentComplete);
        }
        if(fillF < hFraction)
        {
            backHealthBar.color = Color.green;
            backHealthBar.fillAmount = hFraction;
            lerpTime += Time.deltaTime;
            float percentComplete = lerpTime / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            frontHealthBar.fillAmount = Mathf.Lerp(fillF,backHealthBar.fillAmount,percentComplete);
        }
        healthText.text = health + "/" + maxHealth;  //// อัพเดทข้อความที่แสดง health และ maxHealth
    }
    public void TakeDamage(float damage)
    {
        health -= damage;
        lerpTime = 0f;
        durationTimer = 0;
        overlay.color = new Color(overlay.color.r, overlay.color.g, overlay.color.b, 1);
        if (health <= 0)
        {
            Die();
        }
    
    }
    public void RestoreHealth(float healAmount)
    {
        health += healAmount;
        lerpTime = 0f;
    }

    public void Heal(int amount)
    {
        health += amount;
        health = Mathf.Clamp(health, 0, maxHealth); // ป้องกันไม่ให้เกิน Max HP
        Debug.Log("ฟื้นฟูเลือด: " + amount + " | เลือดปัจจุบัน: " + health);
        /*
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // ป้องกันไม่ให้เกิน Max HP
        Debug.Log("ฟื้นฟูเลือด: " + amount + " | เลือดปัจจุบัน: " + currentHealth);
        */
    }

    
    public void TakeDamage(int amount)
    {
        health -= amount;
        health = Mathf.Clamp(health, 0, maxHealth);
        overlay.color = new Color(overlay.color.r, overlay.color.g, overlay.color.b, 1);
        Debug.Log("เสียเลือด: " + amount + " | เลือดปัจจุบัน: " + health);
        if (health <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("GameOver"); // ไปยัง Scene "GameOver"
    }
}
