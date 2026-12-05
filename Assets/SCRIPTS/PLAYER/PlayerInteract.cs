using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    InputSystem_Actions _input;

    PlayerCharacter player;
    public PlayerShootController playerShoot;

    [Header("RAY FOR INTERACT")]
    public Transform _camera;
    public float interactDistanceMax;
    public LayerMask interactLayer;

    private void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();

        player = gameObject.GetComponent<PlayerCharacter>();
    }

    public void InteractRay(Collider hitCollider)
    {
        Debug.Log(hitCollider);
        // IF HAS INTERACT CLASS
        if (hitCollider.GetComponent<InteractClass>())
        {
            // CALL INTERAC
            hitCollider.GetComponent<InteractClass>().OnInteract(player.collider);
        }

    }

    public void Interact()
    {
        if(_input.Player.Interact.WasPressedThisFrame() && !playerShoot.isReloading)
        {
            Debug.DrawRay(_camera.position, _camera.forward * interactDistanceMax, Color.red);

            RaycastHit hit;
            if (Physics.Raycast(_camera.transform.position, _camera.forward, out hit, interactDistanceMax, interactLayer))
            {
                // DETECTS HIT
                if (hit.collider != null)
                {
                    Debug.DrawRay(_camera.position, _camera.forward * interactDistanceMax, Color.green);

                    InteractRay(hit.collider);
                }
            }
        }
        

        
    }

    private void Update()
    {
        Interact();
    }
}
