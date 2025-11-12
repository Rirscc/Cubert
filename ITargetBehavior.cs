using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ITargetBehavior
{
    void OnHit(Targett target, PlayerHP playerHealth); // ฟังก์ชันที่เรียกเมื่อโดนยิง
}
