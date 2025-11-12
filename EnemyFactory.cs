using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
    public GameObject normalEnemyPrefab; // ตัวแปรสำหรับเก็บพรีแฟบของศัตรูแบบปกติ
    // Start is called before the first frame update
    public GameObject CreateEnemy(string enemyType, Vector3 spawnPosition) // เมธอดสำหรับสร้างศัตรูตามประเภทที่กำหนด
    {
        GameObject enemy = null; // ประกาศตัวแปร enemy และกำหนดค่าเริ่มต้นเป็น null

        if (enemyType == "Normal") // ตรวจสอบว่า enemyType เป็น "Normal" หรือไม่
        {
            enemy = Instantiate(normalEnemyPrefab, spawnPosition, Quaternion.identity);  // สร้างศัตรูโดยใช้ Instantiate() และกำหนดตำแหน่งเกิด (spawnPosition)
        }

        return enemy; // คืนค่า GameObject ที่สร้างขึ้น
    }
}
