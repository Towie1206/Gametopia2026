    using UnityEngine;

public class FPDoorInteractor : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float rayLength = 3f;
    [SerializeField] private LayerMask interactableLayers = -1;

    [Header("Input Settings")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
     
    private void Awake()
    {
        if (playerCamera == null)
        {             
            playerCamera = GetComponent<Camera>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            InteractWithDoor();
        }
    }

    private void InteractWithDoor()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f,Screen.height / 2f,0f));

        if (Physics.Raycast(ray, out RaycastHit hit, rayLength, interactableLayers))
        {
            if (hit.collider.CompareTag("Door"))
            {
                DoorControler door = hit.collider.GetComponent<DoorControler>();
                if (door != null)
                {
                    door.ToggleDoor();
                }
            }
        }

    }

}
