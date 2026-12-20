using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [Header("Daño al jugador")]
    public int damage = 20;
    public float attackCooldown = 1.0f;

    private float nextDamageTime = 0f;
    private EnemyNavigation navigation;

    void Awake()
    {
        navigation = GetComponent<EnemyNavigation>();
    }


    private void OnCollisionStay(Collision collision)
    {
        TryDamage(collision.gameObject);
    }


    private void OnTriggerStay(Collider other)
    {
        TryDamage(other.gameObject);
    }

    private void TryDamage(GameObject hitObject)
    {
        if (Time.time < nextDamageTime) return;
        if (navigation != null && (navigation.isDead || navigation.currentState == EnemyNavigation.EnemyState.Dead)) return;

        Transform root = hitObject.transform.root;
        if (!hitObject.CompareTag("Player") && !root.CompareTag("Player")) return;

        Debug.Log($"[EnemyContactDamage] Tocó a {hitObject.name} (root: {root.name})");

        PlayerManager playerManager = hitObject.GetComponentInParent<PlayerManager>();
        if (playerManager == null)
            playerManager = FindFirstObjectByType<PlayerManager>();

        if (playerManager != null)
        {
            nextDamageTime = Time.time + attackCooldown;
            playerManager.SendMessage("RecibirDanio", damage, SendMessageOptions.DontRequireReceiver);
            playerManager.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            playerManager.SendMessage("AplicarDanio", damage, SendMessageOptions.DontRequireReceiver);
        }
    }
}