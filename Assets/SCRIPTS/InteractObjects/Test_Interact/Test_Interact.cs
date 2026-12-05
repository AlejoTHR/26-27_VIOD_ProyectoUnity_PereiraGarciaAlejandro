using TMPro;
using UnityEngine;

public class Test_Interact : InteractClass
{


    [Header("------INTERACT EFFECT------")]
    public TextMeshPro interact_text;

    public override void OnInteract(Collider player)
    {
        Debug.Log(player);        
        if (interact_text.IsActive())
        {
            interact_text.gameObject.SetActive(false);
        }
        else
        {
            interact_text.gameObject.SetActive(true);
        }

    }

}
