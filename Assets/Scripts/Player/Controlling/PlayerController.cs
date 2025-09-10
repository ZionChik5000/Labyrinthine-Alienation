using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float playerSpeed = 10f;
    [SerializeField] private float gravityValue = -9.81f;
    private float playerVelocity;

    private CharacterController chCtrl;
    private Vector2 moveInput;

    public InputSystem playerInput;
    private InputAction move;
    private InputAction crouch;
    private InputAction interact;


    void Awake()
    {
        chCtrl = GetComponent<CharacterController>();
        if (chCtrl == null) Debug.LogError("CharacterController component missing from this gameobject");

        playerInput = new InputSystem();
    }

    public void Start()
    {
        move = playerInput.Player.Move;
        crouch = playerInput.Player.Crouch;
        interact = playerInput.Player.Interact;

        interact.performed += Interact;

        move.Enable();
        crouch.Enable();
        interact.Enable();
    }
    public void OnDisable()
    {
        move.Disable();
        crouch.Disable();
        interact.Disable();
    }


    void Update()
    {
        if (chCtrl.isGrounded && playerVelocity < 0)
        {
            playerVelocity = 0f;
        }
        else
        {
            playerVelocity += gravityValue * Time.deltaTime;
        }

        moveInput = move.ReadValue<Vector2>();
        chCtrl.Move(new Vector3(moveInput.x, playerVelocity, moveInput.y) * Time.deltaTime * playerSpeed);
    }

    private void Interact(InputAction.CallbackContext context)
    {
        Debug.Log("INTERACT PRESSED! Context: " + context.phase);
    }
}
