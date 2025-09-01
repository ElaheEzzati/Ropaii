using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class MusicController : MonoBehaviour
{
    public AudioSource musicSource;

    [Header("UI Elements")]
    public Button toggleButton;
    public Image buttonIcon; // اگر از آیکون استفاده می‌کنی
    public Sprite playSprite;
    public Sprite pauseSprite;

    private bool isPlaying = true;

    void Start()
    {
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        UpdateButtonUI();
    }

    public void ToggleMusic()
    {
        if (isPlaying)
            musicSource.Pause();
        else
            musicSource.Play();

        isPlaying = !isPlaying;
        UpdateButtonUI();
    }

    void UpdateButtonUI()
    {

        if (buttonIcon != null)
            buttonIcon.sprite = isPlaying ? playSprite : pauseSprite;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // پیدا کردن دکمه و آیکون در صحنه جدید
        toggleButton = GameObject.Find("ToggleMusicButton")?.GetComponent<Button>();
        buttonIcon = GameObject.Find("MusicIcon")?.GetComponent<Image>();

        if (toggleButton != null)
        {
            toggleButton.onClick.RemoveAllListeners();
            toggleButton.onClick.AddListener(ToggleMusic);
        }

        UpdateButtonUI();
    }
}