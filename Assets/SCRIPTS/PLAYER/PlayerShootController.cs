using UnityEngine;
using UnityEngine.UIElements;

public class PlayerShootController : MonoBehaviour
{
    // GET INPUT SYSTEM
    public InputSystem_Actions _input;

    [Header("------Ammunition------")]
    public float CurrentAmmo;
    public GameObject[] dicePouch;

    [Header("------Shooting------")]
    public Transform _origin;
    public Transform _camera;
    public float bulletSpeed;
    public Vector3 ShootDirection;

    private void Start()
    {       
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();
    }

    public void Shoot()
    {
        Debug.DrawRay(_origin.position, ShootDirection * 10f, Color.red);

        if (_input.Player.Shoot.WasPerformedThisFrame() && CurrentAmmo > 0) // SHOOT INPUT
        {
            GameObject bulletShoot = Instantiate(dicePouch[0], _origin.position, _origin.rotation);
            bulletShoot.GetComponent<Rigidbody>().AddForce(ShootDirection * bulletSpeed);

            // AMMO
            CurrentAmmo--;
        }
    }

    public void Reload()
    {

        // REALOD INPUT
        if (_input.Player.Reload.WasPerformedThisFrame()){

            // RANDOM AMMOUNT OF BULLETS
            CurrentAmmo = Random.Range(1, (int)dicePouch[0].GetComponent<BulletClass>().diceSize + 1);


        }
    }

    private void Update()
    {
        transform.TransformDirection(_origin.position);
        Reload();
        Shoot();
    }


}
