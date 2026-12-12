using UnityEngine;

public class GameManager : MonoBehaviour
{
    private bool isGameOver = false;

    [SerializeField] private GameObject player;
    
    public void TriggerGameOver()
    {
        this.isGameOver = true;
    }


    public PlayerController GetPlayer()
    {
        return player.GetComponent<PlayerController>();
    }
}
