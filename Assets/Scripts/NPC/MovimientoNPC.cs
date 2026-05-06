using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoNPC : MonoBehaviour
{
    public Vector2[] direcciones;       // Lista de direcciones a seguir (ej: (1,0), (0,-1), etc.)
    public float velocidad = 2f;        // Velocidad de movimiento
    public float duracionMovimiento = 1f;
    public float duracionEspera = 0.5f;

    private int indice = 0;
    private float contador = 0f;
    private bool estaMoviendo = true;

    private Rigidbody2D rb;
    private Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        contador = duracionMovimiento;
    }

   private void Update()
{
    // Protección por si no hay direcciones asignadas
    if (direcciones == null || direcciones.Length == 0)
        return;

    if (animator != null && animator.GetBool("Hablando"))
    {
        rb.velocity = Vector2.zero;
        animator.SetFloat("MovimientoX", 0);
        return;
    }

    if (estaMoviendo)
    {
        Vector2 dir = direcciones[indice];
        rb.velocity = dir * velocidad;

        if (animator != null)
            animator.SetFloat("MovimientoX", dir.x);

        contador -= Time.deltaTime;

        if (contador <= 0f)
        {
            rb.velocity = Vector2.zero;
            estaMoviendo = false;
            contador = duracionEspera;

            if (animator != null)
                animator.SetFloat("MovimientoX", 0);
        }
    }
    else
    {
        contador -= Time.deltaTime;

        if (contador <= 0f)
        {
            indice = (indice + 1) % direcciones.Length;
            estaMoviendo = true;
            contador = duracionMovimiento;
        }
    }
}

}
