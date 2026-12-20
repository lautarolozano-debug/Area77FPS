using UnityEngine;

public class EmblemaPickup : MonoBehaviour
{
    [Header("Valor")]
    public int cantidad = 1;
    public string playerTag = "Player";

    [Header("Sonido al recoger")]
    public AudioClip pickupClip;
    [Range(0f, 1f)] public float volumen = 1f;

    private bool recogido = false;

    private void OnTriggerEnter(Collider other)
    {
        if (recogido) return;

        Transform root = other.transform.root;
        if (!other.CompareTag(playerTag) && !root.CompareTag(playerTag))
            return;

        PlayerManager pm = other.GetComponentInParent<PlayerManager>();
        if (pm == null)
            pm = FindFirstObjectByType<PlayerManager>();

        if (pm == null) return;

        recogido = true;
        pm.AddEmblema(cantidad);

        if (pickupClip != null)
        {
            AudioSource.PlayClipAtPoint(pickupClip, transform.position, volumen);
        }

        Destroy(gameObject);
    }
}