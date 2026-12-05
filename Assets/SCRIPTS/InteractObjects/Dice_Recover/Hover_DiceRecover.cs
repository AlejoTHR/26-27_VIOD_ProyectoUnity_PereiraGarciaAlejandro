using UnityEngine;
public class Hover_DiceRecover : ObjectHoverClass
{
    public override void SetHoverTorque()
    {
        // SET RANDOM ROTATION
        Vector3 rotation = new Vector3(
            Random.Range(-HoverRotationSpeed, HoverRotationSpeed), 
            Random.Range(-HoverRotationSpeed, HoverRotationSpeed), 
            Random.Range(-HoverRotationSpeed, HoverRotationSpeed)
            );

        rb.AddTorque(rotation);

    }

    public override void SetHoverAscend()
    {
        if(Vector3.Distance(transform.position, HoverToA.position) <= 0.2f){
            Target = HoverToB;
        }
        else if(Vector3.Distance(transform.position, HoverToB.position) <= 0.2f)
        {
            Target = HoverToA;
        }

        transform.position = Vector3.Lerp(transform.position, Target.position, HoverSpeed);
    }

    private void Start()
    {
        SetHoverStart();
        SetHoverTorque();
    }
    private void FixedUpdate()
    {
        SetHoverAscend();
    }



}
