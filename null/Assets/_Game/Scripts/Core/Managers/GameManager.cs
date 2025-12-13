using System;
using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public bool IsPaused { get; private set; }
    
    private void Start()
    {
        IsPaused = false;
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        GameEvents.RaisePauseStateChanged(true);
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        GameEvents.RaisePauseStateChanged(false);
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
