using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using Unity.VisualScripting;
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

    [Header("------Delay------")]
    public float reloadTimer;
    public float reloadTimerMax;
    public bool isReloading = false;

    [Header("------DEVIATION------")]
    public Vector3 forceMin = new Vector3(-1, -1, 50);
    public Vector3 forceMax = new Vector3(1, 1, 100);
    private void Awake()
    {
        reloadTimer = reloadTimerMax;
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
        /// YOU CAN RELOAD WHENEVER YOU WANT

        // REALOD INPUT ONLY WHEN RAN OUT OF BULLETS
        if (_input.Player.Reload.WasPerformedThisFrame() && CurrentAmmo <= 0 && dicePouch.Count > 0)
        {
            reloadTimer -= Time.deltaTime;
            isReloading = true;

            if (reloadTimer <= 0 && isReloading)
            {

                StartCoroutine(ReloadWiggle()); // RELOAD LINE IS IN HERE

                // LOAD DICE FORM POUCH
                loadedDice = dicePouch[0];

                // CONSUMES DICE FORM POUCH
                dicePouch.Remove(dicePouch[0]);

                reloadTimer = reloadTimerMax;
                isReloading = false;
            }



        }


    }
    IEnumerator ReloadWiggle()
    {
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


        // RANDOM AMMOUNT OF BULLETS BASED ON DICE
        CurrentAmmo = Random.Range(1, (int)loadedDice.GetComponent<BulletClass>().diceSize + 1);
    }

    private void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();
    }


    private void Update()
    {

        Reload();
        Shoot();


    }


}
