//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;

//public class PlayerManager : MonoBehaviour
//{
//    private const string CLAVE_COINS = "Partida_Coins";
//    private const string CLAVE_KILLS = "Partida_Kills";
//    private const string CLAVE_LVL = "Partida_LVL";

//    [Header("Vida")]
//    public int maxHealth = 100;
//    public int currentHealth;
//    public TextMeshProUGUI healthText;
//    public Image healthBar;

//    [Header("Monedas / Puntuación (Victoria)")]
//    public int coins = 0;
//    public int monedasParaGanar = 5;
//    public TextMeshProUGUI coinsText;
//    public bool usarVictoriaPorMonedas = true;

//    [Header("Barra y Niveles (LVL)")]
//    public Image xpBar;
//    public TextMeshProUGUI xpText;
//    public int nivelActual = 1;
//    public bool contarEnemigosAutomatico = true;
//    public int xpNecesariaManual = 5;
//    public int incrementoXpPorNivel = 0;

//    [Header("Textos de Guardado (Main Menu, Victory, Defeat, Pause)")]
//    public TextMeshProUGUI[] textosGuardado;

//    private int xpActual = 0;
//    private int xpTotalNivel = 0;
//    private int killsPartida = 0;
//    private bool partidaTerminada = false;

//    [Header("Sonido en cada golpe de enemigos")]
//    public AudioSource deathAudioSource;
//    public AudioClip deathClip;

//    void Start()
//    {
//        currentHealth = maxHealth;
//        partidaTerminada = false;

//        if (contarEnemigosAutomatico)
//        {
//            receiveDamage[] enemigosEnEscena = FindObjectsByType<receiveDamage>(FindObjectsInactive.Include, FindObjectsSortMode.None);
//            xpTotalNivel = Mathf.Max(1, enemigosEnEscena.Length);
//        }
//        else
//        {
//            xpTotalNivel = Mathf.Max(1, xpNecesariaManual);
//        }

//        CargarDatosPartida();
//        UpdateUI();
//    }

//    private void CargarDatosPartida()
//    {
//        coins = PlayerPrefs.GetInt(CLAVE_COINS, 0);
//        killsPartida = PlayerPrefs.GetInt(CLAVE_KILLS, 0);
//        nivelActual = PlayerPrefs.GetInt(CLAVE_LVL, 1);

//        ActualizarTextosGuardado();
//    }

//    public void GuardarDatosPartida()
//    {
//        PlayerPrefs.SetInt(CLAVE_COINS, coins);
//        PlayerPrefs.SetInt(CLAVE_KILLS, killsPartida);
//        PlayerPrefs.SetInt(CLAVE_LVL, nivelActual);
//        PlayerPrefs.Save();

//        ActualizarTextosGuardado();
//    }

//    // Se ejecuta únicamente al pulsar los botones de Reiniciar o Menú Inicial
//    public void ReiniciarEstadisticasGuardadas()
//    {
//        partidaTerminada = false;
//        coins = 0;
//        killsPartida = 0;
//        xpActual = 0;
//        nivelActual = 1;

//        PlayerPrefs.SetInt(CLAVE_COINS, 0);
//        PlayerPrefs.SetInt(CLAVE_KILLS, 0);
//        PlayerPrefs.SetInt(CLAVE_LVL, 1);
//        PlayerPrefs.DeleteKey(CLAVE_COINS);
//        PlayerPrefs.DeleteKey(CLAVE_KILLS);
//        PlayerPrefs.DeleteKey(CLAVE_LVL);
//        PlayerPrefs.Save();

//        ActualizarTextosGuardado();
//        UpdateUI();
//    }

//    public void ActualizarTextosGuardado()
//    {
//        if (textosGuardado == null) return;

//        string mensaje = $"LVL: {nivelActual}  |  Kills: {killsPartida}  |  Monedas: {coins}";

//        foreach (TextMeshProUGUI txt in textosGuardado)
//        {
//            if (txt != null)
//            {
//                txt.text = mensaje;
//            }
//        }
//    }

//    private void FinalizarConEstado(bool victoria)
//    {
//        if (partidaTerminada) return;

//        GuardarDatosPartida();
//        ActualizarTextosGuardado();
//        partidaTerminada = true;

//        if (GameManager.Instance != null)
//        {
//            if (victoria) GameManager.Instance.TriggerVictory();
//            else GameManager.Instance.TriggerDefeat();
//        }
//    }

//    public void RegistrarNuevoEnemigo()
//    {
//        if (contarEnemigosAutomatico && nivelActual == 1)
//        {
//            xpTotalNivel++;
//            UpdateUI();
//        }
//    }

//    public void TakeDamage(int damage)
//    {
//        if (partidaTerminada) return;

//        currentHealth -= damage;
//        if (currentHealth < 0) currentHealth = 0;

//        PlayEnemyCollisionSound();
//        UpdateUI();

//        if (currentHealth <= 0)
//        {
//            FinalizarConEstado(false);
//        }
//    }

//    public void AddCoins(int amount)
//    {
//        if (partidaTerminada) return;

//        coins += amount;
//        GuardarDatosPartida();
//        UpdateUI();

//        if (usarVictoriaPorMonedas && coins >= monedasParaGanar)
//        {
//            FinalizarConEstado(true);
//        }
//    }

//    public void AddExperience(int amount)
//    {
//        if (partidaTerminada) return;

//        int puntos = contarEnemigosAutomatico ? 1 : amount;
//        xpActual += puntos;
//        killsPartida += 1;

//        while (xpActual >= xpTotalNivel)
//        {
//            xpActual -= xpTotalNivel;
//            nivelActual++;
//            xpTotalNivel = Mathf.Max(1, xpTotalNivel + incrementoXpPorNivel);
//        }

//        GuardarDatosPartida();
//        UpdateUI();
//    }

//    void UpdateUI()
//    {
//        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;
//        if (healthText != null) healthText.text = currentHealth.ToString();
//        if (healthBar != null)
//        {
//            healthBar.fillAmount = healthRatio;
//            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
//        }

//        if (coinsText != null) coinsText.text = coins.ToString() + " coins";

//        float xpRatio = (xpTotalNivel > 0) ? (float)xpActual / xpTotalNivel : 0f;
//        if (xpBar != null) xpBar.fillAmount = xpRatio;
//        if (xpText != null) xpText.text = $"LVL {nivelActual}  ({xpActual} / {xpTotalNivel})";
//    }

//    private void PlayEnemyCollisionSound()
//    {
//        if (deathAudioSource != null && deathClip != null)
//        {
//            deathAudioSource.PlayOneShot(deathClip);
//        }
//    }
//}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    private const string CLAVE_COINS = "Partida_Emblemas";
    private const string CLAVE_KILLS = "Partida_Kills";
    private const string CLAVE_EMBLEMAS = "Partida_Emblemas";
    private const string CLAVE_TIEMPO = "Partida_Tiempo";

    [Header("Vida")]
    public int maxHealth = 100;
    public int currentHealth;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    [Header("Emblemas (se mantiene contador, NO gana por emblemas)")]
    public int emblemas = 0;
    public TextMeshProUGUI emblemasText;
    public float puntosPorEmblema = 1.5f;

    [Header("Kills (Condición de Victoria)")]
    public int kills = 0;
    public int killsParaGanar = 10;
    public bool usarVictoriaPorKills = true;
    public TextMeshProUGUI killsText;
    public int puntosPorKill = 100;

    [Header("Emblemas (Drop 25% desde enemigos)")]
    public int Emblemas = 0;
    public GameObject emblemaPrefab;
    [Range(0f, 1f)] public float probabilidadDropEmblema = 0.25f;
    public Vector3 offsetDropEmblema = new Vector3(0f, 0.8f, 0f);

    [Header("Tiempo y Multiplicador (3.0x -> 1.25x en 30 min)")]
    public float tiempoTranscurrido = 0f;
    public float maxSegundosMultiplicador = 1800f; // 30 minutos
    public float multiplicadorInicial = 3.0f;
    public float multiplicadorMinimo = 1.25f;
    public TextMeshProUGUI tiempoText;

    [Header("UI de Score y Resumen Final")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI[] resumenFinalTexts; // Solo Kills, Emblemas y Tiempo
    public TextMeshProUGUI[] textosGuardado;     // Main Menu, Victory, Defeat, Pause

    [Header("Sonido en cada golpe de enemigos")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    private bool partidaTerminada = false;

    void Start()
    {
        currentHealth = maxHealth;
        partidaTerminada = false;
        CargarDatosPartida();
        UpdateUI();
    }

    void Update()
    {
        if (partidaTerminada) return;
        if (Time.timeScale <= 0f) return;

        tiempoTranscurrido += Time.deltaTime;
        ActualizarTextosTiempoYScore();
    }

    public float ObtenerMultiplicadorTiempo()
    {
        if (maxSegundosMultiplicador <= 0f) return multiplicadorMinimo;
        float t = Mathf.Clamp01(tiempoTranscurrido / maxSegundosMultiplicador);
        return Mathf.Lerp(multiplicadorInicial, multiplicadorMinimo, t);
    }

    public float CalcularScoreTotal()
    {
        float baseScore = (kills * puntosPorKill) + (emblemas * puntosPorEmblema);
        return baseScore * ObtenerMultiplicadorTiempo();
    }

    private void CargarDatosPartida()
    {
        Emblemas = PlayerPrefs.GetInt(CLAVE_COINS, 0);
        kills = PlayerPrefs.GetInt(CLAVE_KILLS, 0);
        emblemas = PlayerPrefs.GetInt(CLAVE_EMBLEMAS, 0);
        tiempoTranscurrido = PlayerPrefs.GetFloat(CLAVE_TIEMPO, 0f);

        ActualizarTextosGuardado();
        ActualizarResumenFinal();
    }

    public void GuardarDatosPartida()
    {
        PlayerPrefs.SetInt(CLAVE_COINS, Emblemas);
        PlayerPrefs.SetInt(CLAVE_KILLS, kills);
        PlayerPrefs.SetInt(CLAVE_EMBLEMAS, emblemas);
        PlayerPrefs.SetFloat(CLAVE_TIEMPO, tiempoTranscurrido);
        PlayerPrefs.Save();

        ActualizarTextosGuardado();
        ActualizarResumenFinal();
    }

    // Llamar SOLO desde los botones Reiniciar o Menú Inicial
    public void ReiniciarEstadisticasGuardadas()
    {
        partidaTerminada = false;
        Emblemas = 0;
        kills = 0;
        emblemas = 0;
        tiempoTranscurrido = 0f;

        PlayerPrefs.DeleteKey(CLAVE_COINS);
        PlayerPrefs.DeleteKey(CLAVE_KILLS);
        PlayerPrefs.DeleteKey(CLAVE_EMBLEMAS);
        PlayerPrefs.DeleteKey(CLAVE_TIEMPO);
        PlayerPrefs.Save();

        ActualizarTextosGuardado();
        ActualizarResumenFinal();
        UpdateUI();
    }

    public void ActualizarTextosGuardado()
    {
        if (textosGuardado == null) return;

        string mensaje = $"Kills: {kills}  |  Emblemas: {Emblemas}  |  Monedas: {Emblemas}  |  Score: {Mathf.RoundToInt(CalcularScoreTotal())}";
        foreach (TextMeshProUGUI txt in textosGuardado)
        {
            if (txt != null) txt.text = mensaje;
        }
    }

    public void ActualizarResumenFinal()
    {
        if (resumenFinalTexts == null) return;

        string tiempoFormateado = FormatearTiempo(tiempoTranscurrido);
        string resumen = $"Kills: {kills}\nEmblemas: {emblemas}\nTiempo: {tiempoFormateado}";

        foreach (TextMeshProUGUI txt in resumenFinalTexts)
        {
            if (txt != null) txt.text = resumen;
        }
    }

    private string FormatearTiempo(float segundos)
    {
        int totalSeg = Mathf.FloorToInt(Mathf.Max(0f, segundos));
        int mins = totalSeg / 60;
        int segs = totalSeg % 60;
        return $"{mins:00}:{segs:00}";
    }

    private void FinalizarConEstado(bool victoria)
    {
        if (partidaTerminada) return;

        GuardarDatosPartida();
        partidaTerminada = true;

        if (GameManager.Instance != null)
        {
            if (victoria) GameManager.Instance.TriggerVictory();
            else GameManager.Instance.TriggerDefeat();
        }
    }

    public void TakeDamage(int damage)
    {
        if (partidaTerminada) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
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

        Emblemas += amount;
        GuardarDatosPartida();
        UpdateUI();
    }

    public void AddEmblema(int amount = 1)
    {
        if (partidaTerminada) return;

        emblemas += amount;
        GuardarDatosPartida();
        UpdateUI();
    }

    // Llamar al morir un enemigo (opcionalmente pasando su posición para dropear el emblema)
    public void RegistrarKill(Vector3 posicionEnemigo, bool intentarDropEmblema = true)
    {
        if (partidaTerminada) return;

        kills += 1;

        if (intentarDropEmblema && emblemaPrefab != null && Random.value <= probabilidadDropEmblema)
        {
            Instantiate(emblemaPrefab, posicionEnemigo + offsetDropEmblema, Quaternion.identity);
        }

        GuardarDatosPartida();
        UpdateUI();

        if (usarVictoriaPorKills && kills >= killsParaGanar)
        {
            FinalizarConEstado(true);
        }
    }

    // Compatibilidad si algún script viejo llama a AddExperience
    public void AddExperience(int amount)
    {
        RegistrarKill(transform.position, false);
    }

    private void ActualizarTextosTiempoYScore()
    {
        float mult = ObtenerMultiplicadorTiempo();
        if (tiempoText != null)
            tiempoText.text = $"{FormatearTiempo(tiempoTranscurrido)}  (x{mult:0.00})";

        if (scoreText != null)
            scoreText.text = $"Score: {Mathf.RoundToInt(CalcularScoreTotal())}";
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

        if (emblemasText != null) emblemasText.text = Emblemas.ToString() + " emblemas";
        if (killsText != null) killsText.text = $"Kills: {kills} / {killsParaGanar}";

        ActualizarTextosTiempoYScore();
        ActualizarResumenFinal();
    }

    private void PlayEnemyCollisionSound()
    {
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }
}