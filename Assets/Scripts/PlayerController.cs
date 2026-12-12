using System.Collections.Generic;
using DefaultNamespace;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField, UxmlAttribute, CreateProperty] private double maxHealth = 100.0;
    [SerializeField, UxmlAttribute, CreateProperty] private double health = 100.0;
    [SerializeField] private Dictionary<DamageType, double> damageModifiers;
    
    [Header("Player Movement")]
    [Range(0, .3f)] [SerializeField] private float mMovementSmoothing = .05f;
    [SerializeField] private float movementSpeed;
    [Header("Player Weapons")]
    [SerializeField] private GameObject mainHand; 
    [SerializeField] private WeaponItem primaryWeapon;
    [SerializeField] private WeaponItem secondaryWeapon;
    // Input System
    private InputActionMap playerActionMap;
    private InputAction moveAction;
    private InputAction interactAction;
    private InputAction attackAction;
    
    private GameObject selectedItem;
    private GameObject equippedWeaponObject;
    private ActiveWeapon activeWeapon;
    
    private GameManager gameManager;
    private Animator animator;
    private Rigidbody2D rigidBody;
    
    private Vector2 movement;
    private Vector3 currVelocity = Vector3.zero;
    
    private enum ActiveWeapon
    {
        PRIMARY, SECONDARY
    } 
    
    public List<PlayerPerk> primaryPerks;
    
    void Awake()
    {
        playerActionMap = InputSystem.actions.FindActionMap("Player");
        moveAction = InputSystem.actions.FindAction("Move");
        interactAction = InputSystem.actions.FindAction("Interact", true);
        attackAction = InputSystem.actions.FindAction("Attack", true);
        
        
        playerActionMap.actionTriggered += ExecutePlayerControl;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
    }
    
    void FixedUpdate()
    {
        rigidBody.MovePosition(rigidBody.position + movement * (movementSpeed * Time.fixedDeltaTime));
    }

    void ExecutePlayerControl(InputAction.CallbackContext ctx)
    {
        if (ctx.action == moveAction)
        {
            animator.SetBool("isWalking", true);
            if (ctx.canceled)
            {
                animator.SetBool("isWalking", false);
                animator.SetFloat("LastInputX", movement.x);
                animator.SetFloat("LastInputY", movement.y);
            }

            movement = moveAction.ReadValue<Vector2>();
            animator.SetFloat("InputX", movement.x);
            animator.SetFloat("InputY", movement.y);
        } 
        else if (ctx.action == interactAction)
        {
            AttemptPickup(ctx);
        } else if (ctx.action == attackAction)
        {
            if(ctx.performed) Attack();
        }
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
        equippedWeaponObject.transform.localRotation = Quaternion.Euler(0, 0, 65);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            selectedItem = other.gameObject;
        }
    }

    private void Attack()
    {
        animator.SetTrigger("Attack");
        var attackingWeapon = GetActiveWeapon();
        // TODO animate Attack
        List<Collider2D> nearbyEnemies = new();
        Physics2D.OverlapCircle(transform.position, 1f, ContactFilter2D.noFilter, nearbyEnemies);
        foreach (Collider2D collider in nearbyEnemies)
        {
            if (!collider) continue;
            if (collider.CompareTag("Enemy"))
            {
                Debug.Log(collider.name);
                collider.GetComponent<Enemy>().ApplyDamage(attackingWeapon.damage, attackingWeapon.damageType);
            }
        }
    }
    
    public void ApplyDamage(double damage, DamageType type = DamageType.SLASHING)
    {
        double value = 1.00;
        if(damageModifiers.ContainsKey(type)) damageModifiers.TryGetValue(type, out value);
        damage = value * damage;
        health -= damage;
        CheckHealth();
        Debug.Log("I've been damaged!!!!" + health + ", damage: " + damage);
    }
    
    private void CheckHealth()
    {
        if (health <= 0)
        {
            TriggerDeath();
        }
    }
    
    private void TriggerDeath()
    {
        Debug.Log("I'm dead");
        gameManager.TriggerGameOver();
    }

    private WeaponItem GetActiveWeapon()
    {
        if (activeWeapon == ActiveWeapon.PRIMARY)
        {
            return primaryWeapon;
        }
        else
        {
            return secondaryWeapon;
        }
    }

    private void AttemptPickup(InputAction.CallbackContext ctx)
    {
        Debug.Log("AttemptPickup Called");
        if (selectedItem && selectedItem.GetComponent<WeaponItem>())
        {
            Debug.Log("Picked up");
            PutInHand(selectedItem.GetComponent<WeaponItem>());
            Destroy(selectedItem);
        }
    }
    
}
