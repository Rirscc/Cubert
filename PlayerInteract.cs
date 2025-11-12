using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{ 
    private Camera cam; // อ้างอิงถึงกล้องของผู้เล่น
    [SerializeField]
    private float distance = 3f; // ระยะที่ผู้เล่นสามารถโต้ตอบกับวัตถุได้
    [SerializeField]
    private LayerMask mask; // กำหนด Layer ที่สามารถตรวจจับได้ (ป้องกันการตรวจจับวัตถุที่ไม่ต้องการ)
    private PlayerUI playerUI; // อ้างอิง UI ของผู้เล่น
    private InputManeger inputManeger; // อ้างอิงตัวจัดการอินพุตของผู้เล่น

    // Start is called before the first frame update
    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked; // ล็อคเคอร์เซอร์ให้อยู่ตรงกลางจอ
        cam = GetComponent<PlayerLook>().cam; // ดึงค่ากล้องจาก PlayerLook
        playerUI = GetComponent<PlayerUI>(); // ดึงค่าของ PlayerUI
        inputManeger = GetComponent<InputManeger>(); // ดึงค่าของ InputManager
    }

    // Update is called once per frame
    void Update()
    {
        playerUI.UpdateText(string.Empty); // รีเซ็ตข้อความ UI เป็นค่าว่าง
        Ray ray = new Ray(cam.transform.position, cam.transform.forward); // สร้าง Ray ที่ออกจากตำแหน่งกล้องไปข้างหน้า
        Debug.DrawRay(ray.origin,ray.direction * distance);  // แสดง Debug เส้น Ray ใน Scene เพื่อดูเส้นทางของ Raycast
        RaycastHit hitInfo; // ตัวแปรเก็บข้อมูลของวัตถุที่ถูก Raycast ตรวจจับ
        if (Physics.Raycast(ray, out hitInfo, distance, mask)) // ยิง Ray ไปข้างหน้า ตรวจจับวัตถุในระยะ distance และเฉพาะ Layer ที่กำหนดใน mask
        {
            if (hitInfo.collider.GetComponent<Interactable>() != null)  // ตรวจสอบว่ามีคอมโพเนนต์ Interactable ติดอยู่กับวัตถุที่ถูก Ray ชนหรือไม่
            {
                Interactable interactable = hitInfo.collider.GetComponent<Interactable>();  // ดึงคอมโพเนนต์ Interactable จากวัตถุที่ถูกตรวจจับ
                playerUI.UpdateText(interactable.promptMessage); // แสดงข้อความ promptMessage บน UI เพื่อแจ้งให้ผู้เล่นรู้ว่าสามารถโต้ตอบกับวัตถุได้
                if (inputManeger.onFoot.Interact.triggered) // ตรวจสอบว่าผู้เล่นกดปุ่มโต้ตอบหรือไม่
                {
                    interactable.BaseInteract(); // เรียกใช้ฟังก์ชันโต้ตอบของวัตถุ
                    Debug.Log("Iteract");
                }
                
            }
        }
    }
}
