using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class Teleport : MonoBehaviour
{
    [SerializeField] private Vector3 teleportTarget;
    [SerializeField] private bool fadeScreen = false;
    private float fadeSpeed = 0.25f;
    
    private GameObject player;
    private Image blackOutImage;
    private Color blackOutColor = Color.black;

    private bool fade, fadeComplete;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        blackOutImage = GameObject.Find("Black Out").GetComponent<Image>();
        blackOutColor.a = 0;
        blackOutImage.color = blackOutColor;
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Triggered Teleport");
        fade = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (fade)
        {
            blackOutColor.a -= Mathf.MoveTowards(blackOutColor.a, 0, fadeSpeed * Time.deltaTime);
            if (blackOutColor.a > 0)
            {
                blackOutImage.color = blackOutColor;
                fadeComplete = true;
                player.transform.position = teleportTarget;
            }
        } else if (fadeComplete && fade)
        {
            blackOutColor.a -= Mathf.MoveTowards(blackOutColor.a, 1, fadeSpeed * Time.deltaTime);
            if (blackOutColor.a <= 1)
            {
                blackOutImage.color = blackOutColor;
                fadeComplete = false;
                fade = false;
            }
        }
    }
}
