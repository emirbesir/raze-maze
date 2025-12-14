using UnityEngine;

public class ENDGAME : MonoBehaviour
{
    [SerializeField] private AudioClip endGameSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlaySFX(endGameSound);
            GameSceneManager.Instance.LoadNextScene();
        }
    }
}
