using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerPerk: ScriptableObject
    {
        [SerializeField] public string perkName;
        [SerializeField] public string perkDescription;
    }
}