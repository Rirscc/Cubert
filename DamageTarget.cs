using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageTarget : ITargetBehavior
{
    public int damageAmount = 20; // จำนวนเลือดที่ลด

    public void OnHit(Targett targett, PlayerHP playerHealth)
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount); // ลดเลือด
        }
        //targett.Respawn(); // เปลี่ยนตำแหน่งเป้าใหม่
    }

}
