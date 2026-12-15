using UnityEngine;

public class BulletClass : MonoBehaviour
{
    public enum DamageType
    {
        BLANK_DMG = 0,
        FIRE_DMG = 1,
        ELECTRIC_DMG = 2,
        ICE_DAMAGE = 3,
    }
    public enum DiceSize
    {
        D4 = 4,
        D6 = 6,
        D8 = 8,
        D10 = 10,
        D12 = 12,
        D20 = 20,
    }

    [Header("------Bullet Stats------")]
    public float DamageValue;
    public float KnockbackValue;
    public float detectionRadius;
    public DiceSize diceSize;
    public DamageType damageType;

    public virtual void ApplyBulletDamage(Collider hit) { }
    public virtual void ApplyBulletKnockBack(Collider hit) { }
    public virtual void ApplyBulletEffect(Collider hit) { }
    public virtual void OnImpact(Collider hit) {}

    [Header("------PROJECTILE------")]
    public float disappearTime = 5f;
    public Rigidbody rb;
    public LayerMask DetectLayer;

    public virtual void BulletStart()
    {
        // GET RIGIDBODY
        rb = GetComponent<Rigidbody>();
        // DEACTIVATE GRAVITY
        rb.useGravity = false;
        // SET SELF DESTROY COUNT DOWN
        Destroy(gameObject, disappearTime);

    }

/*
    private void OnDrawGizmos()
    {
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, transform.localScale.x);
        
    }
*/
}
