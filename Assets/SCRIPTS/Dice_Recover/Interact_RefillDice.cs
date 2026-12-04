using UnityEngine;

public class Interact_RefillDice : InteractClass
{
    [Header("------DICE TO ADD------")]
    public GameObject refillDice;
    public int refillDiceAmount;
    public override void OnInteract(Collider player)
    {
        if (player.GetComponent<PlayerShootController>())
        {
            player.GetComponent<PlayerShootController>().dicePouch.Add(refillDice);

        }

    }

    private void Start()
    {
        playerTag = "Player";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsTrigger)
        {
            if(other.CompareTag(playerTag))
            {
                OnInteract(other);
            }


        }


    }

}
