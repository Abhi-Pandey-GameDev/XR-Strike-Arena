using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LoadingSceneController : MonoBehaviour
{
    public Slider progressBar;

    void Start()
    {
        int targetScene = PlayerPrefs.GetInt("TargetScene");
        StartCoroutine(LoadSceneAsync(targetScene));
    }

    IEnumerator LoadSceneAsync(int sceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            progressBar.value = operation.progress;
            yield return null;
        }

        // Smooth fill to 100%
        progressBar.value = 1f;
        yield return new WaitForSeconds(0.2f);

        operation.allowSceneActivation = true;
    }
}
