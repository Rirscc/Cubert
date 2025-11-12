using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gun : MonoBehaviour
{
    //ดาเมจเเละระยะ
    public float damage = 10f;
    public float range = 100f;

    //ใส่กล้องเเละทำเอฟเฟค
    public Camera fpscam;
    public ParticleSystem muzzleFlash;
    public GameObject impactEffect;

    //เกี่ยวกับปืน
    public int maxAmmo = 10;
    private int currentAmmo;
    public float reloadTime = 1f;
    private bool isReloading = false;

    //สกอเมื่อยิงโดน คิวเบิด
    public float scorePerHit = 0.5f;

    //สำหรับปืนรัว
    public float fireRate = 15f;
    private float nextTimeToFire = 0;

    public Animator animatorr;

    public PlayerHP playerHealth;

    [SerializeField] AudioSource shootingSound;

    void Start()
    {
        if (currentAmmo == -1)
            currentAmmo = maxAmmo;
    }

    void OnEnable()
    {
        isReloading = false;
        animatorr.SetBool("Reloading",false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isReloading)
            return;

        if(currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }
        //if (Input.GetButtonDown("Fire1")) ยิงทีละนัด
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate; //ลบบรรทัดนี้ถ้าอยากยิงทีละนัด
            Shooting();
            shootingSound.Play();
        }
    }
    IEnumerator Reload()
    {
        isReloading = true;
        Debug.Log("Reloading...");

        animatorr.SetBool("Reloading", true);

        yield return new WaitForSeconds(reloadTime - .25f);

        animatorr.SetBool("Reloading", false);

        yield return new WaitForSeconds(.25f);

        currentAmmo = maxAmmo;
        isReloading = false;
    }

    void Shooting()
    {
        muzzleFlash.Play();

        currentAmmo--;

        RaycastHit hit;
        if (Physics.Raycast(fpscam.transform.position, fpscam.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);

            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }

            GameObject impactGO = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(impactGO, 2f);

            if (hit.collider.CompareTag("Enemy")) // ตรวจสอบว่าโดนวัตถุที่มี Tag "Enemy"
            {
                ScoreManager.instance.AddScore(scorePerHit); // เพิ่มคะแนน
            }

            Targett targett = hit.collider.GetComponent<Targett>();
            if (targett != null)
            {
                targett.GotShot(playerHealth); // เรียกพฤติกรรมของเป้าหมาย
            }
        }
    }
}
