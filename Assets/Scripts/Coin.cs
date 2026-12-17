//using UnityEngine;

//public class Coin : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }
//}
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 1; // Cuántas monedas vale esta moneda

    [Header("Sonido al recoger")]
    public AudioClip coinClip;
    [Range(0f, 1f)] public float coinVolume = 1f;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        // Detecta si el objeto que toca la moneda es el Jugador
        if (other.CompareTag("Player"))
        {
            PlayerManager player = other.GetComponent<PlayerManager>();

            if (player != null)
            {
                collected = true;

                if (coinClip != null)
                {
                    AudioSource.PlayClipAtPoint(coinClip, transform.position, coinVolume);
                }

                player.AddCoins(coinValue); // Le suma la moneda al jugador
                Destroy(gameObject);        // Destruye la moneda de la escena
            }
        }
    }
}