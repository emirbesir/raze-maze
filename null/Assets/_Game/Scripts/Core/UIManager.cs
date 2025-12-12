using UnityEngine;

public class UIManager : SingletonMonoBehaviour<UIManager>
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject hud;

    protected override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        GameManager.OnPauseStateChanged += HandlePauseStateChanged;
    }

    private void OnDisable()
    {
        GameManager.OnPauseStateChanged -= HandlePauseStateChanged;
    }

    private void Start()
    {
        SyncUI(GameManager.Instance != null && GameManager.Instance.IsPaused);
    }

    private void HandlePauseStateChanged(object sender, bool isPaused)
    {
        SyncUI(isPaused);
    }

    private void SyncUI(bool isPaused)
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(isPaused);
        }

        if (hud != null)
        {
            hud.SetActive(!isPaused);
        }
    }
}
