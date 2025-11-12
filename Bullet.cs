using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Transform hitTransform = collision.transform;
        if(hitTransform.CompareTag("Player")) //ตรวจสอบว่าชนกับเเท็ค "Player"
        {
            Debug.Log("Hit Player");
            hitTransform.GetComponent<PlayerHP>().TakeDamage(10); //หากใช้ให้ดึงPlayerHPมาใช้
        }
        Destroy(gameObject);
    }
}

