using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour, IPickupable
{
    public int healAmount = 20; // จำนวนเลือดที่ฟื้นฟู
    public float respawnTime = 5f; // เวลาที่ไอเท็มจะเกิดใหม่

    private Collider itemCollider;
    private MeshRenderer itemRenderer;

    void Start()
    {
        itemCollider = GetComponent<Collider>();
        itemRenderer = GetComponent<MeshRenderer>();
    }

    public void OnPickup(GameObject player)
    {
        PlayerHP playerHealth = player.GetComponent<PlayerHP>();
        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount); // ฟื้นฟูเลือดให้ผู้เล่น
        }

        StartCoroutine(RespawnItem()); // ซ่อนไอเท็มและเริ่มนับเวลาเกิดใหม่
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // ตรวจสอบว่าผู้เล่นชนกับไอเท็ม
        {
            OnPickup(other.gameObject); // เรียกใช้ฟังก์ชันจาก Interface
        }
    }

    IEnumerator RespawnItem()
    {
        itemRenderer.enabled = false; // ซ่อน Mesh ของไอเท็ม
        itemCollider.enabled = false; // ปิดการชนของไอเท็ม

        yield return new WaitForSeconds(respawnTime); // รอเวลาที่กำหนด

        itemRenderer.enabled = true; // แสดง Mesh ของไอเท็ม
        itemCollider.enabled = true; // เปิดการชนของไอเท็ม
    }
}
