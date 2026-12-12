using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PacManHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float invincibilityDuration = 2f;
    [SerializeField] private Vector3 spawnPoint;

    [Header("Power Pellet Settings")]
    [SerializeField] private float powerDuration = 7f;
    public bool IsPoweredUp { get; private set; } = false;

    [Header("Events")]
    public UnityEvent<int> OnLivesChanged;
    public UnityEvent OnPlayerHit;
    public UnityEvent OnGameOver;
    public UnityEvent<bool> OnPowerStateChanged; // Useful for turning ghosts blue

    private int currentLives;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Coroutine powerCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spawnPoint == Vector3.zero)
        {
            spawnPoint = transform.position;
        }
    }

    private void Start()
    {
        currentLives = maxLives;
        OnLivesChanged?.Invoke(currentLives);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Eating a Power Pellet
        if (collision.CompareTag("PowerPellet"))
        {
            ActivatePowerPellet();
            Destroy(collision.gameObject);
        }
        // Colliding with a Ghost
        else if (collision.CompareTag("Enemy"))
        {
            if (IsPoweredUp)
            {
                // Eat the ghost (replace with your ghost respawn/score logic)
                Debug.Log("Ate a ghost!");
                collision.gameObject.SetActive(false); 
            }
            else if (!isInvincible)
            {
                TakeDamage();
            }
        }
    }

    public void ActivatePowerPellet()
    {
        if (powerCoroutine != null)
        {
            StopCoroutine(powerCoroutine);
        }
        powerCoroutine = StartCoroutine(PowerPelletRoutine());
    }

    private IEnumerator PowerPelletRoutine()
    {
        IsPoweredUp = true;
        OnPowerStateChanged?.Invoke(true);

        yield return new WaitForSeconds(powerDuration);

        IsPoweredUp = false;
        OnPowerStateChanged?.Invoke(false);
    }

    public void TakeDamage()
    {
        if (isInvincible) return;

        currentLives--;
        OnLivesChanged?.Invoke(currentLives);
        OnPlayerHit?.Invoke();

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        transform.position = spawnPoint;
        StartCoroutine(InvincibilityRoutine());
    }

    private void Die()
    {
        OnGameOver?.Invoke();
        gameObject.SetActive(false);
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        float timer = 0f;

        while (timer < invincibilityDuration)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(0.15f);
            timer += 0.15f;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
        isInvincible = false;
    }

    public void AddLife()
    {
        if (currentLives < maxLives)
        {
            currentLives++;
            OnLivesChanged?.Invoke(currentLives);
        }
    }
}
