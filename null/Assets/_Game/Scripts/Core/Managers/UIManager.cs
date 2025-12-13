using UnityEngine;
using System;

public class UIManager : SingletonMonoBehaviour<UIManager>
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject interactPrompt;

    protected override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        GameEvents.OnPauseStateChanged += HandlePauseStateChanged;
        GameEvents.OnEnterCheeseArea += ShowInteractPrompt;
        GameEvents.OnCheeseInteracted += HideInteractPrompt;
        GameEvents.OnExitCheeseArea += HideInteractPrompt;
    }

    private void OnDisable()
    {
        GameEvents.OnPauseStateChanged -= HandlePauseStateChanged;
        GameEvents.OnEnterCheeseArea -= ShowInteractPrompt;
        GameEvents.OnCheeseInteracted -= HideInteractPrompt;
        GameEvents.OnExitCheeseArea -= HideInteractPrompt;
    }

    private void Start()
    {
        bool isPaused = GameManager.Instance != null && GameManager.Instance.IsPaused;
        SyncUI(isPaused);
        HideInteractPrompt(this, EventArgs.Empty);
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

    private void ShowInteractPrompt(object sender, EventArgs e)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(true);
        }
    }

    private void HideInteractPrompt(object sender, EventArgs e)
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }
}
