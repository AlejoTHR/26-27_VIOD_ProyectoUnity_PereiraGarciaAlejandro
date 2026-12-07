using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemyFollower : MonoBehaviour
{

    HealthSystem healthSys;
    Rigidbody rb;

    [Header("------FOLLOWING------")]
    public float maxSpeed;
    public float speed;

    [Header("------DETECTION------")]
    public Collider[] hitColliders;
    public RaycastHit Hit;
    public float sightRange;
    public float detectionRange;
    public GameObject target;
    [Header("------STATES------")]
    public bool seePlayer;
    public bool isRaging;
    [Header("------ATTACK------")]
    public int dmgValue;
    public int kncokbackValue;
    public bool onKcnoback;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        healthSys = GetComponent<HealthSystem>();

    }

    public void PlayerDetection()
    {
        if (!seePlayer)
        {
            hitColliders = Physics.OverlapSphere(transform.position, detectionRange);
            foreach (Collider collided in hitColliders)
            {
                if (collided.CompareTag("Player"))
                {
                    target = collided.gameObject;
                    seePlayer = true;
                }
            }
        }

        else
        {
            if (Physics.Raycast(transform.position, (target.transform.position - transform.position), out Hit, sightRange))
            {
                if (!Hit.collider.CompareTag("Player"))
                {
                    seePlayer = false;
                }
                else
                {
                    Vector3 Dir = Hit.transform.position - transform.position;
                    float dist = Dir.magnitude;
                    Vector3 Destiny = Dir / dist;

                    Vector3 Move = new Vector3(Destiny.x, 0, Destiny.z);
                    rb.linearVelocity = Move * speed;
                    transform.forward = Move;
                }


            }
        }
    }
    public void DEAHT()
    {
        if(healthSys.HealthCurrent <= 0)
        {
            Destroy(gameObject);
        }
    }


    private void Update()
    {
        PlayerDetection();
        DEAHT();
    }

    public void DealDamage(Collider target)
    {
        if (target.GetComponent<HealthSystem>())
        {
            target.GetComponent<HealthSystem>().ApplyDamage(dmgValue);
        }
    }
    public void ApplyKnockback(Collider target)
    {
        if (target.GetComponent<HealthSystem>())
        {
            target.GetComponent<HealthSystem>().ApplyDamage(dmgValue);
        }
    }
    public void ATTACK(Collider target)
    {
        DealDamage(target);
        ApplyKnockback(target);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ATTACK(collision.collider);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
