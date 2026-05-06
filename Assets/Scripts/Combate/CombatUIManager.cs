// CombatUIManager.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CombatUIManager : MonoBehaviour
{
    [Header("Jugador")]
    public Slider sliderVidaJugador;
    public TMP_Text textoVidaJugador;

    [Header("Enemigo")]
    public Slider sliderVidaEnemigo;
    public TMP_Text textoVidaEnemigo;

    [Header("Resultado")]
    public TMP_Text textoResultado;  // arrástralo en el Inspector

    public void Inicializar(int vidaJug, int vidaEnem)
    {
        // Ocultar texto de resultado
        if (textoResultado != null)
            textoResultado.gameObject.SetActive(false);

        // Jugador
        if (sliderVidaJugador != null)
        {
            sliderVidaJugador.maxValue = vidaJug;
            sliderVidaJugador.value = vidaJug;
        }
        if (textoVidaJugador != null)
            textoVidaJugador.text = $"{vidaJug}/{vidaJug}";

        // Enemigo
        if (sliderVidaEnemigo != null)
        {
            sliderVidaEnemigo.maxValue = vidaEnem;
            sliderVidaEnemigo.value = vidaEnem;
        }
        if (textoVidaEnemigo != null)
            textoVidaEnemigo.text = $"{vidaEnem}/{vidaEnem}";
    }

    public void UpdatePlayerLife(int actual, int max)
    {
        if (sliderVidaJugador != null)
            sliderVidaJugador.value = actual;
        if (textoVidaJugador != null)
            textoVidaJugador.text = $"{actual}/{max}";
    }

    public void UpdateEnemyLife(int actual, int max)
    {
        if (sliderVidaEnemigo != null)
            sliderVidaEnemigo.value = actual;
        if (textoVidaEnemigo != null)
            textoVidaEnemigo.text = $"{actual}/{max}";
    }

    public void MostrarResultado(string mensaje)
    {
        if (textoResultado != null)
        {
            textoResultado.text = mensaje;
            textoResultado.gameObject.SetActive(true);
        }
    }
}
