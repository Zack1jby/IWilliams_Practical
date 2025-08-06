using UnityEngine;
using System.Collections;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private float gunRange = 100f;
    [SerializeField] private int gunDamage = 20;

    private Ray shootRay;
    private RaycastHit shootHit;
    private int shootableMask;
    private LineRenderer gunLine;
    private Light gunLight;
    private float effectsDisplayTime = .2f;
    private float timeBetweenShots = .5f;
    private bool gunCanFire = true;

    private void Awake()
    {
        shootableMask = LayerMask.GetMask("Shootable");
        gunLine = GetComponent<LineRenderer>();
        gunLight = GetComponent<Light>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && gunCanFire)
        {
            FireGun();
        }
    }

    private void FireGun()
    {
        gunLight.enabled = true;

        gunLine.enabled = true;
        gunLine.SetPosition(0, transform.position);

        shootRay.origin = transform.position;
        shootRay.direction = transform.up;

        if (Physics.Raycast(shootRay, out shootHit, gunRange, shootableMask))
        {
            Enemy enemy = shootHit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(gunDamage);
            }
            gunLine.SetPosition(1, shootHit.point);
        }
        else
        {
            gunLine.SetPosition(1, shootRay.origin + shootRay.direction * gunRange);
        }

        StartCoroutine(StartGunCooldownTimer());
        StartCoroutine(DisableGunEffects());
    }

    private IEnumerator StartGunCooldownTimer()
    {
        gunCanFire = false;
        yield return new WaitForSeconds(timeBetweenShots);
        gunCanFire = true;
    }

    private IEnumerator DisableGunEffects()
    {
        yield return new WaitForSeconds(effectsDisplayTime);
        gunLine.enabled = false;
        gunLight.enabled = false;
    }
}
