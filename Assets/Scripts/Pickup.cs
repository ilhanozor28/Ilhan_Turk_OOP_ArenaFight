using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] protected int amount = 25;

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            Apply(player);
            Destroy(gameObject);
        }
    }

    protected virtual void Apply(Player player)
    {
        Debug.Log("Player touched " + gameObject.name);
    }
}
