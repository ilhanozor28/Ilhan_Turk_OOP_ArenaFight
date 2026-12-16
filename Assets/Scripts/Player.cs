using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float arenaSize = 9f;
    [SerializeField] private string weaponName = "Sword";
    [SerializeField] private int weaponDamage = 25;

    private int health;
    private Weapon weapon;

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
        weapon = new Weapon(weaponName, weaponDamage);
    }

    void Update()
    {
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
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange);

        foreach (Collider hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(weapon.Damage);
            }
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 300, 25), "Health: " + Health + " / " + maxHealth);
        GUI.Label(new Rect(10, 35, 300, 25), "Weapon: " + weapon.Name + " (" + weapon.Damage + " damage)");
        GUI.Label(new Rect(10, 60, 300, 25), "Move: WASD / Arrows   Attack: Space");

        if (!IsAlive)
        {
            GUI.Label(new Rect(10, 90, 300, 25), "GAME OVER");
        }
    }
}
