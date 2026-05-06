// Moneda.cs
using UnityEngine;

public class Moneda : MonoBehaviour
{
    [SerializeField] private int cantidad = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ControladorJugador.instance.SumarMonedas(cantidad);
            Destroy(gameObject);
        }
    }
}
