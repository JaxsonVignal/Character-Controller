// Gives access to MonoBehaviour, CharacterController, Vector2, Vector3 and Time
using UnityEngine;
// Gives access to InputSystem and InputAction
using UnityEngine.InputSystem;

// Moves and turns the player using the Character Controller
public class PlayerController : MonoBehaviour
{
    // How fast the player walks, in units per second
    [SerializeField] private float moveSpeed = 5f;
    // How much faster sprinting is than walking
    [SerializeField] private float sprintMultiplier = 1.8f;
    // How much the mouse turns the player
    [SerializeField] private float lookSensitivity = 0.1f;
    // The camera inside the player
    [SerializeField] private Transform cameraTransform;
    // Tick to flip the mouse's up/down direction
    [SerializeField] private bool invertLook = false;
    // Gravity's pull, in units per second, per second
    [SerializeField] private float gravity = -9.81f;
    // Empty object at the player's feet
    [SerializeField] private Transform groundCheck;
    // Size of the sphere we check with
    [SerializeField] private float groundCheckRadius = 0.3f;
    // Which layers count as ground
    [SerializeField] private LayerMask groundMask;
    // Upward speed the moment the player jumps
    [SerializeField] private float jumpSpeed = 5f;
    // How far away the player can reach things, in units
    [SerializeField] private float interactDistance = 3f;
    // Which layers can be selected by looking at them
    [SerializeField] private LayerMask selectableMask;
    // Which layers can be picked up
    [SerializeField] private LayerMask pickableMask;
    // Empty object in front of the camera where held objects go
    [SerializeField] private Transform holdPoint;

    // The Character Controller on this object
    private CharacterController controller;
    // The Move and Look actions from InputSystem_Actions
    private InputAction moveAction;
    private InputAction lookAction;
    // The Jump action from InputSystem_Actions
    private InputAction jumpAction;
    // The Sprint action from InputSystem_Actions
    private InputAction sprintAction;
    // The Interact action from InputSystem_Actions (E)
    private InputAction interactAction;
    // Move input this frame: x is left/right, y is forward/back
    private Vector2 moveInput;
    // How far the mouse moved this frame
    private Vector2 lookInput;
    // The speed to move at this frame
    private float currentSpeed;
    // How far the camera is tilted up or down, in degrees
    private float cameraPitch;
    // Up/down speed; gravity changes it every frame
    private Vector3 velocity;
    // True when the player is standing on something
    private bool isGrounded;
    // The Camera component, used to make rays from the screen
    private Camera playerCamera;
    // The selectable thing we're looking at right now, or null
    private ISelectable currentHover;
    // The thing we're holding right now, or null
    private IPickable heldObject;

    // Runs once when the game starts
    private void Start()
    {
        // Find the Character Controller on this object
        controller = GetComponent<CharacterController>();
        // Find the actions by their names in InputSystem_Actions
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
        jumpAction = InputSystem.actions.FindAction("Jump");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        interactAction = InputSystem.actions.FindAction("Interact");
        // Hide the mouse and keep it in the middle of the screen
        Cursor.lockState = CursorLockMode.Locked;
        // Find the Camera component on the camera object
        playerCamera = cameraTransform.GetComponent<Camera>();
    }

    // Runs every frame
    private void Update()
    {
        // Read the input, then use it
        GetInput();
        MovePlayer();
        TurnPlayer();
        Jump();
        ApplyGravity();
        Interact();
        PickAndDrop();
    }

    // Reads the keyboard and mouse through the actions
    private void GetInput()
    {
        // WASD or arrows, as a Vector2
        moveInput = moveAction.ReadValue<Vector2>();
        // Mouse movement, scaled down so it isn't too fast
        lookInput = lookAction.ReadValue<Vector2>() * lookSensitivity;
        // Start at normal walking speed
        currentSpeed = moveSpeed;
        // Holding Sprint: go faster
        if (sprintAction.IsPressed())
        {
            currentSpeed = moveSpeed * sprintMultiplier;
        }
    }

    // Moves the player in the direction they're facing
    private void MovePlayer()
    {
        // Forward/back along where the player faces, plus left/right
        Vector3 move = transform.forward * moveInput.y + transform.right * moveInput.x;
        // Move with the Character Controller, so walls stop us
        controller.Move(move * currentSpeed * Time.deltaTime);
    }

    // Turns the player left and right with the mouse
    private void TurnPlayer()
    {
        // Spin around the up axis by how far the mouse moved sideways
        transform.Rotate(Vector3.up * lookInput.x);

        // Mouse up should look up, which is a negative x rotation
        if (invertLook)
        {
            cameraPitch += lookInput.y;
        }
        else
        {
            cameraPitch -= lookInput.y;
        }
        // Stop the camera just before straight up and straight down
        cameraPitch = Mathf.Clamp(cameraPitch, -85f, 85f);
        // Tilt only the camera, not the whole player
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    // Launches the player up if they're on the ground
    private void Jump()
    {
        // Jump was pressed this frame, and we're standing on something
        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            // Set the up speed; gravity slows it down from here
            velocity.y = jumpSpeed;
        }
    }

    // Speeds up the fall every frame, then moves the player by it
    private void ApplyGravity()
    {
        // Is anything on the Ground layer touching the sphere at our feet?
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);
        // On the ground and still falling: reset the fall speed
        if (isGrounded && velocity.y < 0f)
        {
            // A small push down keeps us stuck to slopes and steps
            velocity.y = -2f;
        }

        // v = u + at: new speed = old speed + gravity x time
        velocity.y += gravity * Time.deltaTime;
        // Move by that speed
        controller.Move(velocity * Time.deltaTime);
    }

    // Hovers and selects whatever selectable thing is in the middle of the screen
    private void Interact()
    {
        // A ray from the camera through the middle of the screen
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));

        // Did it hit something on the Selectable layer, within reach?
        if (Physics.Raycast(ray, out RaycastHit raycastHit, interactDistance, selectableMask))
        {
            // Is the thing we hit ISelectable?
            ISelectable selectable = raycastHit.collider.GetComponent<ISelectable>();

            // Looking at something different from last frame
            if (selectable != currentHover)
            {
                // Un-hover the old one, if there was one
                if (currentHover != null)
                {
                    currentHover.OnHoverExit();
                }
                // Hover the new one, if there is one
                currentHover = selectable;
                if (currentHover != null)
                {
                    currentHover.OnHoverEnter();
                }
            }

            // Pressed E while hovering something: select it
            if (currentHover != null && interactAction.WasPressedThisFrame())
            {
                currentHover.OnSelect();
            }
        }
        // Hit nothing, but we were hovering something last frame
        else if (currentHover != null)
        {
            // Un-hover it and forget it
            currentHover.OnHoverExit();
            currentHover = null;
        }
    }

    // Picks up what we're looking at, or drops what we're holding, when E is pressed
    private void PickAndDrop()
    {
        // Only on the frame E is pressed, and not while looking at a button (E presses the button instead)
        if (interactAction.WasPressedThisFrame() && currentHover == null)
        {
            // Holding something: drop it
            if (heldObject != null)
            {
                heldObject.OnDropped();
                heldObject = null;
            }
            else
            {
                // A ray from the camera through the middle of the screen
                Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));

                // Did it hit something on the Pickable layer, within reach?
                if (Physics.Raycast(ray, out RaycastHit raycastHit, interactDistance, pickableMask))
                {
                    // Is the thing we hit IPickable?
                    IPickable pickable = raycastHit.collider.GetComponent<IPickable>();
                    if (pickable != null)
                    {
                        // Pick it up at the hold point, and remember it
                        pickable.OnPicked(holdPoint);
                        heldObject = pickable;
                    }
                }
            }
        }
    }
}