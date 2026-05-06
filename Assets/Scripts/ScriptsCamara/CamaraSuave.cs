using UnityEngine;

public class CamaraSuave : MonoBehaviour
{
    public Transform jugador;
    public float suavizado = 0.125f;
    public Vector3 offset;

    private bool seguirJugador = true;

    void FixedUpdate()
    {
        if (seguirJugador && jugador != null)
        {
            Vector3 posicionDeseada = jugador.position + offset;
            Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, suavizado);
            transform.position = new Vector3(posicionSuavizada.x, posicionSuavizada.y, transform.position.z);
        }
    }

    // Activa o desactiva el seguimiento
    public void ActivarSeguimiento(bool activar)
    {
        seguirJugador = activar;
    }

    // Establece manualmente el objetivo
    public void EstablecerObjetivo(Transform nuevoJugador)
    {
        jugador = nuevoJugador;
    }

    // ?? Fuerza a la cámara a posicionarse EXACTAMENTE sobre el jugador
    public void ForzarActualizarCamara()
    {
        if (jugador != null)
        {
            transform.position = new Vector3(jugador.position.x + offset.x, jugador.position.y + offset.y, transform.position.z);
        }
    }
}
