using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // 给 Inspector 拖拽目标场景名字，或者直接写死
    public string sceneName;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
    
    public void Quit()
    {
        Application.Quit();
    }
}