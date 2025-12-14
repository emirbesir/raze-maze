using TMPro;
using UnityEngine;

public class DialogueTriggerZone : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePrompt;
    [SerializeField] private TMP_Text dialogueTextUI;
    [SerializeField] private string dialogeText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            dialoguePrompt.SetActive(true);
            dialogueTextUI.text = dialogeText;
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameObject.SetActive(false);
            dialoguePrompt.SetActive(false);
        }
    }
}
