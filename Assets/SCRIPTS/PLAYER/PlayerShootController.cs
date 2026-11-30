using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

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
    public float ShootDistance;
    public Vector3 ShootDirection;
    public Vector3 objective;
    public LayerMask LayerDetect;

    [Header("------DEVIATION------")]
    public Vector3 forceMin = new Vector3(-1, -1, 50);
    public Vector3 forceMax = new Vector3(1, 1, 100);

    public void Shoot()
    {

        if (_input.Player.Shoot.WasPerformedThisFrame() && CurrentAmmo > 0) // SHOOT INPUT
        {
            // INSTANTIATE
            GameObject bulletShoot = Instantiate(dicePouch[0], _origin.position, _origin.rotation);

            // PROJECTILE BEHAVIOUR
            bulletShoot.GetComponent<Rigidbody>().AddForce(objective.normalized * bulletSpeed);

            // ADD IMPRESCISENESS
            bulletShoot.GetComponent<Rigidbody>().AddRelativeForce(new Vector3(Random.Range(forceMin.x, forceMax.x), Random.Range(forceMin.y, forceMax.y), Random.Range(forceMin.z, forceMax.z)));

            // REDUCE AMMO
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

    public void Aim()
    {
        ShootDirection = (_camera.transform.position + _camera.forward * ShootDistance) - _origin.position;

        Debug.DrawRay(_origin.position, ShootDirection * ShootDistance, Color.red);
        RaycastHit hit;
        if (Physics.Raycast(_origin.position, _camera.forward, out hit, ShootDistance, LayerDetect))
        {
            Debug.DrawRay(_origin.position, ShootDirection * ShootDistance, Color.green);
            objective = hit.point - _origin.position;
        }
        else
        {


        }

    }

    private void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();
    }


    private void Update()
    {

        Aim();
        Reload();
        Shoot();


    }


}
