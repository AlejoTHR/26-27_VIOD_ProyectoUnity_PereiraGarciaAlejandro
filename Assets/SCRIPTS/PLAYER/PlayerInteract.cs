using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    InputSystem_Actions _input;

    [Header("RAY FOR INTERACT")]
    public Transform _camera;
    public float interactDistance;
    public float interactDistanceMax;
    public LayerMask PickUpLayer;


    private void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();

    }
    public void Interact()
    {
        RaycastHit hit;
        Physics.Raycast(transform.position, _camera.forward, interactDistance);

        
    }


    private void Update()
    {
        Interact();

    }



}
