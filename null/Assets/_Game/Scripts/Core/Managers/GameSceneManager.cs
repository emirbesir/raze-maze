using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : SingletonMonoBehaviour<GameSceneManager>
{
    private const int MAIN_MENU_SCENE_INDEX = 0;

    public int CurrentLevelIndex { get; private set; }

    protected override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        GameEvents.OnLevelCompleted += HandleLevelCompleted;
    }

    private void OnDisable()
    {
        GameEvents.OnLevelCompleted -= HandleLevelCompleted;
    }

    private void HandleLevelCompleted(object sender, System.EventArgs e)
    {
        LoadNextScene();
    }

    public void ReloadCurrentScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings) return;

        // Save progress when advancing to next level
        //SaveProgress(nextSceneIndex);
        SceneManager.LoadScene(nextSceneIndex);
    }

    public void LoadScene(int sceneIndex)
    {
        if (sceneIndex < 0 || sceneIndex >= SceneManager.sceneCountInBuildSettings) return;
        
        SceneManager.LoadScene(sceneIndex);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(MAIN_MENU_SCENE_INDEX);
    }

    public void ContinueGame()
    {
        // LoadProgress();
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        // Only load if we're not already on the target level
        if (CurrentLevelIndex > 0 && CurrentLevelIndex < SceneManager.sceneCountInBuildSettings && CurrentLevelIndex != currentSceneIndex)
        {
            SceneManager.LoadScene(CurrentLevelIndex);
        }
    }

    // private void SaveProgress(int levelIndex)
    // {
    //     if (SaveManager.Instance == null)
    //     {
    //         CurrentLevelIndex = levelIndex;
    //         return;
    //     }

    //     SaveData data = SaveManager.Instance.Load();
    //     // Only save if it's a new highest level
    //     if (levelIndex > data.levelIndex)
    //     {
    //         data.levelIndex = levelIndex;
    //         SaveManager.Instance.Save(data);
    //     }
    //     CurrentLevelIndex = levelIndex;
    // }

    // private void LoadProgress()
    // {
    //     if (SaveManager.Instance == null)
    //     {
    //         CurrentLevelIndex = 0;
    //         return;
    //     }

    //     SaveData data = SaveManager.Instance.Load();
    //     CurrentLevelIndex = data.levelIndex;
    // }

    // public void ResetProgress()
    // {
    //     CurrentLevelIndex = 0;

    //     if (SaveManager.Instance == null) return;
        
    //     SaveData data = SaveManager.Instance.Load();
    //     data.levelIndex = 0;
    //     SaveManager.Instance.Save(data);
    // }

    public void QuitGame()
    {
        Application.Quit();
    }
}
