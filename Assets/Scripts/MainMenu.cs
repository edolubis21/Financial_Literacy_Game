using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("UI Sliders (Optional)")]
    public Slider musicSlider;
    public Slider soundSlider;

    void Start()
    {
        if (Audio.IsInitialized)
        {
            if (musicSlider != null)
                musicSlider.value = Audio.GetMusicVolume();

            if (soundSlider != null)
                soundSlider.value = Audio.GetSoundVolume();
        }

        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(SetMusicVolume);

        if (soundSlider != null)
            soundSlider.onValueChanged.AddListener(SetSoundVolume);
    }

    public void SetMusicVolume(float value)
    {
        Audio.SetMusicMixerVolume(value);
    }

    public void SetSoundVolume(float value)
    {
        Audio.SetSoundMixerVolume(value);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Kos");
    }

        public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
