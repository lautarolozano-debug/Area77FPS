using UnityEngine;

public class EmblemaPickup : MonoBehaviour
{
    public int cantidad = 1;

    private void OnTriggerEnter(Collider other)
    {
        PlayerManager player = other.GetComponentInParent<PlayerManager>();
        if (player == null) player = FindFirstObjectByType<PlayerManager>();

        if (player != null)
        {
            player.AddEmblema(cantidad);
            Destroy(gameObject);
        }
    }
}