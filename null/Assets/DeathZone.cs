using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [SerializeField] private AudioClip deathSound;
    private GameObject gameOverScreen;

    private void Start()
    {
        gameOverScreen = GameObject.FindGameObjectWithTag("DeathMenu");
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlaySFX(deathSound);
            gameOverScreen.SetActive(true);
            GameManager.Instance.PauseGame();
        }
    }
}
