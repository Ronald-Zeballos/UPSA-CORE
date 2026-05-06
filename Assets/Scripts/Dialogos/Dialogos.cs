using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Dialogos : MonoBehaviour
{
    public event Action IniciarCallback;
    public event Action TerminoCallback;

    [SerializeField] private GameObject MarcaDialogo;
    [SerializeField] private GameObject PanelDialogo;
    [SerializeField] private TMP_Text TextoDialogo;
    [SerializeField, TextArea(2, 3)] private string[] LineasDialogo;

    private float typingTime = 0.03f;
    private bool isPlayerInRange = false;
    private bool didDialogueStart = false;
    private int lineIndex = 0;

    private bool puedeInteractuar = true;
    private bool estaBloqueadoTemporalmente = false;

    private void Update()
    {
        if (!isPlayerInRange || estaBloqueadoTemporalmente) return;

        bool accionPC = Input.GetKeyDown(KeyCode.Space);
        bool accionMovil = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;

        if (!(accionPC || accionMovil)) return;

        if (didDialogueStart)
        {
            if (TextoDialogo.text == LineasDialogo[lineIndex])
                NexDialogueLine();
            else
            {
                StopAllCoroutines();
                TextoDialogo.text = LineasDialogo[lineIndex];
            }
        }
        else if (puedeInteractuar)
        {
            IniciarDialogo();
        }
    }

    private void IniciarDialogo()
    {
        didDialogueStart = true;
        PanelDialogo.SetActive(true);
        MarcaDialogo.SetActive(false);
        lineIndex = 0;
        Time.timeScale = 0f;

        IniciarCallback?.Invoke();
        StartCoroutine(ShowLine());

        puedeInteractuar = false;
    }

    private void NexDialogueLine()
    {
        lineIndex++;
        if (lineIndex < LineasDialogo.Length)
        {
            StartCoroutine(ShowLine());
        }
        else
        {
            didDialogueStart = false;
            PanelDialogo.SetActive(false);
            MarcaDialogo.SetActive(false);
            Time.timeScale = 1f;

            TerminoCallback?.Invoke();

            // 🔒 Bloqueo temporal
            StartCoroutine(TemporizadorDesbloqueo(10f)); // cambia el tiempo aquí
        }
    }

    private IEnumerator TemporizadorDesbloqueo(float segundos)
    {
        estaBloqueadoTemporalmente = true;
        yield return new WaitForSecondsRealtime(segundos);
        estaBloqueadoTemporalmente = false;
    }

    private IEnumerator ShowLine()
    {
        TextoDialogo.text = string.Empty;
        foreach (char ch in LineasDialogo[lineIndex])
        {
            TextoDialogo.text += ch;
            yield return new WaitForSecondsRealtime(typingTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
        {
            isPlayerInRange = true;

            if (puedeInteractuar && !estaBloqueadoTemporalmente)
                MarcaDialogo.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D c)
    {
        if (c.CompareTag("Player"))
        {
            isPlayerInRange = false;
            MarcaDialogo.SetActive(false);
            puedeInteractuar = true;
        }
    }
}
