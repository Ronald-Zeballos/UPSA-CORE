using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public List<Personajes> personajes;
    public int monedasParaSubirNivel = 10;
    public int nivelActual = 1;
    public bool mejoraPendiente;

    private HashSet<string> npcsQueYaDieronMonedas = new HashSet<string>();
    private bool[] jefesDerrotados = new bool[7];
    private int jefeActual;
    private Vector3 ultimaPosicion;
    private Vector3 spawnInicialMapa;
    private bool tieneUltimaPosicion;
    private bool tieneSpawnInicial;
    private bool forzarSpawnInicial;

    public int jefeQueEstoyCombatiendo = -1;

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

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void RegistrarNPCMonedaUsado(string npcID)
    {
        npcsQueYaDieronMonedas.Add(npcID);
    }

    public bool NPCYaEntrego(string npcID)
    {
        return npcsQueYaDieronMonedas.Contains(npcID);
    }

    public void ResetNPCMonedas()
    {
        npcsQueYaDieronMonedas.Clear();
    }

    public void JefeDerrotado(int idJefe)
    {
        if (idJefe < 0 || idJefe >= jefesDerrotados.Length)
            return;

        jefesDerrotados[idJefe] = true;
        if (idJefe == jefeActual)
            jefeActual = Mathf.Min(jefeActual + 1, jefesDerrotados.Length);
    }

    public bool EstaDerrotado(int idJefe)
    {
        return idJefe >= 0 && idJefe < jefesDerrotados.Length && jefesDerrotados[idJefe];
    }

    public int ObtenerJefeActual() => jefeActual;

    public int TotalJefes => jefesDerrotados.Length;

    public void RegistrarSpawnInicial(Vector3 pos)
    {
        if (!tieneSpawnInicial)
        {
            spawnInicialMapa = pos;
            tieneSpawnInicial = true;
        }
    }

    public void GuardarUltimaPosicion(Vector3 pos)
    {
        ultimaPosicion = pos;
        tieneUltimaPosicion = true;
        forzarSpawnInicial = false;
    }

    public Vector3 ObtenerUltimaPosicion() => ultimaPosicion;

    public Vector3 ObtenerPosicionDeAparicion(Vector3 posicionPorDefecto)
    {
        RegistrarSpawnInicial(posicionPorDefecto);

        if (forzarSpawnInicial && tieneSpawnInicial)
        {
            forzarSpawnInicial = false;
            return spawnInicialMapa;
        }

        return tieneUltimaPosicion ? ultimaPosicion : posicionPorDefecto;
    }

    public void MarcarRespawnEnSpawnInicial()
    {
        forzarSpawnInicial = true;
        if (tieneSpawnInicial)
        {
            ultimaPosicion = spawnInicialMapa;
            tieneUltimaPosicion = true;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 1)
        {
            ControladorJugador.instance?.RefrescarHUD();
            UIManager.Instance?.MostrarVentanaMejoraSiPendiente();
        }
    }

    public void GuardarProgreso()
    {
        var datos = new DatosGuardado
        {
            monedas = ControladorJugador.instance.ObtenerMonedas(),
            nivel = nivelActual,
            jefeActual = jefeActual,
            jefesDerrotados = jefesDerrotados,
            npcsEntregados = new List<string>(npcsQueYaDieronMonedas),
            vidaActual = ControladorJugador.instance.ObtenerVidaActual(),
            vidaMaxima = ControladorJugador.instance.ObtenerVidaMaxima(),
            velocidad = ControladorJugador.instance.ObtenerVelocidad(),
            posX = ultimaPosicion.x,
            posY = ultimaPosicion.y,
            posZ = ultimaPosicion.z
        };

        SistemaGuardado.Guardar(datos);
    }

    public void CargarProgreso()
    {
        DatosGuardado datos = SistemaGuardado.Cargar();

        jefeActual = datos.jefeActual;
        nivelActual = datos.nivel;
        npcsQueYaDieronMonedas = new HashSet<string>(datos.npcsEntregados);
        jefesDerrotados = datos.jefesDerrotados ?? new bool[7];
        ultimaPosicion = new Vector3(datos.posX, datos.posY, datos.posZ);
        tieneUltimaPosicion = ultimaPosicion != Vector3.zero;
        forzarSpawnInicial = false;

        ControladorJugador.instance?.CargarEstadoJugador(
            datos.monedas,
            datos.vidaActual,
            datos.vidaMaxima <= 0 ? 100 : datos.vidaMaxima,
            datos.velocidad <= 0f ? 3f : datos.velocidad);
    }
}
