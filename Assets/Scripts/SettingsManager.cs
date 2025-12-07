using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Optional: Save volume settings")]
    private const string MUSIC_VOL_KEY = "MusicVolume";
    private const string SFX_VOL_KEY = "SfxVolume";

    private void Start()
    {
        // Cargar valores guardados
        float musicVol = PlayerPrefs.GetFloat(MUSIC_VOL_KEY, 1f);
        float sfxVol = PlayerPrefs.GetFloat(SFX_VOL_KEY, 1f);

        // Aplicar valores a los sliders
        musicSlider.value = musicVol;
        sfxSlider.value = sfxVol;

        // Aplicar valores al AudioManager
        if (AudioManager.instance != null)
        {
            AudioManager.instance.musicSource.volume = musicVol;
            AudioManager.instance.sfxSource.volume = sfxVol;
        }

        // Escuchar cambios
        musicSlider.onValueChanged.AddListener(OnMusicVolumeChange);
        sfxSlider.onValueChanged.AddListener(OnSfxVolumeChange);
    }

    public void OnMusicVolumeChange(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.musicSource.volume = value;

        PlayerPrefs.SetFloat(MUSIC_VOL_KEY, value);
    }

    public void OnSfxVolumeChange(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.sfxSource.volume = value;

        PlayerPrefs.SetFloat(SFX_VOL_KEY, value);
    }

    public void ExitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
