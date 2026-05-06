using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 3f;
    public FixedJoystick joystick;

    private Vector2 direccion;
    private Rigidbody2D rb;
    private Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

#if UNITY_ANDROID
        if (joystick == null)
        {
            joystick = FindObjectOfType<FixedJoystick>();
            if (joystick == null)
                Debug.LogWarning("Joystick no encontrado en escena.");
        }
#endif

        if (ControladorJugador.instance != null)
            ControladorJugador.instance.RegistrarJugador(gameObject);
        else
            UIManager.Instance?.ActualizarVelocidad(velocidad);
    }

    private void Update()
    {
        float movimientoX;
        float movimientoY;

#if UNITY_ANDROID
        movimientoX = joystick != null ? joystick.Horizontal : 0f;
        movimientoY = joystick != null ? joystick.Vertical : 0f;
#else
        movimientoX = Input.GetAxisRaw("Horizontal");
        movimientoY = Input.GetAxisRaw("Vertical");
#endif

        direccion = new Vector2(movimientoX, movimientoY).normalized;

        if (animator != null)
        {
            animator.SetFloat("MovimientoX", movimientoX);
            animator.SetFloat("MovimientoY", movimientoY);

            if (movimientoX != 0 || movimientoY != 0)
            {
                animator.SetFloat("UltimoX", movimientoX);
                animator.SetFloat("UltimoY", movimientoY);
            }
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + direccion * velocidad * Time.fixedDeltaTime);
    }

    public void AumentarVelocidad(float aumento)
    {
        if (ControladorJugador.instance != null)
        {
            ControladorJugador.instance.AumentarVelocidad(aumento);
            return;
        }

        velocidad = Mathf.Min(velocidad + aumento, 10f);
        UIManager.Instance?.ActualizarVelocidad(velocidad);
    }

    public float ObtenerVelocidad()
    {
        return velocidad;
    }

    public void SincronizarVelocidad(float nuevaVelocidad)
    {
        velocidad = Mathf.Clamp(nuevaVelocidad, 1f, 10f);
        UIManager.Instance?.ActualizarVelocidad(velocidad);
    }
}
