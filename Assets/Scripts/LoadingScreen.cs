using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    [Header("Sozlamalar")]
    public string nextSceneName = "TerrainDemoScene";
    public float displayTime = 3f; // Rasm necha soniya ko'rinsin

    void Start()
    {
        StartCoroutine(LoadScene());
    }

    IEnumerator LoadScene()
    {
        // Rasmni displayTime soniya ko'rsatamiz
        yield return new WaitForSeconds(displayTime);

        // Sahnani yuklaymiz
        AsyncOperation operation = SceneManager.LoadSceneAsync(nextSceneName);

        // Sahna to'liq yuklanguncha kutamiz
        while (!operation.isDone)
            yield return null;
    }
}
