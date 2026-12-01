using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private string mainMenuScene = "Main Menu Scene"; 
    [SerializeField] private MonoBehaviour[] disableOnGameOver;
    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Debug.Log("Game Over panel is triggered.");

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

    FreezePlayerControl();

    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

void FreezePlayerControl()
{
    foreach (var pi in FindObjectsByType<UnityEngine.InputSystem.PlayerInput>())
        pi.enabled = false;

    foreach (var script in FindObjectsByType<MonoBehaviour>())
    {
        if (script == this) continue;

        string n = script.GetType().Name.ToLower();
        if (n.Contains("cam") || n.Contains("look") || n.Contains("move") ||
            n.Contains("player") || n.Contains("rotate"))
        {
            script.enabled = false;
        }
    }
}
    // Keep  cursor free even if something tries to re-lock it
    void LateUpdate()
    {
        if (!IsGameOver) return;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void Quit()
    {
        Time.timeScale = 1f;

    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stops Play mode in the editor
    #else
        Application.Quit(); // closes the built game
    #endif
    }

}