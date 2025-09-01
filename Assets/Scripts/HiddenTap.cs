using UnityEngine;

public class HiddenTap : MonoBehaviour
{
    [Header("Cheat Settings")]
    public int tapLimit = 5;
    public int rewardAmount = 50;
    public int extraLives = 3;
    public float timeWindow = 2f;

    private int tapCount = 0;
    private float countdown = 0f;

    private bool coinRewardUsed = false;
    private bool lifeRewardUsed = false;

    public BallController ballController;

    void Update()
    {
        if (coinRewardUsed && lifeRewardUsed) return;

        if (countdown > 0f)
            countdown -= Time.deltaTime;
        else
            tapCount = 0;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 tap = Camera.main.ScreenToViewportPoint(Input.mousePosition);

            if (!coinRewardUsed && tap.x > 0.4f && tap.x < 0.6f && tap.y > 0.8f)
            {
                tapCount++;
                countdown = timeWindow;

                if (tapCount >= tapLimit)
                {
                    ActiveCoinReward();
                    tapCount = 0;
                }
            }
            else if (!lifeRewardUsed && tap.x > 0.8f && tap.y > 0.4f && tap.y < 0.6f)
            {
                tapCount++;
                countdown = timeWindow;

                if (tapCount >= tapLimit)
                {
                    ActiveLifeReward();
                    tapCount = 0;

                }
            }
        }
    }
    void ActiveCoinReward()
    {
        ballController.coinCount += rewardAmount;
        ballController.uI_.scoreText.text = ballController.coinCount.ToString();
        coinRewardUsed = true;
        Debug.Log($"Hidden reward: +{rewardAmount} coins!");
    }

    void ActiveLifeReward()
    {
        ballController.playerHealth += extraLives;
        ballController.uI_.lifeText.text = ballController.playerHealth.ToString();
        lifeRewardUsed = true;
        Debug.Log($"Hidden reward: +{extraLives} hearts!");
    }


}
