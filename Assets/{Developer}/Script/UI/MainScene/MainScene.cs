using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
public class MainScene : MonoBehaviour
{
     public void OnSinglePlayerClick()
    {
        LoadWithLoadingScene(2); 
    }

    public void OnMultiplayerClick()
    {
        LoadWithLoadingScene(3); 
    }

    void LoadWithLoadingScene(int targetSceneIndex)
    {
        PlayerPrefs.SetInt("TargetScene", targetSceneIndex);
        SceneManager.LoadSceneAsync(0); // Load Loading Scene
    }

    public void OnExitClick()
    {
        Application.Quit();
    }
}
