using System.Collections;
using System.ComponentModel;
using System.Data;
using UnityEngine;

public class PlayerMeleAttack : MonoBehaviour
{

    
    public Transform cam;
    public PlayerShootController _playerShoot;

    [Header("------ATTACK DETECTION-------")]
    public bool isAttaking;
    public float attackCooldown;
    public float attackDistance;
    public float attackDetectRadius;
    public LayerMask detect;
    public int dmgValue;
    public int KnockbackValue;


    public void AttackDetection()
    {
        RaycastHit hit;
        if (Physics.SphereCast(cam.position, attackDetectRadius, cam.forward, out hit, attackDistance,detect))
        {
            if (hit.collider != null)
            {
                Debug.DrawRay(cam.position, cam.forward * attackDistance, Color.green);
                OnImpactEnemy(hit.collider);
            }
        }
    }
    public void ApplyKnockback(Collider impacted)
    {
        if (impacted.GetComponent<Rigidbody>())
        {
            ///// KNOCKBACK
        }
    }

    public void OnImpactEnemy(Collider impacted)
    {
        if (impacted.GetComponent<HealthSystem>())
        {
            impacted.GetComponent<HealthSystem>().ApplyDamage(dmgValue, Color.white);
        }

    }
    public void MeleAttack()
    {
        // INPUT AND IS NOT ATTACKING AND IS NOT RELOADING
        if (Manager_Input.Instance.input.Player.Attack.WasPressedThisFrame() && !isAttaking && !_playerShoot.isReloading)
        {
            isAttaking = true;

            AttackDetection();

            StartCoroutine(MoveAttack());
            
            StartCoroutine(Attacking());

        }


    }
    IEnumerator MoveAttack()
    {
        yield return new WaitForSeconds(0.1f);
        _playerShoot.transform.position -= _playerShoot.transform.forward * 0.5f;
        yield return new WaitForSeconds(0.1f);
        _playerShoot.transform.position += _playerShoot.transform.forward * 1.5f;
        yield return new WaitForSeconds(0.1f);
        _playerShoot.transform.position -= _playerShoot.transform.forward * 1f;
    }
    IEnumerator Attacking()
    {
        yield return new WaitForSeconds(attackCooldown);
        isAttaking = false;
    }

    private void Update()
    {
        MeleAttack();
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(cam.position + cam.forward * attackDistance, attackDetectRadius);
    //    Gizmos.DrawRay(cam.position, cam.forward * attackDistance);
    //}

}
