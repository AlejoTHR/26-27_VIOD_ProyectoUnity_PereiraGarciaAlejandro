using UnityEngine;

public class ObjectHoverClass : MonoBehaviour
{
    protected Rigidbody rb;
    protected BoxCollider collider;

    [Header("------HOVER MOVEMENT------")]
    public Transform HoverToA;
    public Transform HoverToB;
    public Transform Target;
    // IS PERCENTILE, WRITE UNDER 0.10f
    public float HoverSpeed;
    // WRITE HOWEVER YOU WANT
    public float HoverRotationSpeed;

    

    virtual public void SetHoverTorque() { }
    virtual public void SetHoverAscend() { }
    virtual public void SetHoverStart() {
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<BoxCollider>();
        // SET IF FORGOT IN EDITOR
        rb.useGravity = false;
        rb.linearDamping = 0;
        rb.angularDamping = 0;

    }

}
