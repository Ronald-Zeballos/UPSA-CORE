using UnityEngine;

public class VidaJugador : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    private void Start()
    {
        if (ControladorJugador.instance != null)
        {
            ControladorJugador.instance.RegistrarJugador(gameObject);
        }
        else
        {
            vidaActual = Mathf.Clamp(vidaActual > 0 ? vidaActual : vidaMaxima, 0, vidaMaxima);
            UIManager.Instance?.ActualizarBarraVida(vidaActual, vidaMaxima);
        }
    }

    public void AumentarVida(int cantidad)
    {
        if (ControladorJugador.instance != null)
        {
            ControladorJugador.instance.AumentarVidaMaxima(cantidad);
            return;
        }

        vidaMaxima = Mathf.Clamp(vidaMaxima + cantidad, 1, 200);
        vidaActual = vidaMaxima;
        UIManager.Instance?.ActualizarBarraVida(vidaActual, vidaMaxima);
    }

    public void SincronizarDesdeControlador(int nuevaVidaActual, int nuevaVidaMaxima)
    {
        vidaMaxima = Mathf.Clamp(nuevaVidaMaxima, 1, 200);
        vidaActual = Mathf.Clamp(nuevaVidaActual, 0, vidaMaxima);
        UIManager.Instance?.ActualizarBarraVida(vidaActual, vidaMaxima);
    }

    private void OnDestroy()
    {
        ControladorJugador.instance?.DesvincularJugador(gameObject);
    }
}
