using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsMenuController : MonoBehaviour
{
    [Header("Panels")]
    [Tooltip("Panel completo de Opciones")]
    [SerializeField] private GameObject panelOpciones;
    [Tooltip("Sub-panel con la guía de Controles")]
    [SerializeField] private GameObject panelControles;

    [Header("Botones")]
    [Tooltip("Botón que abre el panel de opciones")]
    [SerializeField] private Button botonAbrirOpciones;
    [Tooltip("Botón que cierra el panel de opciones")]
    [SerializeField] private Button botonCerrarOpciones;
    [Tooltip("Botón que abre la guía de controles")]
    [SerializeField] private Button botonVerControles;
    [Tooltip("Botón que cierra la guía de controles")]
    [SerializeField] private Button botonCerrarControles;

    void Awake()
    {
        // Asegurarnos de empezar ocultos
        panelOpciones?.SetActive(false);
        panelControles?.SetActive(false);

        // Conectar listeners
        if (botonAbrirOpciones != null)
            botonAbrirOpciones.onClick.AddListener(() => panelOpciones.SetActive(true));

        if (botonCerrarOpciones != null)
            botonCerrarOpciones.onClick.AddListener(() => panelOpciones.SetActive(false));

        if (botonVerControles != null)
            botonVerControles.onClick.AddListener(() => panelControles.SetActive(true));

        if (botonCerrarControles != null)
            botonCerrarControles.onClick.AddListener(() => panelControles.SetActive(false));
    }
}
