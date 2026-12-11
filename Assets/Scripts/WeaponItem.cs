using System;
using UnityEngine;

public class WeaponItem: MonoBehaviour
{
    [SerializeField] public Sprite weaponTexture;
    [SerializeField] public String weaponName;
    [SerializeField] public float damage;
    
    [SerializeField] public GameObject weaponPrefab;
}