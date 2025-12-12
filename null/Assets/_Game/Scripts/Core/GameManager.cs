using System;
using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public static event EventHandler<bool> OnPauseStateChanged;

    public bool IsPaused { get; private set; }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        OnPauseStateChanged?.Invoke(this, true);
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        OnPauseStateChanged?.Invoke(this, false);
    }

    public void TogglePause()
    {
        if (IsPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }
}
