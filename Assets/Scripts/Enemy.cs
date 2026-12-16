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
    private float timer;

    void Start()
    {
        health = maxHealth;
        timer = 0;
    }

    void Update()
    {
        if (player == null || !player.IsAlive)
        {
            return;
        }

        timer -= Time.deltaTime;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance > attackDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }
        else if (timer <= 0)
        {
            player.Health -= damage;
            timer = attackDelay;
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
