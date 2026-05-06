using UnityEngine;

public class PruebaGuardado : MonoBehaviour
{
    void Start()
    {
        // Esto debe compilar sin errores
        var datos = SistemaGuardado.Cargar();
        Debug.Log("¡SistemaGuardado funciona! Datos cargados con jefeActual = " + datos.jefeActual);
    }
}
