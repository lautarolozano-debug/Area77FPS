using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private const string AbrirMenuKey = "GM_AbrirMenuInicial";

    [Header("Paneles de UI")]
    public GameObject mainMenuPanel;
    public GameObject hudPanel;
    public GameObject pauseMenuPanel;
    public GameObject victoryPanel;
    public GameObject defeatPanel;

    [Header("Configuración de Escenas")]
    public string nombreEscenaMenu = "";

    public bool isPaused { get; private set; }
    public bool isGameOver { get; private set; }
    public bool enMenuInicial { get; private set; }
    public bool JuegoBloqueadoParaCamara => enMenuInicial || isPaused || isGameOver;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        isPaused = false;
        isGameOver = false;

        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(false);

        bool forzarMenu = PlayerPrefs.GetInt(AbrirMenuKey, 0) == 1;
        if (forzarMenu)
        {
            PlayerPrefs.SetInt(AbrirMenuKey, 0);
            PlayerPrefs.Save();
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        }

        bool tieneMenuActivo = mainMenuPanel != null && mainMenuPanel.activeSelf;

        if (tieneMenuActivo)
        {
            enMenuInicial = true;
            if (hudPanel) hudPanel.SetActive(false);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            enMenuInicial = false;
            if (hudPanel) hudPanel.SetActive(true);
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null) player.ActualizarTextosGuardado();
    }
    private void AplicarCursorLibre()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    void Update()
    {

        if (enMenuInicial || isPaused || isGameOver)
        {
            AplicarCursorLibre();
            return;
        }

        if (isGameOver || enMenuInicial) return;
        if (GameManager.Instance != null && GameManager.Instance.JuegoBloqueadoParaCamara)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    // Conectar al botón "Jugar / Play" del menú inicial
    public void IniciarJuego()
    {
        enMenuInicial = false;
        isPaused = false;
        isGameOver = false;

        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(false);
        if (hudPanel) hudPanel.SetActive(true);

        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null) player.ActualizarTextosGuardado();

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void PauseGame()
    {
        if (isGameOver || enMenuInicial) return;

        isPaused = true;

        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null)
        {
            player.GuardarDatosPartida();
            player.ActualizarTextosGuardado();
        }

        if (hudPanel) hudPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;

        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(false);
        if (hudPanel) hudPanel.SetActive(true);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TriggerVictory()
    {
        if (isGameOver) return;
        isGameOver = true;
        isPaused = false;
        enMenuInicial = false;

        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null)
        {
            player.GuardarDatosPartida();
            player.ActualizarTextosGuardado();
        }

        if (hudPanel) hudPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(true);

        if (player != null) player.ActualizarTextosGuardado();

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void TriggerDefeat()
    {
        if (isGameOver) return;
        isGameOver = true;
        isPaused = false;
        enMenuInicial = false;

        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null)
        {
            player.GuardarDatosPartida();
            player.ActualizarTextosGuardado();
        }

        if (hudPanel) hudPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(true);

        if (player != null) player.ActualizarTextosGuardado();

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Botón "Reiniciar": borra guardado y recarga la escena
    public void RestartGame()
    {
        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null) player.ReiniciarEstadisticasGuardadas();

        PlayerPrefs.SetInt(AbrirMenuKey, 0);
        PlayerPrefs.Save();

        isPaused = false;
        isGameOver = false;
        enMenuInicial = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Botón "Menú Inicial": borra guardado, recarga la escena y abre el menú limpio
    public void IrAlMenuInicial()
    {
        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null) player.ReiniciarEstadisticasGuardadas();

        isPaused = false;
        isGameOver = false;
        Time.timeScale = 1f;

        if (!string.IsNullOrWhiteSpace(nombreEscenaMenu))
        {
            SceneManager.LoadScene(nombreEscenaMenu);
            return;
        }

        if (mainMenuPanel != null)
        {
            PlayerPrefs.SetInt(AbrirMenuKey, 1);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}