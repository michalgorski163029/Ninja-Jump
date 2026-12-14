using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class NinjaController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float jumpForce = 5f;

    [Header("Classic Ninja")]
    public SpriteRenderer ninjaVisual;
    public Animator ninjaAnimator;
    public Sprite ninjaIdleSprite;

    [Header("Mini Ninja")]
    public SpriteRenderer miniNinjaVisual;

    private Rigidbody2D rb;
    private int direction = 1;
    private Coroutine jumpRoutine;
    private int selectedSkin;

    private GameOverManager gameOverManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        gameOverManager =
            FindFirstObjectByType<GameOverManager>();

        selectedSkin = PlayerPrefs.GetInt("SelectedSkin", 0);

        if (ninjaVisual != null)
        {
            ninjaVisual.sprite = ninjaIdleSprite;
            ninjaVisual.gameObject.SetActive(selectedSkin == 0);
        }

        if (miniNinjaVisual != null)
        {
            miniNinjaVisual.gameObject.SetActive(selectedSkin == 1);
        }

        if (ninjaAnimator != null)
        {
            ninjaAnimator.enabled = false;
        }

        UpdateDirection();
    }

    void Update()
    {
        if (gameOverManager != null &&
            gameOverManager.IsGameOver)
        {
            return;
        }

        bool pressed = false;

        // Sterowanie dotykowe na telefonie
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            pressed = true;
        }

        // Sterowanie myszka w Unity
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            pressed = true;
        }

        if (pressed)
        {
            if (gameOverManager != null &&
                !gameOverManager.IsGameStarted)
            {
                gameOverManager.StartGame();
            }

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            if (selectedSkin == 0)
            {
                if (jumpRoutine != null)
                {
                    StopCoroutine(jumpRoutine);
                }

                jumpRoutine = StartCoroutine(
                    PlayJumpAnimation()
                );
            }
        }
    }

    IEnumerator PlayJumpAnimation()
    {
        if (ninjaAnimator == null)
        {
            yield break;
        }

        ninjaAnimator.enabled = true;
        ninjaAnimator.Play("NinjaJump", 0, 0f);

        yield return null;

        AnimatorStateInfo state =
            ninjaAnimator.GetCurrentAnimatorStateInfo(0);

        float duration = state.length;

        if (duration <= 0f)
        {
            duration = 0.5f;
        }

        yield return new WaitForSeconds(duration);

        ninjaAnimator.enabled = false;

        if (ninjaVisual != null && ninjaIdleSprite != null)
        {
            ninjaVisual.sprite = ninjaIdleSprite;
        }

        jumpRoutine = null;
    }

    void FixedUpdate()
    {
        if (gameOverManager != null &&
            (!gameOverManager.IsGameStarted ||
             gameOverManager.IsGameOver))
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );

        UpdateDirection();
    }

    void UpdateDirection()
    {
        if (ninjaVisual != null)
        {
            ninjaVisual.flipX = direction < 0;
        }

        if (miniNinjaVisual != null)
        {
            miniNinjaVisual.flipX = direction > 0;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameOverManager != null &&
            (!gameOverManager.IsGameStarted ||
             gameOverManager.IsGameOver))
        {
            return;
        }

        if (collision.gameObject.name == "RightWall")
        {
            direction = -1;

            FindFirstObjectByType<ScoreManager>().AddPoint();

            FindFirstObjectByType<ShurikenSpawner>()
                .RandomizeShurikens();
        }
        else if (collision.gameObject.name == "LeftWall")
        {
            direction = 1;

            FindFirstObjectByType<ScoreManager>().AddPoint();

            FindFirstObjectByType<ShurikenSpawner>()
                .RandomizeShurikens();
        }

        UpdateDirection();
    }
}