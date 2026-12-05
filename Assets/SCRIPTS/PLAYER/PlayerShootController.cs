using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShootController : MonoBehaviour
{
    // GET INPUT SYSTEM
    public InputSystem_Actions _input;

    [Header("------Ammunition------")]
    public float CurrentAmmo;
    public List<GameObject> dicePouch = new List<GameObject>();
    public GameObject loadedDice;

    [Header("------Shooting------")]
    public Transform _origin;
    public Transform _camera;
    public float bulletSpeed;
    public float ShootDistance;
    public Vector3 ShootDirection;
    public Vector3 objective;
    public LayerMask LayerDetect;

    // REVISE TO MAKE WITH REAL TIMERS
    [Header("------Delay------")]
    public float reloadTimer;
    public float reloadTimerMax;
    public bool isReloading;

    [Header("------DEVIATION------")]
    [SerializeField] Vector3 forceMin = new Vector3(-1, -1, 50);
    [SerializeField] Vector3 forceMax = new Vector3(1, 1, 100);


    private void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();
        Cursor.lockState = CursorLockMode.Locked;

    }
    public void Shoot()
    {

        if (_input.Player.Shoot.WasPerformedThisFrame() && CurrentAmmo > 0 && !isReloading) // SHOOT INPUT
        {
            // INSTANTIATE
            GameObject bulletShoot = Instantiate(loadedDice, _origin.position, _origin.rotation);

            // PROJECTILE BEHAVIOUR
            bulletShoot.GetComponent<Rigidbody>().AddForce(_camera.forward * bulletSpeed);

            // ADD IMPRESCISENESS
            bulletShoot.GetComponent<Rigidbody>().AddRelativeForce(new Vector3(Random.Range(forceMin.x, forceMax.x), Random.Range(forceMin.y, forceMax.y), Random.Range(forceMin.z, forceMax.z)));

            // REDUCE AMMO
            CurrentAmmo--;

            if (CurrentAmmo <= 0) // CONSUME DIE WHEN RUNS OUT OF AMMO
            {
                loadedDice = null;
            }

        }
    }


    public void Reload()
    { 
        // REALOD INPUT ONLY WHEN RAN OUT OF BULLETS AND IS NOT RELOADING
        if (_input.Player.Reload.WasPerformedThisFrame() && dicePouch.Count > 0 && !isReloading)
        {
            StartCoroutine(ReloadDelay()); 
        }


    }
    IEnumerator ReloadDelay()
    {
        isReloading = true;

        transform.position -= transform.up * 0.1f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.1f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.1f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.1f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.1f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.1f;
        yield return new WaitForSeconds(0.1f);

        // LOAD DICE FORM POUCH
        loadedDice = dicePouch[0];
        // CONSUMES DICE FORM POUCH
        dicePouch.Remove(dicePouch[0]);

        // RANDOM AMMOUNT OF BULLETS BASED ON DICE
        CurrentAmmo = Random.Range(1, (int)loadedDice.GetComponent<BulletClass>().diceSize + 1);

        reloadTimer = 0;
        isReloading = false;
    }


    private void Update()
    {

        Reload();


        Shoot();


    }


}
