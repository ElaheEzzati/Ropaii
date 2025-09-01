using UnityEngine;
using UnityEngine.SceneManagement;

public class BallController : MonoBehaviour
{
    [Header("Kick Settings")]
    public float kickPower = 12f;
    public LineRenderer dragLine;

    [Header("Game Stats")]
    public int coinCount = 0;
    public float playerHealth = 3;
    private int bonusFactor = 1;
    private float bonusTimer = 0f;

    private Rigidbody2D body;
    private Vector2 dragStart;

    public UI_Controller uI_;
    public Skin skin;

    private SpriteRenderer spriteRenderer;
    public SpriteRenderer Backgrand_image;

    public GameManager gameManager;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
        if (dragLine != null) dragLine.positionCount = 0;
    }

    void Start()
    {
        if (GameManager.Instance.playerData.boughtLife)
        {
            coinCount = PlayerPrefs.GetInt("SavedCoins", 0);
            float x = PlayerPrefs.GetFloat("SavedPosX", 0);
            float y = PlayerPrefs.GetFloat("SavedPosY", 0);
            float z = PlayerPrefs.GetFloat("SavedPosZ", 0);
            transform.position = new Vector3(x, y, z);

            playerHealth = PlayerPrefs.GetFloat("PurchaseLifes", 3);
            PlayerPrefs.SetFloat("PurchaseLifes", 0);

            Debug.Log("✅ بازی ادامه پیدا کرد با سکه‌ها و موقعیت قبلی");
        }
        else
        {
            coinCount = 0;
            playerHealth = 3;
            skin.level = 1;
            transform.position = Vector3.zero;

            Debug.Log("🔁 بازی ریست شد از اول");
        }

        uI_.scoreText.text = coinCount.ToString();
        uI_.lifeText.text = playerHealth.ToString();
        UpdateSkinByScore();
    }

    void Update()
    {
        HandleTouch();

        if (bonusTimer > 0f)
        {
            bonusTimer -= Time.deltaTime;
            if (bonusTimer <= 0f)
            {
                bonusFactor = 1;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Menu");
        }
    }

    void HandleTouch()
    {
        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(touch.position);

        switch (touch.phase)
        {
            case TouchPhase.Began:
                dragStart = worldPos;
                if (dragLine != null)
                {
                    dragLine.positionCount = 1;
                    dragLine.SetPosition(0, dragStart);
                }
                break;

            case TouchPhase.Moved:
                if (dragLine != null)
                {
                    dragLine.positionCount = 2;
                    dragLine.SetPosition(1, worldPos);
                }
                break;

            case TouchPhase.Ended:
                Vector2 dragEnd = worldPos;
                Vector2 force = (dragEnd - dragStart).normalized * Vector2.Distance(dragEnd, dragStart) * kickPower;
                body.linearVelocity = Vector2.zero;
                body.AddForce(force, ForceMode2D.Impulse);

                if (dragLine != null) dragLine.positionCount = 0;
                break;
        }
    }

    public void updat_coins()
    {
        coinCount += 1 * bonusFactor;
        uI_.scoreText.text = coinCount.ToString();
        UpdateSkinByScore();
    }

    void UpdateSkinByScore()
    {
        if (skin == null || spriteRenderer == null || Backgrand_image == null) return;

        if (coinCount >= skin.level_4.score && skin.level < 4)
        {
            skin.level = 4;
            spriteRenderer.sprite = skin.level_4.sprite;
            Backgrand_image.sprite = skin.level_4.Backgrand;
        }
        else if (coinCount >= skin.level_3.score && skin.level < 3)
        {
            skin.level = 3;
            spriteRenderer.sprite = skin.level_3.sprite;
            Backgrand_image.sprite = skin.level_3.Backgrand;
        }
        else if (coinCount >= skin.level_2.score && skin.level < 2)
        {
            skin.level = 2;
            spriteRenderer.sprite = skin.level_2.sprite;
            Backgrand_image.sprite = skin.level_2.Backgrand;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("coin"))
        {
            updat_coins();
            Destroy(collision.gameObject);
        }
        else if (collision.collider.CompareTag("time"))
        {
            EnableBonus(3, 12f);
            Destroy(collision.gameObject);
        }
        else if (collision.collider.CompareTag("bomb"))
        {
            playerHealth -= 1;
            if (playerHealth <= 0)
            {
                reset_game();
            }
            uI_.lifeText.text = playerHealth.ToString();
            if (playerHealth < 0) playerHealth = 0;
            Destroy(collision.gameObject);
        }
        else if (collision.collider.CompareTag("hart"))
        {
            playerHealth += 1;
            uI_.lifeText.text = playerHealth.ToString();
            Destroy(collision.gameObject);
        }
    }

    private void reset_game()
    {
        int currentScore = coinCount;
        Vector3 currentPosition = transform.position;
        GameManager.Instance.OnPlayerDeath(currentScore, currentPosition);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(collision.gameObject);
    }

    void EnableBonus(int multiplier, float time)
    {
        bonusFactor = multiplier;
        bonusTimer = time;
    }
}