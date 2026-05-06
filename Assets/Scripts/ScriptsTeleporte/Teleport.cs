using System.Collections;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    [SerializeField] private Transform destino;

    private bool puedeTeletransportar = true;
    private FadePantalla fade;
    private CamaraSuave camara;
    private Collider2D col;

    private void Start()
    {
        fade = FindObjectOfType<FadePantalla>();
        camara = Camera.main.GetComponent<CamaraSuave>();
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (puedeTeletransportar && other.CompareTag("Player"))
            StartCoroutine(TeleportConFade(other.transform));
    }

    private IEnumerator TeleportConFade(Transform jugador)
    {
        puedeTeletransportar = false;
        if (col != null)
            col.enabled = false;

        MovimientoJugador movimientoJugador = jugador.GetComponent<MovimientoJugador>();
        if (movimientoJugador != null)
            movimientoJugador.enabled = false;

        Rigidbody2D rbJugador = jugador.GetComponent<Rigidbody2D>();
        if (rbJugador != null)
            rbJugador.velocity = Vector2.zero;

        if (camara != null)
            camara.ActivarSeguimiento(false);

        if (fade != null)
            yield return StartCoroutine(fade.FadeOut());

        yield return new WaitForSecondsRealtime(0.05f);
        jugador.position = destino.position;

        if (camara != null)
            camara.ForzarActualizarCamara();

        Teleport destinoScript = destino.GetComponent<Teleport>();
        if (destinoScript != null)
            destinoScript.DesactivarTemporalmente();

        yield return new WaitForSecondsRealtime(0.05f);
        if (fade != null)
            yield return StartCoroutine(fade.FadeIn());

        if (camara != null)
            camara.ActivarSeguimiento(true);

        if (movimientoJugador != null)
            movimientoJugador.enabled = true;

        yield return new WaitForSecondsRealtime(0.2f);
        if (col != null)
            col.enabled = true;

        puedeTeletransportar = true;
    }

    public void DesactivarTemporalmente()
    {
        StartCoroutine(EsperarParaActivar());
    }

    private IEnumerator EsperarParaActivar()
    {
        puedeTeletransportar = false;

        Collider2D miCollider = col != null ? col : GetComponent<Collider2D>();
        if (miCollider != null)
            miCollider.enabled = false;

        yield return new WaitForSecondsRealtime(0.8f);

        if (miCollider != null)
            miCollider.enabled = true;

        puedeTeletransportar = true;
    }
}
