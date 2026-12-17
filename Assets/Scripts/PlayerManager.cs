//using UnityEngine;

//public class PlayerManager : MonoBehaviour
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
//}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    private const string CLAVE_COINS = "Partida_Coins";
    private const string CLAVE_KILLS = "Partida_Kills";
    private const string CLAVE_LVL = "Partida_LVL";

    [Header("Vida")]
    public int maxHealth = 100;
    public int currentHealth;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    [Header("Monedas / Puntuación (Victoria)")]
    public int coins = 0;
    public int monedasParaGanar = 5;
    public TextMeshProUGUI coinsText;
    public bool usarVictoriaPorMonedas = true;

    [Header("Barra y Niveles (LVL)")]
    public Image xpBar;
    public TextMeshProUGUI xpText;
    public int nivelActual = 1;
    public bool contarEnemigosAutomatico = true;
    public int xpNecesariaManual = 5;
    public int incrementoXpPorNivel = 0;

    [Header("Textos de Guardado (Main Menu, Victory, Defeat, Pause)")]
    public TextMeshProUGUI[] textosGuardado;

    private int xpActual = 0;
    private int xpTotalNivel = 0;
    private int killsPartida = 0;
    private bool partidaTerminada = false;

    [Header("Sonido en cada golpe de enemigos")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    void Start()
    {
        currentHealth = maxHealth;
        partidaTerminada = false;

        if (contarEnemigosAutomatico)
        {
            receiveDamage[] enemigosEnEscena = FindObjectsByType<receiveDamage>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            xpTotalNivel = Mathf.Max(1, enemigosEnEscena.Length);
        }
        else
        {
            xpTotalNivel = Mathf.Max(1, xpNecesariaManual);
        }

        CargarDatosPartida();
        UpdateUI();
    }

    private void CargarDatosPartida()
    {
        coins = PlayerPrefs.GetInt(CLAVE_COINS, 0);
        killsPartida = PlayerPrefs.GetInt(CLAVE_KILLS, 0);
        nivelActual = PlayerPrefs.GetInt(CLAVE_LVL, 1);

        ActualizarTextosGuardado();
    }

    public void GuardarDatosPartida()
    {
        PlayerPrefs.SetInt(CLAVE_COINS, coins);
        PlayerPrefs.SetInt(CLAVE_KILLS, killsPartida);
        PlayerPrefs.SetInt(CLAVE_LVL, nivelActual);
        PlayerPrefs.Save();

        ActualizarTextosGuardado();
    }

    // Se ejecuta únicamente al pulsar los botones de Reiniciar o Menú Inicial
    public void ReiniciarEstadisticasGuardadas()
    {
        partidaTerminada = false;
        coins = 0;
        killsPartida = 0;
        xpActual = 0;
        nivelActual = 1;

        PlayerPrefs.SetInt(CLAVE_COINS, 0);
        PlayerPrefs.SetInt(CLAVE_KILLS, 0);
        PlayerPrefs.SetInt(CLAVE_LVL, 1);
        PlayerPrefs.DeleteKey(CLAVE_COINS);
        PlayerPrefs.DeleteKey(CLAVE_KILLS);
        PlayerPrefs.DeleteKey(CLAVE_LVL);
        PlayerPrefs.Save();

        ActualizarTextosGuardado();
        UpdateUI();
    }

    public void ActualizarTextosGuardado()
    {
        if (textosGuardado == null) return;

        string mensaje = $"LVL: {nivelActual}  |  Kills: {killsPartida}  |  Monedas: {coins}";

        foreach (TextMeshProUGUI txt in textosGuardado)
        {
            if (txt != null)
            {
                txt.text = mensaje;
            }
        }
    }

    private void FinalizarConEstado(bool victoria)
    {
        if (partidaTerminada) return;

        GuardarDatosPartida();
        ActualizarTextosGuardado();
        partidaTerminada = true;

        if (GameManager.Instance != null)
        {
            if (victoria) GameManager.Instance.TriggerVictory();
            else GameManager.Instance.TriggerDefeat();
        }
    }

    public void RegistrarNuevoEnemigo()
    {
        if (contarEnemigosAutomatico && nivelActual == 1)
        {
            xpTotalNivel++;
            UpdateUI();
        }
    }

    public void TakeDamage(int damage)
    {
        if (partidaTerminada) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        PlayEnemyCollisionSound();
        UpdateUI();

        if (currentHealth <= 0)
        {
            FinalizarConEstado(false);
        }
    }

    public void AddCoins(int amount)
    {
        if (partidaTerminada) return;

        coins += amount;
        GuardarDatosPartida();
        UpdateUI();

        if (usarVictoriaPorMonedas && coins >= monedasParaGanar)
        {
            FinalizarConEstado(true);
        }
    }

    public void AddExperience(int amount)
    {
        if (partidaTerminada) return;

        int puntos = contarEnemigosAutomatico ? 1 : amount;
        xpActual += puntos;
        killsPartida += 1;

        while (xpActual >= xpTotalNivel)
        {
            xpActual -= xpTotalNivel;
            nivelActual++;
            xpTotalNivel = Mathf.Max(1, xpTotalNivel + incrementoXpPorNivel);
        }

        GuardarDatosPartida();
        UpdateUI();
    }

    void UpdateUI()
    {
        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;
        if (healthText != null) healthText.text = currentHealth.ToString();
        if (healthBar != null)
        {
            healthBar.fillAmount = healthRatio;
            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
        }

        if (coinsText != null) coinsText.text = coins.ToString() + " coins";

        float xpRatio = (xpTotalNivel > 0) ? (float)xpActual / xpTotalNivel : 0f;
        if (xpBar != null) xpBar.fillAmount = xpRatio;
        if (xpText != null) xpText.text = $"LVL {nivelActual}  ({xpActual} / {xpTotalNivel})";
    }

    private void PlayEnemyCollisionSound()
    {
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }
}