using System;
using DefaultNamespace;
using UnityEngine;

public class WeaponItem: MonoBehaviour
{
    [SerializeField] public Sprite weaponTexture;
    [SerializeField] public String weaponName;
    [SerializeField] public float damage;
    [SerializeField] public DamageType damageType;
    
    [SerializeField] public GameObject weaponPrefab;
    [SerializeField] public Vector3 playerScale;
    
    [SerializeField] public Vector3 worldScale;
}