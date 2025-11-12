using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayMotor : MonoBehaviour
{
    private CharacterController controller; // อ้างอิงถึง CharacterController สำหรับควบคุมการเคลื่อนที่
    private Vector3 playerVelocity; // เก็บค่าเวกเตอร์ความเร็วของตัวละคร
    private bool isGrounded; // เช็คว่าตัวละครแตะพื้นอยู่หรือไม่

    public float speed = 5f; // ความเร็วของการเคลื่อนที่
    public float gravity = -9.8f; // ค่าความเร่งโน้มถ่วง
    public float jumpH = 3f; // ความสูงของการกระโดด

    public float crouchTimer = 0f; // ตัวจับเวลาสำหรับการหมอบ
    public bool sprinting; // ตัวแปรบอกว่ากำลังวิ่งหรือไม่
    public bool crouching; // ตัวแปรบอกว่ากำลังหมอบหรือไม่
    public bool lerpCrouch; // ใช้ในการลื่นไหลของการหมอบ

    void Start()
    {
        controller = GetComponent<CharacterController>(); // ดึงค่า CharacterController มาใช้งาน
    }

    void Update()
    {
        isGrounded = controller.isGrounded; // ตรวจสอบว่าผู้เล่นแตะพื้นหรือไม่

        // เช็คว่าควรทำการหมอบหรือไม่
        if (lerpCrouch)
        {
            crouchTimer += Time.deltaTime; // เพิ่มค่า timer ตามเวลาจริง
            float p = crouchTimer / 1; // คำนวณเปอร์เซ็นต์การหมอบ
            p *= p; // ใช้ค่ากำลังสองเพื่อทำให้การเปลี่ยนแปลงลื่นไหลขึ้น

            if (crouching)
                controller.height = Mathf.Lerp(controller.height, 1, p); // ลดความสูงของตัวละครลงเพื่อหมอบ
            else
                controller.height = Mathf.Lerp(controller.height, 2, p); // เพิ่มความสูงของตัวละครกลับเป็นปกติ

            // หากค่าถึงขีดจำกัดแล้ว ให้ปิด lerpCrouch
            if (p > 1)
            {
                lerpCrouch = false;
                crouchTimer = 0f;
            }
        }
    }

    // ฟังก์ชันสำหรับควบคุมการเคลื่อนที่ของผู้เล่น
    public void ProcessMove(Vector2 input)
    {
        Vector3 moveDirection = Vector3.zero; // สร้างเวกเตอร์เริ่มต้นเป็นศูนย์
        moveDirection.x = input.x; // รับค่าการเคลื่อนที่ในแนวแกน X
        moveDirection.z = input.y; // รับค่าการเคลื่อนที่ในแนวแกน Z

        // เปลี่ยนทิศทางของการเคลื่อนที่ตามทิศของตัวละคร
        moveDirection = transform.TransformDirection(moveDirection);

        // คำนวณความเร็วของตัวละครตามแกน X และ Z
        controller.Move(moveDirection * speed * Time.deltaTime);

        // คำนวณแรงโน้มถ่วง
        playerVelocity.y += gravity * Time.deltaTime;

        // เช็คว่าผู้เล่นอยู่บนพื้นหรือไม่ และกำหนดค่าแรงโน้มถ่วงใหม่
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f; // ป้องกันการลอยของตัวละคร
        }

        // ทำให้ตัวละครเคลื่อนที่ตามแรงโน้มถ่วง
        controller.Move(playerVelocity * Time.deltaTime);

        // Debug.Log(playerVelocity.y); // ใช้สำหรับดูค่าความเร็วในแนวแกน Y
    }

    public void Jump()
    {
        if (isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpH * -3.0f * gravity);
        }
    }

    public void Crouch()
    {
        crouching = !crouching;
        crouchTimer = 0f;
        lerpCrouch = true;
    }
    public void Sprint()
    {
        sprinting = !sprinting;
        if (sprinting)
            speed = 8f;
        else
            speed = 5f;
    }
}

