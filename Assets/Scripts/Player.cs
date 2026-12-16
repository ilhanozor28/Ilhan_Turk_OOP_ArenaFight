using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float arenaSize = 9f;
    [SerializeField] private Enemy[] enemies;
    [SerializeField] private GameObject attackEffect;

    private int health;
    private Weapon weapon;
    private float effectTimer;

    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > maxHealth)
            {
                health = maxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    public bool IsAlive
    {
        get { return health > 0; }
    }

    void Start()
    {
        Health = maxHealth;
        weapon = new Weapon("Sword", 25);
        effectTimer = 0;
        attackEffect.SetActive(false);
    }

    void Update()
    {
        if (effectTimer > 0)
        {
            effectTimer -= Time.deltaTime;
        }
        else
        {
            attackEffect.SetActive(false);
        }

        if (!IsAlive)
        {
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0, z);
        transform.position += move * speed * Time.deltaTime;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -arenaSize, arenaSize);
        pos.z = Mathf.Clamp(pos.z, -arenaSize, arenaSize);
        transform.position = pos;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    void Attack()
    {
        attackEffect.SetActive(true);
        effectTimer = 0.15f;

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] != null)
            {
                float distance = Vector3.Distance(transform.position, enemies[i].transform.position);

                if (distance <= attackRange)
                {
                    enemies[i].TakeDamage(weapon.Damage);
                }
            }
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 25), "Health: " + Health);
        GUI.Label(new Rect(10, 35, 300, 25), "Weapon: " + weapon.Name + " - Damage: " + weapon.Damage);

        if (!IsAlive)
        {
            GUI.Label(new Rect(10, 60, 300, 25), "GAME OVER");
        }
    }
}
