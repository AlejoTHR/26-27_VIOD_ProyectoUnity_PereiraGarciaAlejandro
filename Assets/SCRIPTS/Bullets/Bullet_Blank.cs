using UnityEngine;

public class Bullet_Blank : BulletClass
{

    private void Start()
    {
        BulletStart();
    }

    public override void OnImpact(Collision other)
    {
        // APPLY DAMAGE
        other.collider.GetComponent<HealthSystem>()?.ApplyDamage((int)DamageValue);
        Debug.Log(other.collider.GetComponent<HealthSystem>().HealthCurrent);
       
    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.collider.CompareTag("Enemy"))
        {
            Debug.Log(col.collider);

            OnImpact(col);
        }

        // DESTROY SELF ON IMPACT
        Destroy(gameObject);
    }

}
