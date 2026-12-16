using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private float speed = 2f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackDistance = 1.2f;
    [SerializeField] private float attackDelay = 1f;
    [SerializeField] private int maxHealth = 50;

    private int health;
    private float attackTimer;

    void Start()
    {
        health = maxHealth;
        attackTimer = 0;
    }

    void Update()
    {
        if (!player.IsAlive)
        {
            return;
        }

        attackTimer -= Time.deltaTime;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance > attackDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }
        else if (attackTimer <= 0)
        {
            player.Health -= damage;
            attackTimer = attackDelay;
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
