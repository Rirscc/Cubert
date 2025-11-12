using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAndRespawn : ITargetBehavior
{
    public void OnHit(Targett target, PlayerHP playerHealth)
    {
        target.Respawn(); // เป้าหมายเปลี่ยนตำแหน่งใหม่
    }
}
