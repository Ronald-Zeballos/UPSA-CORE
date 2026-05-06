using UnityEngine;

[RequireComponent(typeof(Dialogos))]
public class NPCMoneda : MonoBehaviour
{
    [SerializeField] private string idUnico = "NPC_Monedas_01";
    [SerializeField] private int monedasADar = 10;

    private bool yaEntregadas;
    private bool esperandoEntrega;
    private Dialogos dialogos;

    private void Awake()
    {
        dialogos = GetComponent<Dialogos>();
        if (dialogos != null)
            dialogos.TerminoCallback += () => esperandoEntrega = true;
    }

    private string ObtenerIdPersistente()
    {
        return $"{idUnico}_{gameObject.name}";
    }

    public void EntregarMonedas()
    {
        string idPersistente = ObtenerIdPersistente();

        if (yaEntregadas || GameManager.Instance.NPCYaEntrego(idPersistente))
        {
            Debug.Log($"[NPCMoneda] {idPersistente} ya entrego sus monedas.");
            return;
        }

        ControladorJugador.instance.SumarMonedas(monedasADar);
        yaEntregadas = true;
        GameManager.Instance.RegistrarNPCMonedaUsado(idPersistente);

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
            GameManager.Instance.GuardarUltimaPosicion(jugador.transform.position);
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (!col.CompareTag("Player"))
            return;

        if (esperandoEntrega && !yaEntregadas)
            EntregarMonedas();

        UIManager.Instance?.MostrarVentanaMejoraSiPendiente();
        esperandoEntrega = false;
    }
}
