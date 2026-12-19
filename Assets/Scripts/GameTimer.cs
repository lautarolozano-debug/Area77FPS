using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("Texto en pantalla (opcional)")]
    public TextMeshProUGUI timerText; // Si lo dejas vacío, se crea solo en el HUDpanel

    private float elapsedTime = 0f;

    void Start()
    {
        if (timerText == null)
        {
            CrearTextoTimerAutomatico();
        }
    }

    void Update()
    {
        // Time.deltaTime se detiene automáticamente cuando Time.timeScale = 0 (Menú, Pausa, Victoria/Derrota)
        elapsedTime += Time.deltaTime;
        ActualizarTextoTiempo();
    }

    void ActualizarTextoTiempo()
    {
        if (timerText == null) return;

        int totalSegundos = Mathf.FloorToInt(elapsedTime);

        int dias = totalSegundos / 86400;
        int horas = (totalSegundos % 86400) / 3600;
        int minutos = (totalSegundos % 3600) / 60;
        int segundos = totalSegundos % 60;

        if (dias > 0)
        {
            // Días, horas, minutos y segundos (ej: 1d 02:15:09)
            timerText.text = $"{dias}d {horas:00}:{minutos:00}:{segundos:00}";
        }
        else if (horas > 0)
        {
            // Horas, minutos y segundos (ej: 01:15:09)
            timerText.text = $"{horas:00}:{minutos:00}:{segundos:00}";
        }
        else if (minutos > 0)
        {
            // Minutos y segundos (ej: 04:09)
            timerText.text = $"{minutos:00}:{segundos:00}";
        }
        else
        {
            // Solo segundos (ej: 23s)
            timerText.text = $"{segundos}s";
        }
    }

    private void CrearTextoTimerAutomatico()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Transform padreUI = canvas.transform.Find("HUDpanel");
        if (padreUI == null) padreUI = canvas.transform;

        GameObject textObj = new GameObject("TimerTMP", typeof(RectTransform));
        textObj.transform.SetParent(padreUI, false);

        timerText = textObj.AddComponent<TextMeshProUGUI>();
        timerText.fontSize = 32;
        timerText.color = Color.white;
        timerText.alignment = TextAlignmentOptions.Center;

        // Lo ubica arriba al centro de la pantalla
        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -25f);
        rt.sizeDelta = new Vector2(350f, 50f);
    }

    // Métodos útiles por si quieres reiniciar el tiempo o leerlo al ganar
    public void ResetTimer()
    {
        elapsedTime = 0f;
        ActualizarTextoTiempo();
    }

    public string GetFormattedTime()
    {
        return timerText != null ? timerText.text : "0s";
    }
}