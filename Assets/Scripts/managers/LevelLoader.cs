using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour // 1. Must be public
{
    // 2. Must be "public", must be "void", and must have exactly ONE parameter (or zero)
    public void LoadLevel(string sceneName) 
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}