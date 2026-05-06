using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("Referencias manuales opcionales")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Button continuarBtn;
    [SerializeField] private Button salirBtn;

    private bool isPaused = false;

    private void Awake()
    {
        // Asignar referencias si no están desde el Inspector
        if (pauseMenu == null)
            pauseMenu = GameObject.Find("PauseMenu");

        if (continuarBtn == null)
            continuarBtn = GameObject.Find("BtnContinuar")?.GetComponent<Button>();

        if (salirBtn == null)
            salirBtn = GameObject.Find("BtnSalir")?.GetComponent<Button>();

        // Verificación
        if (pauseMenu == null || continuarBtn == null || salirBtn == null)
        {
            Debug.LogError("[PauseMenuController] No se pudieron asignar referencias automáticamente.");
            return;
        }

        // Listeners
        continuarBtn.onClick.RemoveAllListeners();
        continuarBtn.onClick.AddListener(TogglePause);

        salirBtn.onClick.RemoveAllListeners();
        salirBtn.onClick.AddListener(GuardarYSalirAlMenu);

        // Asegurarse de que el menú empieza oculto
        pauseMenu.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        pauseMenu.SetActive(isPaused);
        Debug.Log("? Pausa: " + isPaused);
    }

    private void GuardarYSalirAlMenu()
    {
        Debug.Log("?? Guardando y saliendo...");
        GameManager.Instance?.GuardarProgreso();
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
