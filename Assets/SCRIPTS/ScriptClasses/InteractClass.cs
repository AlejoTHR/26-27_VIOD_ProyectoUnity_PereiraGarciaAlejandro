using UnityEngine;

public class InteractClass : MonoBehaviour
{
    [Header("------INTERACTABLE------")]
    public bool canInteract;
    public LayerMask playerMask;
    public string detectTag;

    virtual public bool IsInteractable(){
        return canInteract;
    }

    virtual public void OnInteract(Collider player){ }
    virtual public void OnInteract(Collision player){ }
    public virtual void OnContact(Collider hit) { }


}
