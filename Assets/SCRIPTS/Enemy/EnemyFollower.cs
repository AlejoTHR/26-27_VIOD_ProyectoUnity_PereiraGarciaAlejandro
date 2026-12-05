using Unity.VisualScripting;
using UnityEngine;

public class EnemyFollower : CharacterClass
{

    [Header("------PLAYER DETETCTION-------")]
    public float DetectRadius;
    public LayerMask detectMask;

    [Header("Return to origin")]
    Vector3 originPos;
    Quaternion originRot;


    private void Start()
    {
        // SET ORIGIN
        originPos = transform.position;
        originRot = transform.rotation;
    }
    
    public void DetectPlayer()
    {



    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(originPos, DetectRadius);
    }


}
