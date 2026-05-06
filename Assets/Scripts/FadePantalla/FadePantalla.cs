using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadePantalla : MonoBehaviour
{
    public Image imagenNegra;
    [SerializeField] private float velocidadFade = 1.8f;

    private void Start()
    {
        if (imagenNegra != null)
            imagenNegra.color = new Color(0f, 0f, 0f, 0f);
    }

    public IEnumerator FadeOut()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * velocidadFade;
            SetAlpha(t);
            yield return null;
        }

        SetAlpha(1f);
    }

    public IEnumerator FadeIn()
    {
        float t = 1f;
        while (t > 0f)
        {
            t -= Time.unscaledDeltaTime * velocidadFade;
            SetAlpha(t);
            yield return null;
        }

        SetAlpha(0f);
    }

    private void SetAlpha(float alpha)
    {
        if (imagenNegra == null)
            return;

        imagenNegra.color = new Color(0f, 0f, 0f, Mathf.Clamp01(alpha));
    }
}
