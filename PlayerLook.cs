using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Camera cam; // อ้างอิงถึงกล้องของผู้เล่น
    private float xRotation = 0f; // เก็บค่าการหมุนของกล้องในแนวแกน X (มองขึ้น-ลง)

    public float xSensitivity = 30f; // กำหนดค่าความไวของการหมุนในแนวแกน X
    public float ySensitivity = 30f; // กำหนดค่าความไวของการหมุนในแนวแกน Y

    // ฟังก์ชันสำหรับประมวลผลการหมุนมุมมองของผู้เล่น
    public void Processlook(Vector2 input)
    {
        float mouseX = input.x; // รับค่าการเคลื่อนที่ของเมาส์ในแนวแกน X
        float mouseY = input.y; // รับค่าการเคลื่อนที่ของเมาส์ในแนวแกน Y

        // ปรับค่าการหมุนของกล้องในแนวแกน X (มองขึ้น-ลง)
        xRotation -= (mouseY * Time.deltaTime) * ySensitivity;

        // จำกัดองศาการหมุนของกล้องให้อยู่ในช่วง -80 ถึง 80 องศา (ป้องกันการหมุนเกิน)
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        // ใช้ Quaternion เพื่อหมุนกล้องในแนวแกน X (มองขึ้น-ลง)
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);

        // หมุนตัวละครในแนวแกน Y (หมุนซ้าย-ขวา) โดยใช้ Transform.Rotate()
        transform.Rotate(Vector3.up * (mouseX * Time.deltaTime) * xSensitivity);

    }
}
