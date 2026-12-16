using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Gun : MonoBehaviour
{
    private Camera playerCamera;
    private Animator animator;
    public TMP_Text ammoText;
    public Image reloadCircle;
    public GameObject playerCanvas;

    private Transform muzzle;

    public int clipAmmo;
    public int gunAmmo;

    public int maxClipAmmo;
    public int maxGunAmmo;

    private float shootCounter;
    public float shootCooldown;

    public float reloadDuration;

    public bool isAutomatic;

    public float maxAimDistance;

    public GameObject bulletPrefab;
    public float bulletSpeed;
    public LayerMask aimLayers;

    public GameObject shootSound;
    public GameObject reloadSound;

    private bool isReloading;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootCounter = 0.0f;
        isReloading = false;

        playerCamera = transform.parent.GetComponent<Camera>();
        muzzle = transform.GetChild(0);
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(shootCounter < shootCooldown)
        {
            shootCounter += Time.deltaTime;
        }

        //If there is ammo
        if(clipAmmo > 0)
        {
            //If it is automatic
            if (isAutomatic)
            {
                //While left click
                if (Input.GetMouseButton(0))
                {
                    //Shoot
                    Shoot();
                }
            }
            //If it is NOT automatic
            else
            {
                //On left click (once)
                if (Input.GetMouseButtonDown(0))
                {
                    //Shoot
                    Shoot();
                }
            }

        }

        //Reload
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartReload();
        }
    }

    void Shoot()
    {
        if (shootCounter > shootCooldown)
        {
            //Spawn sound effect
            Instantiate(shootSound, transform.position, Quaternion.identity);

            //Reset counter
            shootCounter = 0.0f;

            //Subtract 1 ammo from clip
            clipAmmo--;

            //Update ammo text
            UpdateAmmoText();

            //Play shoot animation
            animator.Play("Gun_Shoot");

            //Bullet logic

            // STEP 1: Create a ray from the center of the screen.
            Ray ray = playerCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            );

            // This will store the point where the bullet should travel.
            Vector3 aimPoint;

            // STEP 2: Check if the ray hits an object.
            if (Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimLayers))
            {
                // Something was hit.
                // Aim toward the exact position where the ray collided.
                aimPoint = hit.point;
            }
            else
            {
                // Nothing was hit.
                // Aim toward a point far away in the direction
                // the camera is facing.
                aimPoint = ray.GetPoint(maxAimDistance);
            }

            // STEP 3: Calculate the direction from the muzzle to the aiming point.
            Vector3 direction = (aimPoint - muzzle.position).normalized;

            // STEP 4: Spawn the bullet at the tip of the gun.
            GameObject bullet = Instantiate(
                bulletPrefab,
                muzzle.position,
                Quaternion.LookRotation(direction)
            );

            // STEP 5: Get the bullet's Rigidbody.
            Rigidbody rb = bullet.GetComponent<Rigidbody>();

            // STEP 6: Make the bullet travel toward the aiming point.
            rb.linearVelocity = direction * bulletSpeed;
        }
    }

    void UpdateAmmoText()
    {
        ammoText.text = clipAmmo.ToString() + "/" + gunAmmo.ToString();
    }

    void StartReload()
    {
        if (!isReloading)
        {
            StartCoroutine(Reload());
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;

        //If there is ammo
        if (gunAmmo > 0 && clipAmmo < maxClipAmmo)
        {
            //Play sound effect
            Instantiate(reloadSound, transform.position, Quaternion.identity);

            //Disable player canvas
            playerCanvas.SetActive(false);

            //Reset reload circle fill
            reloadCircle.fillAmount = 0.0f;

            //Enable the reload UI
            reloadCircle.gameObject.SetActive(true);

            //Fill reload circle over time
            for (float t = 0.0f; t < 1.0f; t += Time.deltaTime / reloadDuration)
            {
                reloadCircle.fillAmount = Mathf.Lerp(0.0f, 1.0f, t);
                yield return null;
            }

            reloadCircle.fillAmount = 1.0f;

            //Reload logic
            int reloadAmount = maxClipAmmo - clipAmmo;

            //If we dont have enough ammo to reload completely
            if (reloadAmount > gunAmmo)
            {
                //Add to clip
                clipAmmo += gunAmmo;
                //Gun ammo is 0
                gunAmmo = 0;
            }
            //If we have enough ammo to reload completely
            else
            {
                //Add to clip
                clipAmmo += reloadAmount;
                //Subtract from total ammo
                gunAmmo -= reloadAmount;
            }

            UpdateAmmoText();

            //Enable player canvas
            playerCanvas.SetActive(true);

            //Disable the reload UI
            reloadCircle.gameObject.SetActive(false);

        }
        isReloading = false;
    }
}
