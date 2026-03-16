using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NextSceneButton : MonoBehaviour
{
    public Button yourButton;
    public string nextSceneName = "NextScene"; // Имя следующей сцены

    void Start()
    {
        if (yourButton == null)
            yourButton = GetComponent<Button>();

        yourButton.onClick.AddListener(LoadNextScene);
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}