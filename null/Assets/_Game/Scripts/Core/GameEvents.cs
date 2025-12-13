using System;
using UnityEngine;

/// <summary>
/// Central event hub for game-wide events.
/// Any script can raise or subscribe to these events.
/// </summary>
public static class GameEvents
{
    /// <summary>
    /// Clears all event subscriptions. Called automatically on domain reload.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearAllEvents()
    {
        OnGameStarted = null;
        OnGameRestarted = null;
        OnGameOver = null;
        OnPauseStateChanged = null;
        OnSaveRequested = null;
        OnLoadRequested = null;
        OnSaveDeleteRequested = null;
        OnEnterCheeseArea = null;
        OnCheeseInteracted = null;
        OnExitCheeseArea = null;
        OnLevelStarted = null;
        OnLevelCompleted = null;
        OnLevelFailed = null;
        OnPlayerDied = null;
        OnPlayerRespawned = null;
        OnVisionUpgraded = null;
        OnSniffUpgraded = null;
        OnHearUpgraded = null;
    }

    // Game Events
    public static event EventHandler OnGameStarted;
    public static event EventHandler OnGameRestarted;
    public static event EventHandler OnGameOver;
    public static event EventHandler<bool> OnPauseStateChanged;

    // Save/Load Events
    public static event EventHandler OnSaveRequested;
    public static event EventHandler OnLoadRequested;
    public static event EventHandler OnSaveDeleteRequested;

    // Cheese Events
    public static event EventHandler OnEnterCheeseArea;
    public static event EventHandler OnCheeseInteracted;
    public static event EventHandler OnExitCheeseArea;

    // Level Events
    public static event EventHandler OnLevelStarted;
    public static event EventHandler OnLevelCompleted;
    public static event EventHandler OnLevelFailed;

    // Player Events
    public static event EventHandler OnPlayerDied;
    public static event EventHandler OnPlayerRespawned;

    // Upgrade Events
    public static event EventHandler OnVisionUpgraded;
    public static event EventHandler OnSniffUpgraded;
    public static event EventHandler OnHearUpgraded;

    // Raise methods
    public static void RaiseGameStarted() => OnGameStarted?.Invoke(null, EventArgs.Empty);
    public static void RaiseGameRestarted() => OnGameRestarted?.Invoke(null, EventArgs.Empty);
    public static void RaiseGameOver() => OnGameOver?.Invoke(null, EventArgs.Empty);
    public static void RaisePauseStateChanged(bool isPaused) => OnPauseStateChanged?.Invoke(null, isPaused);

    public static void RaiseSaveRequested() => OnSaveRequested?.Invoke(null, EventArgs.Empty);
    public static void RaiseLoadRequested() => OnLoadRequested?.Invoke(null, EventArgs.Empty);
    public static void RaiseSaveDeleteRequested() => OnSaveDeleteRequested?.Invoke(null, EventArgs.Empty);
    
    public static void RaiseEnterCheeseArea() => OnEnterCheeseArea?.Invoke(null, EventArgs.Empty);
    public static void RaiseCheeseInteracted() => OnCheeseInteracted?.Invoke(null, EventArgs.Empty);
    public static void RaiseExitCheeseArea() => OnExitCheeseArea?.Invoke(null, EventArgs.Empty);

    public static void RaiseLevelStarted() => OnLevelStarted?.Invoke(null, EventArgs.Empty);
    public static void RaiseLevelCompleted() => OnLevelCompleted?.Invoke(null, EventArgs.Empty);
    public static void RaiseLevelFailed() => OnLevelFailed?.Invoke(null, EventArgs.Empty);

    public static void RaisePlayerDied() => OnPlayerDied?.Invoke(null, EventArgs.Empty);
    public static void RaisePlayerRespawned() => OnPlayerRespawned?.Invoke(null, EventArgs.Empty);

    public static void RaiseVisionUpgraded() => OnVisionUpgraded?.Invoke(null, EventArgs.Empty);
    public static void RaiseSniffUpgraded() => OnSniffUpgraded?.Invoke(null, EventArgs.Empty);
    public static void RaiseHearUpgraded() => OnHearUpgraded?.Invoke(null, EventArgs.Empty);
}