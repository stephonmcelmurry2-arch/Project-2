using System;
using System.Collections.Generic;
using DefaultNamespace;
using Pathfinding;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private double maxHealth;
    [SerializeField] private double health;
    [SerializeField] private int damage;
    [SerializeField] private DamageType damageType;

    [SerializeField] private float attackSpeed = 0.25f;
    private int cooldown = 0;
    private bool isPlayerInRange = false;
    private Animator animator;
    private AIPath aiPath;

    [SerializeField] private Dictionary<DamageType, double> damageModifiers;


    void Start()
    {
        aiPath = GetComponent<AIPath>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Vector2 direction = aiPath.velocity.normalized;
        
        animator.SetFloat("DirX", direction.x);
        animator.SetFloat("DirY", direction.y);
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
        Destroy(gameObject);
    }
    
    public double GetHealth()
    {
        return health;
    }

    private void Attack()
    {
        animator.SetTrigger("Attack");
        List<Collider2D> nearbyEnemies = new();
        Physics2D.OverlapCircle(transform.position, 0.5f, ContactFilter2D.noFilter, nearbyEnemies);
        foreach (Collider2D collider in nearbyEnemies)
        {
            if (collider.CompareTag("Player"))
            {
                collider.GetComponent<PlayerController>().ApplyDamage(damage, damageType);
            }
        }

        cooldown += (int) Math.Floor((1-attackSpeed) * 50f);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }

    void FixedUpdate()
    {
        if(cooldown > 0) cooldown--;
        if (cooldown <= 0 && isPlayerInRange)
        {
            Attack();
        }
    }
    
    
}
