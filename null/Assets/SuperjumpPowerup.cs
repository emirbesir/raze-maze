using System.Collections;
using Unity.Profiling;
using UnityEngine;

public class SuperjumpPowerup : MonoBehaviour
{
    [SerializeField] private float superjumpForce = 20f;
    [SerializeField] private float powerupDuration = 10f;
    [SerializeField] private AudioClip powerupSound;

    private bool playerInRange = false;

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void Interact()
    {
        GameEvents.RaiseCheeseInteracted();
        if (TryGetComponent<PlayerMovement>(out PlayerMovement playerJump))
        {
            StartCoroutine(ApplySuperjumpPowerup(playerJump));
            AudioManager.Instance.PlaySFX(powerupSound);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            GameEvents.RaiseEnterCheeseArea();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;  
            GameEvents.RaiseExitCheeseArea();
        }
    }

    private IEnumerator ApplySuperjumpPowerup(PlayerMovement playerJump)
    {
        // Store original jump height
        float originalJumpHeight = playerJump.JumpHeight;

        // Apply superjump
        playerJump.SetJumpHeight(superjumpForce);

        // Wait for duration
        yield return new WaitForSeconds(powerupDuration);

        // Revert to original jump height
        playerJump.SetJumpHeight(originalJumpHeight);
    }
}