using UnityEngine;

public class Interact_RefillDice : InteractClass
{
    [Header("------DICE TO ADD------")]
    public GameObject refillDice;
    public int refillDiceAmount;

    public override void OnContact(Collider player)
    {
        int randomRefill = Random.Range(1,refillDiceAmount+1);
        if (player.gameObject.GetComponent<DiceKeep>())
        {
            for (int i = 0; i < randomRefill; i++)
            {
                player.gameObject.GetComponent<DiceKeep>().dicePouch.Add(refillDice);
            }
            player.gameObject.GetComponent<DiceKeep>().CountDice();
            player.gameObject.GetComponent<DiceKeep>().NextDice();
        }

    }

    private void OnTriggerEnter(Collider player)
    {
        if (player.CompareTag(detectTag))
        {
            OnContact(player);
        }


    }


    private void OnDrawGizmos()
    { 
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
    }
}
