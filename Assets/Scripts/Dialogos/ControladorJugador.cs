using UnityEngine;

public class ControladorJugador : MonoBehaviour
{
    public static ControladorJugador instance;

    [Header("Progreso")]
    [SerializeField] private int monedas;

    [Header("Stats persistentes")]
    [SerializeField] private int vidaMaxima = 100;
    [SerializeField] private int vidaActual = 100;
    [SerializeField] private float velocidad = 3f;

    private GameObject jugadorActual;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        vidaMaxima = Mathf.Clamp(vidaMaxima, 1, 200);
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);
        velocidad = Mathf.Clamp(velocidad, 1f, 10f);
    }

    public void SumarMonedas(int cantidad)
    {
        monedas = Mathf.Max(0, monedas + cantidad);
        ProcesarSubidasDeNivel();
        RefrescarHUD();
    }

    private void ProcesarSubidasDeNivel()
    {
        if (GameManager.Instance == null)
            return;

        bool subioNivel = false;
        while (GameManager.Instance.nivelActual < 20 &&
               monedas >= GameManager.Instance.nivelActual * GameManager.Instance.monedasParaSubirNivel)
        {
            GameManager.Instance.nivelActual++;
            GameManager.Instance.mejoraPendiente = true;
            subioNivel = true;
        }

        if (subioNivel)
            UIManager.Instance?.MostrarVentanaMejoraSiPendiente();
    }

    public int ObtenerMonedas() => monedas;

    public int ObtenerVidaMaxima() => vidaMaxima;

    public int ObtenerVidaActual() => vidaActual;

    public float ObtenerVelocidad() => velocidad;

    public void EstablecerMonedas(int cantidad)
    {
        monedas = Mathf.Max(0, cantidad);
        RefrescarHUD();
    }

    public int AplicarPenalizacionPorDerrota()
    {
        if (monedas <= 0)
            return 0;

        int monedasPerdidas = Mathf.Max(1, Mathf.CeilToInt(monedas * 0.2f));
        monedas = Mathf.Max(0, monedas - monedasPerdidas);
        RefrescarHUD();
        return monedasPerdidas;
    }

    public void EstablecerVidaActual(int nuevaVida)
    {
        vidaActual = Mathf.Clamp(nuevaVida, 0, vidaMaxima);
        SincronizarJugadorActual();
    }

    public void RestaurarVidaCompleta()
    {
        vidaActual = vidaMaxima;
        SincronizarJugadorActual();
    }

    public void AumentarVidaMaxima(int cantidad)
    {
        vidaMaxima = Mathf.Clamp(vidaMaxima + cantidad, 1, 200);
        vidaActual = vidaMaxima;
        SincronizarJugadorActual();
    }

    public void AumentarVelocidad(float aumento)
    {
        velocidad = Mathf.Clamp(velocidad + aumento, 1f, 10f);
        SincronizarJugadorActual();
    }

    public void RegistrarJugador(GameObject jugador)
    {
        if (jugador == null)
            return;

        jugadorActual = jugador;

        var vidaComp = jugador.GetComponent<VidaJugador>();
        if (vidaComp != null && vidaComp.vidaMaxima > 0)
        {
            if (vidaMaxima <= 0)
                vidaMaxima = vidaComp.vidaMaxima;

            if (vidaActual <= 0 || vidaActual > vidaMaxima)
                vidaActual = vidaMaxima;
        }

        var movimientoComp = jugador.GetComponent<MovimientoJugador>();
        if (movimientoComp != null && movimientoComp.ObtenerVelocidad() > 0f && velocidad <= 0f)
            velocidad = movimientoComp.ObtenerVelocidad();

        SincronizarJugadorActual();
    }

    public void DesvincularJugador(GameObject jugador)
    {
        if (jugadorActual == jugador)
            jugadorActual = null;
    }

    public void CargarEstadoJugador(int monedasGuardadas, int vidaActualGuardada, int vidaMaximaGuardada, float velocidadGuardada)
    {
        monedas = Mathf.Max(0, monedasGuardadas);
        vidaMaxima = Mathf.Clamp(vidaMaximaGuardada, 1, 200);
        vidaActual = Mathf.Clamp(vidaActualGuardada, 0, vidaMaxima);
        velocidad = Mathf.Clamp(velocidadGuardada, 1f, 10f);

        SincronizarJugadorActual();
    }

    public void RefrescarHUD()
    {
        UIManager.Instance?.ActualizarMonedas(monedas);
        UIManager.Instance?.ActualizarBarraVida(vidaActual, vidaMaxima);
        UIManager.Instance?.ActualizarVelocidad(velocidad);

        if (GameManager.Instance != null)
            UIManager.Instance?.ActualizarNivel(GameManager.Instance.nivelActual);
    }

    private void SincronizarJugadorActual()
    {
        if (jugadorActual != null)
        {
            var vidaComp = jugadorActual.GetComponent<VidaJugador>();
            vidaComp?.SincronizarDesdeControlador(vidaActual, vidaMaxima);

            var movimientoComp = jugadorActual.GetComponent<MovimientoJugador>();
            movimientoComp?.SincronizarVelocidad(velocidad);
        }

        RefrescarHUD();
    }
}

