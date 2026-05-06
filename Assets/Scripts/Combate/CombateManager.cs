using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class DatosCombate
{
    [Tooltip("Nombre que aparecera como titulo del jefe")]
    public string nombre;

    [FormerlySerializedAs("vidaMÃ¡xima")]
    [Tooltip("Vida maxima del jefe")]
    public int vidaMaxima;

    [Tooltip("Prefab del jefe con Animator")]
    public GameObject prefabJefe;

    [Tooltip("Lista de preguntas que hace este jefe")]
    public CombateManager.Pregunta[] preguntas;
}

public class CombateManager : MonoBehaviour
{
    [Header("Jefes")]
    public DatosCombate[] datosDeJefes;
    public int debugJefeIndex = -1;

    [Header("Spawn del Jefe")]
    public Transform puntoSpawnJefe;

    [Header("UI de Combate")]
    public CombatUIManager uiCombat;

    [Header("UI Preguntas")]
    public TMP_Text textoPregunta;
    public Button[] botonesRespuesta;
    public TMP_Text[] textoBotones;

    private const int DANIO_CORRECTO = 50;
    private const int DANIO_INCORRECTO = 50;

    private int vidaJugador;
    private int vidaJugadorMaxima;
    private int vidaEnemigo;
    private int jefeIdCombate;
    private int monedasPerdidasEnDerrota;
    private Queue<Pregunta> colaPreguntas;
    private DatosCombate jefeActualData;

    [System.Serializable]
    public class Pregunta
    {
        public string texto;
        public string[] respuestas;
        public int indiceCorrecto;
    }

    private void Start()
    {
        int idx = debugJefeIndex >= 0
            ? debugJefeIndex
            : (GameManager.Instance.jefeQueEstoyCombatiendo >= 0
                ? GameManager.Instance.jefeQueEstoyCombatiendo
                : GameManager.Instance.ObtenerJefeActual());

        if (idx < 0 || idx >= datosDeJefes.Length)
        {
            Debug.LogError($"Indice de jefe invalido: {idx}");
            return;
        }

        jefeIdCombate = idx;
        jefeActualData = datosDeJefes[idx];

        if (jefeActualData.prefabJefe != null && puntoSpawnJefe != null)
        {
            Instantiate(jefeActualData.prefabJefe, puntoSpawnJefe.position, Quaternion.identity);
        }
        else
        {
            Debug.LogError("PrefabJefe o puntoSpawnJefe no asignado");
        }

        vidaJugadorMaxima = ControladorJugador.instance?.ObtenerVidaMaxima() ?? 150;
        vidaJugador = ControladorJugador.instance?.ObtenerVidaActual() ?? vidaJugadorMaxima;
        if (vidaJugador <= 0)
            vidaJugador = vidaJugadorMaxima;

        vidaEnemigo = jefeActualData.vidaMaxima;
        uiCombat.Inicializar(vidaJugador, vidaEnemigo);

        if (jefeActualData.preguntas == null || jefeActualData.preguntas.Length == 0)
        {
            Debug.LogError($"Sin preguntas para {jefeActualData.nombre}");
            StartCoroutine(EndCombat(false));
            return;
        }

        colaPreguntas = new Queue<Pregunta>(jefeActualData.preguntas);
        MostrarSiguientePregunta();
    }

    private void MostrarSiguientePregunta()
    {
        if (colaPreguntas.Count == 0)
            colaPreguntas = new Queue<Pregunta>(jefeActualData.preguntas);

        Pregunta pregunta = colaPreguntas.Peek();
        textoPregunta.text = pregunta.texto;

        for (int i = 0; i < botonesRespuesta.Length; i++)
        {
            bool existe = i < pregunta.respuestas.Length;
            botonesRespuesta[i].gameObject.SetActive(existe);
            if (!existe)
                continue;

            textoBotones[i].text = pregunta.respuestas[i];
            int indiceRespuesta = i;
            botonesRespuesta[i].onClick.RemoveAllListeners();
            botonesRespuesta[i].onClick.AddListener(() => ProcesarRespuesta(indiceRespuesta));
        }
    }

    private void ProcesarRespuesta(int seleccion)
    {
        Pregunta pregunta = colaPreguntas.Dequeue();

        if (seleccion == pregunta.indiceCorrecto)
        {
            vidaEnemigo -= DANIO_CORRECTO;
            uiCombat.UpdateEnemyLife(Mathf.Max(vidaEnemigo, 0), jefeActualData.vidaMaxima);
        }
        else
        {
            vidaJugador -= DANIO_INCORRECTO;
            uiCombat.UpdatePlayerLife(Mathf.Max(vidaJugador, 0), vidaJugadorMaxima);
            colaPreguntas.Enqueue(pregunta);
        }

        if (vidaJugador <= 0)
            StartCoroutine(EndCombat(false));
        else if (vidaEnemigo <= 0)
            StartCoroutine(EndCombat(true));
        else
            MostrarSiguientePregunta();
    }

    private IEnumerator EndCombat(bool gano)
    {
        if (!gano)
        {
            monedasPerdidasEnDerrota = ControladorJugador.instance?.AplicarPenalizacionPorDerrota() ?? 0;
            GameManager.Instance.MarcarRespawnEnSpawnInicial();
            ControladorJugador.instance?.RestaurarVidaCompleta();
        }

        string mensajeResultado = gano
            ? "Victoria!"
            : (monedasPerdidasEnDerrota > 0
                ? $"Derrota... -{monedasPerdidasEnDerrota} monedas"
                : "Derrota...");

        uiCombat.MostrarResultado(mensajeResultado);
        yield return new WaitForSecondsRealtime(2f);

        if (gano)
        {
            ControladorJugador.instance?.EstablecerVidaActual(Mathf.Max(vidaJugador, 1));
            GameManager.Instance.JefeDerrotado(jefeIdCombate);
        }

        GameManager.Instance.jefeQueEstoyCombatiendo = -1;
        SceneManager.LoadScene(1);
    }
}

