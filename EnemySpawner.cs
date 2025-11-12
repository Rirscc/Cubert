using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public EnemyFactory enemyFactory; // Factory ใช้สร้างศัตรู
    public Transform[] spawnPoints;   // จุดเกิดศัตรู
    private float spawnRate = 5f;     // เริ่มต้นให้ศัตรูเกิดทุก 5 วินาที
    private float timer = 0f;         // ใช้จับเวลา

    void Start()
    {
        StartCoroutine(SpawnEnemiesOverTime());
    }

    IEnumerator SpawnEnemiesOverTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);

            // สุ่มเลือกจุด Spawn
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

            // สุ่มเลือกประเภทศัตรู

            // สร้างศัตรูที่ตำแหน่ง Spawn
            enemyFactory.CreateEnemy("Normal", spawnPoint.position);

            // ค่อยๆ ลดเวลาการ Spawn ลง (ศัตรูเกิดถี่ขึ้น)
            if (spawnRate > 1f)
            {
                spawnRate -= 0.2f;
            }
        }
    }
}
