using UnityEngine;

public class Interact_RefillDice : InteractClass
{
    [Header("------DICE TO ADD------")]
    public GameObject refillDice;
    public int refillDiceAmount;

    [Header("-----GAME FEEL------")]
    public GameObject parent;
    AudioSource Audio;
    private void Start()
    {
        Audio = GetComponent<AudioSource>();
    }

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

            Audio.Play();
            Destroy(parent,0.8f);
        }
    }

    private void OnTriggerEnter(Collider player)
    {
        if (player.CompareTag(detectTag))
        {
            OnContact(player);
        }
    }

    private void OnDestroy()
    {
        Tutorial.Instance.hasCollect = true;
    }

    private void OnDrawGizmos()
    { 
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
    }
}
