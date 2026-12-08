using UnityEngine;

public class Interact_NextLevel : InteractClass
{

    public override void OnInteract(Collider player)
    {
        Manager_Scene.Instance.NextLevel();
    }


}
