using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class PickupWeapon : MonoBehaviour
{

    private InputAction action;
    private WeaponItem weaponData;
    
    private GameObject activePlayer;

    private void Awake()
    {
        action = InputSystem.actions.FindAction("Interact");
        Debug.Log("Interact key is: " + action);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weaponData = GetComponent<WeaponItem>();
        Debug.Log("Loaded Pickup Weapon Script");
        action.performed += PickupItem;
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            activePlayer = other.gameObject;
            // TODO require the player to actually press E to interact with it
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            activePlayer = null;
        }
    }

    private void PickupItem(InputAction.CallbackContext context)
    {
        if (!context.canceled)
        {
        }
        Debug.Log("Picked up");
        if(activePlayer) activePlayer.GetComponent<PlayerController>().PutInHand(weaponData);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
