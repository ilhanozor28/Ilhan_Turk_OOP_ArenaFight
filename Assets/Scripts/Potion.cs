using UnityEngine;

public class Potion : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.Health += healAmount;
            Destroy(gameObject);
        }
    }
}
