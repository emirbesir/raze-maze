using System.Collections;
using UnityEngine;

public class Cheese : MonoBehaviour
{
    [Header("Priority")]
    [SerializeField] private int weight = 1;
    
    [Header("Cheese Type")]
    [SerializeField] private bool isSpoiledCheese = false;
    [SerializeField] private bool isLevelEndCheese = false;

    [Header("Interaction")]
    [SerializeField] private AudioClip interactSound;

    private bool playerInRange = false;

    public int Weight => weight;
    public bool IsSpoiledCheese => isSpoiledCheese;
    public bool IsLevelEndCheese => isLevelEndCheese;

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

        AudioManager.Instance.PlaySFX(interactSound);

        if (isLevelEndCheese)
        {
            GameEvents.RaiseLevelCompleted();
        }

        playerInRange = false;
        gameObject.SetActive(false);
        Destroy(gameObject, 2f);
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
}