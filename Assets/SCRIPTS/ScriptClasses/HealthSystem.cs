using UnityEngine;

public class HealthSystem : MonoBehaviour
{

    [Header("Health")]
    public int HealthCurrent;
    public int HealthMax;
   

    private void Start()
    {
        HealthCurrent = HealthMax;
    }

    protected int getHealth(){
        return HealthCurrent;
    }
    protected int getMaxHealth(){
        return HealthMax;
    }
    
    public virtual void ApplyDamage(int DamageValue) {
        // APPLY DAMAGE
        HealthCurrent -= DamageValue;
        // LIMIT DAMAGE TO 0
        if (HealthCurrent <= 0) HealthCurrent = 0;
    }

    public virtual void Applyhealing(int HealingValue) {
        // APPLY HEALING
        HealthCurrent += HealingValue;
        // LIMIT HEALING TO MAX HEALTH
        if (HealthCurrent >= HealthMax) HealthCurrent = HealthMax;

    }


}
