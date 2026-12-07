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
            Destroy(this);
        }
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void NextLevel()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName);
    }

    public void GoToMain()
    {
        SceneManager.LoadSceneAsync(0);
    }

    
}
