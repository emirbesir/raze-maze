using UnityEngine;
using System.Collections;

public class Sniff : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private AudioClip sniffSound;
    [SerializeField] private KeyCode sniffKey = KeyCode.Q;

    [Header("References")]
    [SerializeField] private RatVisionRealistic visionEffect;

    [Header("Sniff Timing")]
    [SerializeField] private float sniffDuration = 1f;
    [SerializeField] private float sniffCooldown = 2f;

    private bool isSniffing;
    private float cooldownTimer;
    private PlayerMovement playerMovement;

    public bool IsSniffing => isSniffing;

    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        
        // Auto-find vision effect if not assigned
        if (visionEffect == null)
        {
            visionEffect = Camera.main?.GetComponent<RatVisionRealistic>();
        }
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(sniffKey) && !isSniffing && cooldownTimer <= 0f)
        {
            StartCoroutine(PerformSniffCoroutine());
        }
    }

    private IEnumerator PerformSniffCoroutine()
    {
        isSniffing = true;

        // Stop player movement
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }

        // TRIGGER VISUAL PULSE (the echolocation wave)
        if (visionEffect != null)
        {
            visionEffect.TriggerPulse();
        }

        // Play sniff sound
        if (sniffSound != null)
        {
            AudioManager.Instance?.PlaySFX(sniffSound);
        }

        // Wait for sniff duration (player stays still)
        yield return new WaitForSeconds(sniffDuration);

        // Re-enable movement
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        isSniffing = false;
        cooldownTimer = sniffCooldown;
    }
}