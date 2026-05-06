using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Dialogos), typeof(Collider2D), typeof(SpriteRenderer))]
public class NPCProfesor : MonoBehaviour
{
    [SerializeField] private int idJefe;

    private Dialogos dialogos;
    private Collider2D coll;
    private SpriteRenderer sr;
    private System.Action desactivarColliderCallback;

    private void Awake()
    {
        dialogos = GetComponent<Dialogos>();
        coll = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        int jefeActual = GameManager.Instance.ObtenerJefeActual();
        bool fueDerrotado = GameManager.Instance.EstaDerrotado(idJefe);

        if (fueDerrotado || jefeActual >= GameManager.Instance.TotalJefes)
        {
            SetEstado(false);
            return;
        }

        if (idJefe == jefeActual)
            Activar();
        else
            SetEstado(false);
    }

    private void Activar()
    {
        coll.enabled = true;
        sr.color = Color.white;

        desactivarColliderCallback = () => coll.enabled = false;
        dialogos.IniciarCallback += desactivarColliderCallback;
        dialogos.TerminoCallback += CargarCombate;
    }

    private void SetEstado(bool activo)
    {
        coll.enabled = activo;
        sr.color = activo ? Color.white : new Color(1f, 1f, 1f, 0.4f);
    }

    private void CargarCombate()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
            GameManager.Instance.GuardarUltimaPosicion(jugador.transform.position);

        GameManager.Instance.jefeQueEstoyCombatiendo = idJefe;
        SceneManager.LoadScene(2);
    }

    private void OnDestroy()
    {
        if (dialogos == null)
            return;

        if (desactivarColliderCallback != null)
            dialogos.IniciarCallback -= desactivarColliderCallback;

        dialogos.TerminoCallback -= CargarCombate;
    }
}
