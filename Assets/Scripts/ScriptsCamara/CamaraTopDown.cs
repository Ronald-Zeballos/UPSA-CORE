using UnityEngine;

public class CamaraSeguir : MonoBehaviour
{
    [SerializeField] private Transform objetivo; // El personaje a seguir
    [SerializeField] private float suavizado = 0.125f;
    [SerializeField] private Vector3 offset; // Posición relativa

    private void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + offset;
        Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, suavizado);
        transform.position = new Vector3(posicionSuavizada.x, posicionSuavizada.y, transform.position.z); // Mantiene Z fijo
    }
}
