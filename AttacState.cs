using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttacState : BaseState
{
    private float moveTimer;
    private float losePlayerTimer;
    private float shotTimer;


    void Start()
    {
       
    }

    public override void Enter()
    {
        
    }

    public override void Exit()
    {
        
    }

    public override void Perform() //สำหรับมองเเละไล่ตามเพลเยอร์
    {
        if (enemy.CanSeePlayer())
        {
            losePlayerTimer = 0;
            moveTimer += Time.deltaTime;
            shotTimer += Time.deltaTime;
            enemy.transform.LookAt(new Vector3(enemy.Player.transform.position.x, enemy.transform.position.y, enemy.Player.transform.position.z));
            if(shotTimer > enemy.fireRate)
            {
                Shoot();
            }
            if (moveTimer > Random.Range(3, 7))
            {
                enemy.Agent.SetDestination(enemy.transform.position + (Random.insideUnitSphere * 5));
                moveTimer = 0;
            }
            enemy.LastKnowPos = enemy.Player.transform.position;
        }
        else //หากไม่เห็น เพลเยอร์ นานกว่า 2 วิ กลับเป็น เสตจปกติ
        {
            losePlayerTimer += Time.deltaTime;
            if (losePlayerTimer > 2)
            {
                stateMachine.ChangeState(new SearchState());
            }
        }
    }
    
    public void Shoot() //สำหรับดึง pre/bullet มาใช้จาก Resources เเละยิงออกไป
    {
        //store refernce to gun barrel
        Transform gunbarrel = enemy.gunBarrel;
        //instantiate a new bullet
        GameObject bullet = GameObject.Instantiate(Resources.Load("pre/Bullet") as GameObject,gunbarrel.position, enemy.transform.rotation);
        //calculate the direction to the player
        Vector3 shootDirection = (enemy.Player.transform.position - gunbarrel.transform.position).normalized;
        //add force rigidbody of the buulet
        bullet.GetComponent<Rigidbody>().velocity = shootDirection * 40; //Quaternion.AngleAxis(Random.Range(-2f,2f),Vector3.up) * shootDirection * 40; จะมีความเเม่นยำที่น้อยลง
        Debug.Log("Shoot");
        shotTimer = 0;
    }
    

    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        
    }
}
