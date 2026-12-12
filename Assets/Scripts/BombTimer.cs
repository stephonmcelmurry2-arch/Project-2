using System;
using Unity.Properties;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class BombTimer : MonoBehaviour
{

    [SerializeField] public double startTime;
    [UxmlAttribute, CreateProperty] public double timeLeft;
    [UxmlAttribute, CreateProperty] public double timeElapsed => timeLeft;
    private bool timerStarted;

    public void Start()
    {
        StartEscapeSequence();
    }
    
    private void StartEscapeSequence()
    {
        timeLeft = startTime;
        timerStarted = true;
    }

    private void Explode()
    {
        //TODO detect if player made it out, if they did show new UI
        // You survived
        // Allow them to pick a perk and then move them to the next level
    }


    // Update is called once per frame
    void Update()
    {
        if (timerStarted && timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
        }

        if (timeLeft <= 0)
        {
            Explode();
        }
    }
    
    #if UNITY_EDITOR
        [InitializeOnLoadMethod]
    #else
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    #endif
    public static void RegisterConverters()
    {
        ConverterGroup bombTimer = new ConverterGroup("bomb");
        bombTimer.AddConverter(
            (ref double value) => TimeSpan.FromSeconds(value).ToString(@"mm\:ss\.ffff")    
        );
        ConverterGroups.RegisterConverterGroup(bombTimer);
    }
}
