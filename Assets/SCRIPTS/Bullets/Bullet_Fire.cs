using UnityEngine;

public class Bullet_Fire : BulletClass
{

    [Header("------FIRE DAMAGE OVER TIME------")]
    public int dmgPerTick;
    public int ticksAmmount;
    public float ticksInterval;


    private void Start()
    {
        BulletStart();
    }

    public override void ApplyBulletDamage(Collider hit)
    {
        if (hit.GetComponent<HealthSystem>())
        {
            Debug.Log("DAMAGE");
            hit.GetComponent<HealthSystem>().ApplyDamage((int)DamageValue, Color.yellow);
        }
    }

    public override void ApplyBulletKnockBack(Collider hit)
    {
        if (hit.GetComponent<Rigidbody>())
        {
            hit.GetComponent<Rigidbody>().AddForce(rb.linearVelocity * KnockbackValue);
        }

    }
     
    public override void ApplyBulletEffect(Collider hit)
    {
        if (hit.GetComponent<StatusEffectController>())
        {
            hit.GetComponent<StatusEffectController>().ApplyBurn(ticksAmmount, dmgPerTick, ticksInterval);
        }

    }

    public override void OnImpact(Collider hit)
    {
        ApplyBulletDamage(hit);
        ApplyBulletKnockBack(hit);

        ApplyBulletEffect(hit);

        Destroy(gameObject);
    }
    private void FixedUpdate()
    {
        Collider[] overlaped = Physics.OverlapSphere(transform.position, detectionRadius, DetectLayer);
        if (overlaped.Length > 0)
        {
            OnImpact(overlaped[0]);
        }

    }

}
