using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectController : MonoBehaviour
{
    HealthSystem _healthSys;
    public List<int> burnTickTimers = new List<int>();

    private void Start()
    {
        _healthSys = GetComponent<HealthSystem>();
    }

    public void ApplyBurn(int ticks, int damageValue, float tickInterval)
    {
        if(burnTickTimers.Count >= 0)
        {
            burnTickTimers.Add(ticks);
            StartCoroutine(Burm(damageValue, tickInterval));
        }
        else
        {
            burnTickTimers.Add(ticks);
        }
    }
    IEnumerator Burm(int damageValue, float tickInterval)
    {
        while(burnTickTimers.Count > 0)
        {
            for (int i = 0; i < burnTickTimers.Count; i++)
            {
                burnTickTimers[i]--;
            }
            _healthSys.ApplyDamage(damageValue, Color.red);
            burnTickTimers.RemoveAll(i => i == 0);
            yield return new WaitForSeconds(tickInterval);

        }
    }




}
