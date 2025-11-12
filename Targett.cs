using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Targett : MonoBehaviour
{
    private ITargetBehavior targetBehavior; // เก็บพฤติกรรมของเป้าหมาย
    private MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>(); // ดึง Renderer ของเป้าหมาย
        RandomizeBehavior(); // สุ่มประเภทเป้าเมื่อเริ่มเกม
    }

    public void SetBehavior(ITargetBehavior newBehavior, Color color)
    {
        targetBehavior = newBehavior;
        meshRenderer.material.color = color; // เปลี่ยนสีของเป้าหมาย
    }

    public void GotShot(PlayerHP playerHealth)
    {
        targetBehavior.OnHit(this, playerHealth);
        Respawn(); // ทุกเป้าจะเปลี่ยนตำแหน่งใหม่เมื่อถูกยิง
    }

    public void Respawn()
    {
        float newX = Random.Range(-8f, -8f);
        float newY = Random.Range(1f, 5f);
        float newZ = Random.Range(-5f, 5f);

        transform.position = new Vector3(newX, newY, newZ);
        RandomizeBehavior();
    }
    private void RandomizeBehavior()
    {
        int behaviorType = Random.Range(0, 2);
        if (behaviorType == 0)
            SetBehavior(new HealingTarget(), Color.green); // เป้าเพิ่มเลือด (สีเขียว)
        else
            SetBehavior(new DamageTarget(), Color.red); // เป้าลดเลือด (สีแดง)
    }
}
