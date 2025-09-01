using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
public class PlayerData
{
    public int score;
    public Vector3 position;
    public bool boughtLife;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerData playerData = new PlayerData();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnPlayerDeath(int currentScore, Vector3 currentPosition)
    {
        playerData.score = currentScore;
        playerData.position = currentPosition;
        playerData.boughtLife = false;

        PlayerPrefs.SetInt("SavedCoins", currentScore); // ذخیره‌ی سکه‌ها
        PlayerPrefs.SetFloat("SavedPosX", currentPosition.x);
        PlayerPrefs.SetFloat("SavedPosY", currentPosition.y);
        PlayerPrefs.SetFloat("SavedPosZ", currentPosition.z);

        SceneManager.LoadScene("Shop");
    }

    public void OnLifePurchased()
    {
        playerData.boughtLife = true;
    }

    public void ReturnToGame()
    {
        if (playerData.boughtLife)
        {
            SceneManager.LoadScene("Game");
        }
        else
        {
            // ریست کامل بازی
            PlayerPrefs.DeleteKey("SavedCoins");
            PlayerPrefs.DeleteKey("SavedPosX");
            PlayerPrefs.DeleteKey("SavedPosY");
            PlayerPrefs.DeleteKey("SavedPosZ");

            SceneManager.LoadScene("Game");
        }
    }

    public void RestorePlayerState(GameObject player)
    {
        if (playerData.boughtLife)
        {
            player.transform.position = playerData.position;

            ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
            if (scoreManager != null)
            {
                scoreManager.SetScore(playerData.score);
            }

            playerData.boughtLife = false;
        }
    }

    // ✅ کلاس داخلی برای مدیریت امتیاز
    public class ScoreManager : MonoBehaviour
    {
        public Text scoreText;
        private int currentScore;

        public void SetScore(int score)
        {
            currentScore = score;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (scoreText != null)
                scoreText.text = "Score: " + currentScore;
        }
    }
}