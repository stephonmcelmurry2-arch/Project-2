using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PickupWeapon : MonoBehaviour
{

    private WeaponItem weaponData;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        weaponData = GetComponent<WeaponItem>();
        Debug.Log("Loaded Pickup Weapon Script");
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // TODO require the player to actually press E to interact with it
            other.GetComponent<PlayerController>().PutInHand(weaponData);
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
}
