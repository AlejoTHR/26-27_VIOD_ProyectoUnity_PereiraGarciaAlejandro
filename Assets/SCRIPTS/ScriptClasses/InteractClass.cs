using UnityEngine;

public class InteractClass : MonoBehaviour
{
    [Header("------INTERACTABLE------")]
    public bool canInteract;


    virtual public bool IsInteractable(){
        return canInteract;
    }

    virtual public void OnInteract(){ }

 

}
