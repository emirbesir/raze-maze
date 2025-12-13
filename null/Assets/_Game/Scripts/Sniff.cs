using UnityEngine;
using System.Collections;

public class Sniff : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject sniffWispPrefab;
    [SerializeField] private AudioClip sniffSound;
    [SerializeField] private KeyCode sniffKey = KeyCode.Q;

    [Header("Sniff Timing")]
    [SerializeField] private float sniffDuration = 1f;
    [SerializeField] private float sniffCooldown = 2f;

    [Header("Wisp Settings")]
    [SerializeField] private float wispSpeed = 10f;
    [SerializeField] private float wispLifeTime = 5f;
    [SerializeField] private float wispSpawnDistance = 1f;

    private Transform spawnPoint;
    private bool isSniffing;
    private float cooldownTimer;
    private PlayerMovement playerMovement;

    public bool IsSniffing => isSniffing;

    private void Start()
    {
        Camera mainCamera = InputUtils.MainCamera;
        if (mainCamera != null)
        {
            spawnPoint = mainCamera.transform;
        }
        else
        {
            Debug.LogError("[AutoSniff] MainCamera not found! AutoSniff will be disabled.");
            enabled = false;
            return;
        }

        playerMovement = GetComponent<PlayerMovement>();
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

        // Play sniff sound
        if (sniffSound != null)
        {
            AudioManager.Instance?.PlaySFX(sniffSound);
        }

        // Wait for sniff duration (player stays still)
        yield return new WaitForSeconds(sniffDuration);

        // Spawn wisp in look direction
        SpawnWisp();

        // Re-enable movement
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        isSniffing = false;
        cooldownTimer = sniffCooldown;
    }

    private void SpawnWisp()
    {
        if (sniffWispPrefab == null)
        {
            Debug.LogWarning("[AutoSniff] Sniff wisp prefab is not assigned!");
            return;
        }

        GameObject target = FindTargetCheese();

        if (target != null)
        {
            // Spawn wisp slightly in front of camera in look direction
            Vector3 spawnPos = spawnPoint.position + spawnPoint.forward * wispSpawnDistance;
            GameObject wispObj = Instantiate(sniffWispPrefab, spawnPos, Quaternion.identity);

            SmellWisp wispScript = wispObj.GetComponent<SmellWisp>();
            if (wispScript != null)
            {
                wispScript.Initialize(target.transform.position, wispSpeed, wispLifeTime);
            }
        }
    }

    private GameObject FindTargetCheese()
    {
        GameObject[] cheeses = GameObject.FindGameObjectsWithTag("Cheese");
        GameObject target = null;
        int highestWeight = int.MinValue;

        foreach (var cheese in cheeses)
        {
            Cheese cheeseScript = cheese.GetComponent<Cheese>();
            if (cheeseScript != null)
            {
                if (cheeseScript.Weight > highestWeight)
                {
                    highestWeight = cheeseScript.Weight;
                    target = cheese;
                }
            }
        }
        return target;
    }
}