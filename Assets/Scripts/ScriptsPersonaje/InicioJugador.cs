using UnityEngine;

public class InicioJugador : MonoBehaviour
{
    private void Start()
    {
        int indexJugador = PlayerPrefs.GetInt("JugadorIndex", 0);
        GameManager.Instance.RegistrarSpawnInicial(transform.position);

        Vector3 spawnPos = GameManager.Instance.ObtenerPosicionDeAparicion(transform.position);

        GameObject jugadorInstanciado = Instantiate(
            GameManager.Instance.personajes[indexJugador].PersonaJugable,
            spawnPos,
            Quaternion.identity
        );

        ControladorJugador.instance?.RegistrarJugador(jugadorInstanciado);

        CamaraSuave camara = Camera.main.GetComponent<CamaraSuave>();
        if (camara != null)
            camara.EstablecerObjetivo(jugadorInstanciado.transform);
    }
}
