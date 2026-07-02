using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UniversalFader : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private SpriteRenderer[] spriteRenderers;
    private Renderer[] renderers;

    private Coroutine fadeCoroutine;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null && GetComponent<RectTransform>() != null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in renderers)
        {
            foreach (Material mat in r.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    mat.SetFloat("_Mode", 3);
                    mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);

                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

                    mat.renderQueue = 3000;
                }
            }
        }
    }

    public void FadeOut(float duration)
    {
        StartFade(0f, duration);
    }

    public void FadeIn(float duration)
    {
        StartCoroutine(Wait(2, duration));
    }

    private IEnumerator Wait(float time, float fadeInDuration)
    {
        FadeOut(0.01f);
        yield return new WaitForSeconds(time);
        StartFade(1f, fadeInDuration);
    }

    private void StartFade(float targetAlpha, float duration)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(Fade(targetAlpha, duration));
    }

    IEnumerator Fade(float targetAlpha, float duration)
    {
        float time = 0;

        float startAlpha = GetCurrentAlpha();

        while (time < duration)
        {
            time += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                time / duration
            );

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    void SetAlpha(float alpha)
    {
        // UI
        if (canvasGroup != null)
            canvasGroup.alpha = alpha;

        // Sprite
        foreach (SpriteRenderer sr in spriteRenderers)
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }

        // Mesh
        foreach (Renderer r in renderers)
        {
            foreach (Material mat in r.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color c = mat.color;
                    c.a = alpha;
                    mat.color = c;
                }
            }
        }
    }

    float GetCurrentAlpha()
    {
        if (canvasGroup != null)
            return canvasGroup.alpha;

        if (spriteRenderers.Length > 0)
            return spriteRenderers[0].color.a;

        if (renderers.Length > 0 &&
            renderers[0].material.HasProperty("_Color"))
            return renderers[0].material.color.a;

        return 1f;
    }
}