using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DayTransitionManager : MonoBehaviour
{
    [Header("UI References")]
    public CanvasGroup panelCanvasGroup;
    public TextMeshProUGUI dayText;

    [Header("Timing")]
    public float fadeDuration = 1f;
    public float displayDuration = 2f;

    private void Start()
    {
        // Sembunyikan tampilan awal
        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
    }

    /// <summary>
    /// Panggil method ini untuk menampilkan transisi hari
    /// </summary>
    public void ShowDay(int dayNumber)
    {
        StartCoroutine(AnimateDayTransition(dayNumber));
    }

    private IEnumerator AnimateDayTransition(int dayNumber)
    {
        dayText.text = $"Hari ke-{dayNumber}";

        // Aktifkan interaksi jika perlu (opsional, tergantung UI)
        panelCanvasGroup.interactable = true;
        panelCanvasGroup.blocksRaycasts = true;

        // Fade in
        yield return StartCoroutine(FadeCanvasGroup(panelCanvasGroup, 0f, 1f, fadeDuration));

        // Tunggu beberapa detik
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        yield return StartCoroutine(FadeCanvasGroup(panelCanvasGroup, 1f, 0f, fadeDuration));

        // Nonaktifkan interaksi dan raycast agar UI tidak mengganggu
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float start, float end, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, end, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = end;
    }
}
