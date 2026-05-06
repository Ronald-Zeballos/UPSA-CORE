using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD")]
    public TMP_Text textoMonedas;
    public TMP_Text textoNivel;

    [Header("Mejoras")]
    public GameObject ventanaMejora;
    public GameObject botonDefaultMejora;
    public Button botonVida;
    public Button botonVelocidad;
    public TMP_Text textoVelocidad;

    [Header("Vida jugador (mapa)")]
    public Slider sliderVida;
    public TMP_Text textoVida;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ReasignarReferenciasSiFaltan();

        if (scene.buildIndex == 1)
        {
            ControladorJugador.instance?.RefrescarHUD();
            MostrarVentanaMejoraSiPendiente();
        }
    }

    private void ReasignarReferenciasSiFaltan()
    {
        if (textoMonedas == null)
            textoMonedas = GameObject.Find("TextoMonedas")?.GetComponent<TMP_Text>();

        if (textoNivel == null)
            textoNivel = GameObject.Find("TextoNivel")?.GetComponent<TMP_Text>();

        if (textoVelocidad == null)
            textoVelocidad = GameObject.Find("TextoVelocidad")?.GetComponent<TMP_Text>();

        if (sliderVida == null)
            sliderVida = GameObject.Find("SliderVida")?.GetComponent<Slider>();

        if (textoVida == null)
            textoVida = GameObject.Find("TextoVida")?.GetComponent<TMP_Text>();
    }

    public void ActualizarMonedas(int cantidad)
    {
        if (textoMonedas == null)
            return;

        textoMonedas.text = cantidad.ToString();
    }

    public void ActualizarNivel(int nivel)
    {
        if (textoNivel == null)
            return;

        textoNivel.text = "Lvl " + nivel;
    }

    public void ActualizarBarraVida(int vidaActual, int vidaMaxima)
    {
        if (sliderVida != null)
        {
            sliderVida.maxValue = vidaMaxima;
            sliderVida.value = vidaActual;
        }

        if (textoVida != null)
            textoVida.text = $"{vidaActual}/{vidaMaxima}";
    }

    public void ActualizarVelocidad(float nuevaVelocidad)
    {
        if (textoVelocidad != null)
            textoVelocidad.text = nuevaVelocidad.ToString("0.0");
    }

    public void MostrarVentanaMejora()
    {
        if (ventanaMejora == null || ventanaMejora.activeSelf)
            return;

        ventanaMejora.SetActive(true);
        Time.timeScale = 0f;

        botonVida.interactable = ControladorJugador.instance == null || ControladorJugador.instance.ObtenerVidaMaxima() < 200;
        botonVelocidad.interactable = ControladorJugador.instance == null || ControladorJugador.instance.ObtenerVelocidad() < 10f;

        if (botonDefaultMejora != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(botonDefaultMejora);
        }
    }

    public void MostrarVentanaMejoraSiPendiente()
    {
        if (GameManager.Instance == null || !GameManager.Instance.mejoraPendiente)
            return;

        if (SceneManager.GetActiveScene().buildIndex != 1)
            return;

        MostrarVentanaMejora();
        if (ventanaMejora != null && ventanaMejora.activeSelf)
            GameManager.Instance.mejoraPendiente = false;
    }

    public void ElegirMejoraVida()
    {
        ControladorJugador.instance?.AumentarVidaMaxima(20);
        CerrarVentanaMejora();
    }

    public void ElegirMejoraVelocidad()
    {
        ControladorJugador.instance?.AumentarVelocidad(1.5f);
        CerrarVentanaMejora();
    }

    private void CerrarVentanaMejora()
    {
        if (ventanaMejora != null)
            ventanaMejora.SetActive(false);

        Time.timeScale = 1f;
    }
}
