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
            Debug.Log(player);
            player.GetComponent<PlayerShootController>().dicePouch.Add(refillDice);

        }

    }

    public override void OnContact(Collider hit)
    {
        Debug.Log(hit);

    }

    private void Start()
    {
        playerTag = "Player";
    }

    private void Update()
    {
        RaycastHit hit;
        if (Physics.OverlapBox(transform.position, Vector3.one*2f, Quaternion.identity, playerMask)[0] != null){
            Collider player = Physics.OverlapBox(transform.position, Vector3.one * 2f, Quaternion.identity, playerMask)[0];
            OnContact(player);

        }

       

    }

    private void OnDrawGizmos()
    { 
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
    }

}
