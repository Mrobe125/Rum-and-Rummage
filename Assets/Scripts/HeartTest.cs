using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HeartTest : MonoBehaviour
{
    public Image[] hearts;
    public Image redFlash;
    public GameOver gameOverManager;

    public int health = 3;
    public float flashDuration = 0.2f;
    public float invulnerabilityDuration = 0.5f;

    private bool dead = false;
    private float nextDamageTime;
    private Coroutine flashCoroutine;

    public bool IsDead => dead;

    void Start()
    {
        if (hearts != null && hearts.Length > 0)
            health = hearts.Length;

        if (redFlash != null)
        {
            Color color = redFlash.color;
            color.a = 0f;
            redFlash.color = color;
        }
    }

    void Update()
    {
        if (dead) return;

        // Keep "H" key for quick manual testing
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int amount)
    {
        if (dead || Time.time < nextDamageTime)
            return;

        int damage = Mathf.Max(1, amount);
        health = Mathf.Max(health - damage, 0);
        nextDamageTime = Time.time + invulnerabilityDuration;

        UpdateHeartsUI();

        if (redFlash != null)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(FlashRed());
        }

        if (health <= 0)
        {
            Die();
        }
    }

    private void UpdateHeartsUI()
    {
        if (hearts == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
                hearts[i].gameObject.SetActive(i < health);
        }
    }

    IEnumerator FlashRed()
    {
        redFlash.gameObject.SetActive(true);

        Color color = redFlash.color;
        color.a = 0.5f;
        redFlash.color = color;

        yield return new WaitForSeconds(flashDuration);

        color.a = 0f;
        redFlash.color = color;
        flashCoroutine = null;
    }

    void Die()
    {
        dead = true;

        // Stop movement
        PlayerController playerController = GetComponent<PlayerController>();
        if (playerController != null)
            playerController.enabled = false;

        CharacterController characterController = GetComponent<CharacterController>();
        if (characterController != null)
            characterController.enabled = false;

        // Stop combat and grappling
        PlayerCombat playerCombat = GetComponentInChildren<PlayerCombat>();
        if (playerCombat != null)
            playerCombat.enabled = false;

        EquipmentSwap equipmentSwap = GetComponentInChildren<EquipmentSwap>();
        if (equipmentSwap != null)
            equipmentSwap.enabled = false;

        HookThrow hookThrow = GetComponentInChildren<HookThrow>();
        if (hookThrow != null)
            hookThrow.enabled = false;

        if (gameOverManager != null)
            gameOverManager.ShowGameOver();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}