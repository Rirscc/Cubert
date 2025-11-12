using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealingTarget : ITargetBehavior
{
    public int healAmount = 20; // จำนวนเลือดที่เพิ่ม

    public void OnHit(Targett targett, PlayerHP playerHealth)
    {
        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount); // เพิ่มเลือด
        }
        //targett.Respawn(); // เปลี่ยนตำแหน่งเป้าใหม่
    }
}
