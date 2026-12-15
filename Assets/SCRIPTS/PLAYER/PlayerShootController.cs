using System.Collections;
using UnityEngine;

public class PlayerShootController : MonoBehaviour
{
    // GET INPUT SYSTEM
    public InputSystem_Actions _input;
    public DiceKeep _dicekeep;
    public PlayerMeleAttack _playerAttack;
    WeaponAudioController _AudioController;

    [Header("------Ammunition------")]
    public float CurrentAmmo;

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
        _AudioController = GetComponent<WeaponAudioController>();
    }

    public void Shoot()
    {
        if (Manager_Input.Instance.input.Player.Shoot.WasPerformedThisFrame() && CurrentAmmo == 0 && !isReloading && !_playerAttack.isAttaking)
        {
            StartCoroutine(SlowReloadDelay());
        }
        if (Manager_Input.Instance.input.Player.Shoot.WasPerformedThisFrame() && CurrentAmmo > 0 && !isReloading && !_playerAttack.isAttaking) // SHOOT INPUT
        {
            StartCoroutine(ShootKnockback());

            _AudioController.PlaySoundShoot();

            // INSTANTIATE
            GameObject bulletShoot = Instantiate(_dicekeep.loadedDice, _origin.position, _origin.rotation);

            // PROJECTILE BEHAVIOUR
            bulletShoot.GetComponent<Rigidbody>().AddForce(_camera.forward * bulletSpeed);

            // ADD IMPRESCISENESS
            bulletShoot.GetComponent<Rigidbody>().AddRelativeForce(new Vector3(Random.Range(forceMin.x, forceMax.x), Random.Range(forceMin.y, forceMax.y), Random.Range(forceMin.z, forceMax.z)));

            // REDUCE AMMO
            CurrentAmmo--;

            if (CurrentAmmo <= 0) // CONSUME DIE WHEN RUNS OUT OF AMMO
            {
                _dicekeep.loadedDice = null;
            }
        }
   

    }
    IEnumerator ShootKnockback()
    {
        transform.position += -transform.forward*0.05f;
        yield return new WaitForSeconds(0.05f);
        transform.position += transform.forward * 0.05f;
        yield return new WaitForSeconds(0.05f);

    }

    public void Reload()
    {
        if (PlayerPrefs.GetInt("OnOnlyReloadEmpty") == 0)
        {
            if (Manager_Input.Instance.input.Player.Reload.WasPerformedThisFrame() && _dicekeep.dicePouch.Count > 0 && !isReloading && !_playerAttack.isAttaking)
            {
                StartCoroutine(ReloadDelay());
            }
        }
        else if (PlayerPrefs.GetInt("OnOnlyReloadEmpty") == 1)
        {
            if (Manager_Input.Instance.input.Player.Reload.WasPerformedThisFrame() && _dicekeep.dicePouch.Count > 0 && !isReloading && !_playerAttack.isAttaking && CurrentAmmo <=0)
            {
                StartCoroutine(ReloadDelay());
            }
        }


    }
    IEnumerator ReloadDelay()
    {
        isReloading = true;

        _AudioController.PlaySoundReload();

        transform.Rotate(new Vector3(0, 0, 45));
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        transform.Rotate(new Vector3(0, 0, -45));

        yield return new WaitForSeconds(0.1f);

        // LOAD DICE FORM POUCH
        _dicekeep.loadedDice = _dicekeep.dicePouch[0];
        // CONSUMES DICE FORM POUCH
        _dicekeep.dicePouch.Remove(_dicekeep.dicePouch[0]);

        // RANDOM AMMOUNT OF BULLETS BASED ON DICE
        CurrentAmmo = Random.Range(1, (int)_dicekeep.loadedDice.GetComponent<BulletClass>().diceSize + 1);

        reloadTimer = 0;
        isReloading = false;
    }
    IEnumerator SlowReloadDelay()
    {
        isReloading = true;

        _AudioController.PlaySoundReload();

        transform.Rotate(new Vector3(0, 0, 45));
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);

        _AudioController.PlaySoundReload();

        transform.position += transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position -= transform.up * 0.05f;
        yield return new WaitForSeconds(0.1f);
        transform.position += transform.up * 0.05f;
        transform.Rotate(new Vector3(0, 0, -45));

        yield return new WaitForSeconds(0.1f);

        // LOAD DICE FORM POUCH
        _dicekeep.loadedDice = _dicekeep.dicePouch[0];
        // CONSUMES DICE FORM POUCH
        _dicekeep.dicePouch.Remove(_dicekeep.dicePouch[0]);

        // RANDOM AMMOUNT OF BULLETS BASED ON DICE
        CurrentAmmo = Random.Range(1, (int)_dicekeep.loadedDice.GetComponent<BulletClass>().diceSize + 1);

        reloadTimer = 0;
        isReloading = false;
    }

    private void Update()
    {

        Reload();

        Shoot();


    }

    private void OnDestroy()
    {
        Manager_Input.Instance.input.Player.Disable();
        Manager_Input.Instance.input.UI.Disable();
    }


}
