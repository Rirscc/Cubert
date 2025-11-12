using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public bool useEvents;  // ตัวแปรกำหนดว่าจะใช้ Event System หรือไม่
    [SerializeField]
    public string promptMessage;  // ข้อความที่จะแสดงเมื่อผู้เล่นมองไปที่วัตถุ

    public virtual string OnLook() // ฟังก์ชันที่ใช้เมื่อผู้เล่นมองไปที่วัตถุ
    {
        return promptMessage; // ส่งข้อความที่กำหนดกลับไป
    }

    public void BaseInteract()  // ฟังก์ชันหลักสำหรับโต้ตอบกับวัตถุ
    {
        if (useEvents) //ถ้าใช้ Event System
            GetComponent<InteractionEvent>().OnInteract.Invoke(); // เรียกใช้งาน Event
        Interact(); //// เรียกใช้เมธอด Interact (ซึ่งสามารถถูก override ได้)
    }
    protected virtual void Interact()
    {
   
    }
}
