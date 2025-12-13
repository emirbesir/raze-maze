using System.Collections;
using UnityEngine;

public class Cheese : MonoBehaviour
{
    [Header("Priority")]
    [SerializeField] private int weight = 1;
    
    [Header("Cheese Type")]
    [SerializeField] private bool isSpoiledCheese = false;
    [SerializeField] private bool isLevelEndCheese = false;

    public int Weight => weight;
    public bool IsSpoiledCheese => isSpoiledCheese;
    public bool IsLevelEndCheese => isLevelEndCheese;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameEvents.RaiseEnterCheeseArea();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                GameEvents.RaiseCheeseInteracted();
                

                if (isLevelEndCheese)
                {
                    GameEvents.RaiseLevelCompleted();
                }
                
                gameObject.SetActive(false);
                Destroy(gameObject, 2f);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameEvents.RaiseExitCheeseArea();
        }
    }
}