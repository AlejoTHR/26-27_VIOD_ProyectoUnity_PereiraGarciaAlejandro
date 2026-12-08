using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager_Scene : MonoBehaviour
{
    public static Manager_Scene Instance { get; private set; }
    private void Awake()
    {
        // SINGLETON SETTING
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else Instance = this;
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void GoToMain()
    {
        SceneManager.LoadScene(0);
    }

    
}
