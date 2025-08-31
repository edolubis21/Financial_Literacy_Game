using UnityEngine;
using System.Collections;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("Nama GameObject UI Game Over (harus ada CanvasGroup)")]
    [SerializeField] private string gameOverObjectName = "GameOverText";

    [Header("Durasi Fade In (detik)")]
    [SerializeField] private float fadeDuration = 1f;

    private CanvasGroup gameOverCanvasGroup;

    [SerializeField] private GameObject gameOverBackground;
    private TextMeshProUGUI gameOverText;

    private void Start()
    {
        // Cari GameObject berdasarkan nama (boleh dalam keadaan inactive)
        GameObject go = GameObject.Find(gameOverObjectName);
        if (go != null)
        {
            gameOverCanvasGroup = go.GetComponent<CanvasGroup>();
        }

        // Validasi dan sembunyikan
        if (gameOverCanvasGroup != null)
        {
            gameOverCanvasGroup.alpha = 0f;
            gameOverBackground.SetActive(false);
            gameOverCanvasGroup.gameObject.SetActive(false);
            gameOverText = go.GetComponentInChildren<TextMeshProUGUI>(true);

        }
        else
        {
            Debug.LogWarning("CanvasGroup tidak ditemukan pada GameObject: " + gameOverObjectName);
        }
    }

    public void ShowGameOver()
    {
        if (gameOverCanvasGroup != null)
        {
            gameOverCanvasGroup.gameObject.SetActive(true); // aktifkan dulu
            gameOverBackground.SetActive(true);
            StartCoroutine(FadeInGameOver());
        }
    }


    public void ShowFinishGame()
    {
        if (gameOverCanvasGroup != null)
        {
            gameOverCanvasGroup.gameObject.SetActive(true); // aktifkan dulu
            gameOverBackground.SetActive(true);
            StartCoroutine(FadeInGameOver());
        }
    }

    private IEnumerator FadeInGameOver()
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            gameOverCanvasGroup.alpha = alpha;
            var data = SaveV2.Data;
            gameOverText.text = $"Terimakasih talah memainkan game ini\nKamu bertahan selama: {data.CurrentDay} hari \nJawaban benar: {data.RightAnswer} \nJawaban salah: {data.WrongAnswer}";

            yield return null;
        }

        gameOverCanvasGroup.alpha = 1f; // pastikan penuh

        SaveV2.DeleteSaveData();
    }
}
