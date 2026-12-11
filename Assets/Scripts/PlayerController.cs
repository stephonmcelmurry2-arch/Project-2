using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputActionMap playerActionMap;
    private InputAction moveAction;
    private Animator animator;
    [Range(0, .3f)] [SerializeField] private float mMovementSmoothing = .05f;
    [SerializeField] private float movementSpeed; 

    private Rigidbody2D rigidBody;
    private Vector2 movement;
    private Vector3 currVelocity = Vector3.zero;
    
    void Awake()
    {
        playerActionMap = InputSystem.actions.FindActionMap("Player");
        moveAction = InputSystem.actions.FindAction("Move");
        
        playerActionMap.actionTriggered += ExecutePlayerControl;
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    
    void FixedUpdate()
    {
        // Apply movement using physics
        rigidBody.MovePosition(rigidBody.position + movement * (movementSpeed * Time.fixedDeltaTime));
    }

    void ExecutePlayerControl(InputAction.CallbackContext ctx)
    {
        animator.SetBool("isWalking", true);
        if (ctx.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", movement.x);
            animator.SetFloat("LastInputY", movement.y);
        }
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        animator.SetFloat("InputX", moveValue.x);
        animator.SetFloat("InputY", moveValue.y);
        movement = moveValue.normalized;
        // Vector2 newPosition = rigidBody.position + moveValue;
        // this.transform.position = Vector2.MoveTowards(this.transform.position, newPosition, 10f * Time.deltaTime);
    }

    void Move(Vector2 move)
    {
            // Move the character by finding the target velocity
            // Vector3 targetVelocity = new Vector2(move * 1f, rigidBody.linearVelocity.y);
            // And then smoothing it out and applying it to the character
            Vector2 newPosition = rigidBody.position + move;
            rigidBody.MovePosition(newPosition);
            // rigidBody.linearVelocity = Vector3.SmoothDamp(rigidBody.linearVelocity, targetVelocity, ref currVelocity, mMovementSmoothing);

            // // If the input is moving the player right and the player is facing left...
            // if (move > 0 && !m_FacingRight)
            // {
            //     // ... flip the player.
            //     Flip();
            // }
            // // Otherwise if the input is moving the player left and the player is facing right...
            // else if (move < 0 && m_FacingRight)
            // {
            //     // ... flip the player.
            //     Flip();
            // }
    }
}
