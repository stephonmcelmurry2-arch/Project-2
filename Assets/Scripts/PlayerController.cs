using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputActionMap playerActionMap;
    private InputAction moveAction;
    private InputAction attackAction;
    private Animator animator;
    [Range(0, .3f)] [SerializeField] private float mMovementSmoothing = .05f;
    [SerializeField] private float movementSpeed; 

    private Rigidbody2D rigidBody;
    private Vector2 movement;
    private Vector3 currVelocity = Vector3.zero;

    private GameObject equippedWeaponObject;
    [SerializeField] private GameObject mainHand; 
    public WeaponItem primaryWeapon;
    public WeaponItem secondaryWeapon;
    
    private ActiveWeapon activeWeapon;
    
    private enum ActiveWeapon
    {
        PRIMARY, SECONDARY
    } 
    
    public List<PlayerPerk> primaryPerks;
    
    void Awake()
    {
        playerActionMap = InputSystem.actions.FindActionMap("Player");
        moveAction = InputSystem.actions.FindAction("Move");
        attackAction = InputSystem.actions.FindAction("Fire");
        
        playerActionMap.actionTriggered += ExecutePlayerControl;
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    
    void FixedUpdate()
    {
        // Apply movement using physics
        // rigidBody.linearVelocity += movement * (movementSpeed * Time.fixedDeltaTime);
        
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
    }
    
    public void PutInHand(WeaponItem weapon)
    {
        if (activeWeapon == ActiveWeapon.PRIMARY)
        {
            if (primaryWeapon == null)
            {
                primaryWeapon = weapon;
                EquipWeaponVisual(weapon);
                return;
            }

            if (secondaryWeapon == null)
            {
                secondaryWeapon = primaryWeapon;
            }
            else
            {
                DropWeapon(primaryWeapon);
            }

            primaryWeapon = weapon;
            EquipWeaponVisual(weapon);
        }
        else
        {
            if (secondaryWeapon == null)
            {
                secondaryWeapon = weapon;
                EquipWeaponVisual(weapon);
                return;
            }

            if (primaryWeapon == null)
            {
                primaryWeapon = secondaryWeapon;
            }
            else
            {
                DropWeapon(secondaryWeapon);
            }

            secondaryWeapon = weapon;
            EquipWeaponVisual(weapon);
        }
    }
    
    private void DropWeapon(WeaponItem weapon)
    {
        if (weapon == null) return;

        // Instantiate pickup prefab at player position
        Instantiate(
            weapon.weaponPrefab,
            transform.position,
            Quaternion.identity
        );
    }
    
    
    private void EquipWeaponVisual(WeaponItem weapon)
    {
        if (weapon == null) return;

        // Remove currently equipped visual
        if (equippedWeaponObject != null)
        {
            Destroy(equippedWeaponObject);
        }

        equippedWeaponObject = Instantiate(
            weapon.weaponPrefab,
            mainHand.transform
        );

        equippedWeaponObject.transform.localPosition = Vector3.zero;
        equippedWeaponObject.transform.localRotation = Quaternion.identity;
    }
    
}
