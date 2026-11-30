using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Shooting : MonoBehaviour
{

    private Camera mainCam;
    private Vector3 mousePos;
    public GameObject bullet;
    public Transform bulletTransform;
    public bool canFire;
    private float timer;
    public float timeBetweenFiring = 0.3f;
    private float meleeDuration = 0.15f;
    private float meleeTimer;
    public float bulletLifetime = 2f;
    public GameObject Melee;
    private PlayerController player;
    public int currentAmmo;
    public int maxAmmo = 30;
    public TMP_Text ammoText;
    void Start()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        player = FindFirstObjectByType<PlayerController>();

        GameObject ammoObj = GameObject.Find("AmmoText");
        if (ammoObj != null)
        {
            ammoText = ammoObj.GetComponent<TMP_Text>();
        }
        else
        {
            Debug.LogWarning("AmmoText não encontrado na cena");
        }

        currentAmmo = maxAmmo;
        AmmoItem.OnAmmoCollect += Ammo;
        UpdateAmmoUI();
    }

    void Update()
    {
        CheckMeleeTimer();

        mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);

        Vector3 rotation = mousePos - transform.position;

        float rotZ = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, rotZ);

        if (!canFire)
        {
            timer += Time.deltaTime;
            if (timer > timeBetweenFiring)
            {
                canFire = true;
                timer = 0;
            }
        }


        if (Input.GetMouseButton(0) && canFire)
        {
            if (currentAmmo <= 0)
            {
                canFire = false;
            } else {
                currentAmmo--;
                UpdateAmmoUI();
                canFire = false;

                Vector2 attackDirecao = ((Vector2)mousePos - (Vector2)player.transform.position).normalized;
                player.PlayAttack(attackDirecao);

                GameObject newBullet = Instantiate(bullet, bulletTransform.position, Quaternion.identity);
                Destroy(newBullet, bulletLifetime);
                OnAttack();
            }
        }

    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
            ammoText.text = "Munição: " + currentAmmo + " / " + maxAmmo;
    }

    void Ammo(int amount)
    {
        currentAmmo += amount;
        if (currentAmmo > maxAmmo)
        {
            currentAmmo = maxAmmo;
        }

        UpdateAmmoUI();
    }

    void OnDestroy()
    {
        AmmoItem.OnAmmoCollect -= Ammo;
    }

    void OnAttack()
    {
        Melee.SetActive(true);
        meleeTimer = meleeDuration;
    }

    void CheckMeleeTimer()
    {
        if (meleeTimer > 0f)
        {
            meleeTimer -= Time.deltaTime;

            if (meleeTimer <= 0f)
            {
                Melee.SetActive(false);
            }
        }
    }
}