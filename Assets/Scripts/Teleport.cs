using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class Teleport : MonoBehaviour
{
    [SerializeField] private Vector3 teleportTarget;
    [SerializeField] private bool fadeScreen = false;
    public float speedScale = 1f;
    private float fadeSpeed = 0.01f;
    
    private GameObject player;
    private Color blackOutColor = Color.black;

    private bool fade, fadeComplete;

    public AnimationCurve Curve = new AnimationCurve(new Keyframe(0, 1),
        new Keyframe(0.5f, 0.5f, -1.5f, -1.5f), new Keyframe(1, 0));
    
    private float alpha = 0f; 
    private Texture2D texture;
    private int direction = 0;
    private float time = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, new Color(blackOutColor.r, blackOutColor.g, blackOutColor.b, alpha));
        player = GameObject.Find("Player");
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Triggered Teleport");
        fade = true;
    }

    private void Update()
    {
        if (direction == 0 && fade)
        {
            if (alpha >= 1f) // Fully faded out
            {
                alpha = 1f;
                time = 0f;
                direction = 1;
                fade = false;
                player.transform.position = teleportTarget;
            }
            else // Fully faded in
            {
                alpha = 0f;
                time = 1f;
                direction = -1;
            }
                 
        }
    }
    
    private void OnGUI()
    {
        if (alpha > 0f) GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), texture);
        if (direction != 0)
        {
            time += direction * Time.deltaTime * speedScale;
            alpha = Curve.Evaluate(time);
            texture.SetPixel(0, 0, new Color(blackOutColor.r, blackOutColor.g, blackOutColor.b, alpha));
            texture.Apply();
            if (alpha <= 0f || alpha >= 1f) direction = 0;
        }
    }
}
