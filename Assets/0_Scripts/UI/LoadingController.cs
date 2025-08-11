using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LoadingController : MonoBehaviour
{
    [Header("UI")] public Slider progressBar;
    public TextMeshProUGUI progressText;
    public bool doManualGC = true;


    private void Start()
    {
        StartCoroutine(LoadPipeline());
    }

    private IEnumerator LoadPipeline()
    {
        Time.timeScale = 1;
        SetProgress(0f, "准备中...");

        SetProgress(0.05f, "清理未使用资源...");
        yield return Resources.UnloadUnusedAssets();

        if (doManualGC)
        {
            SetProgress(0.10f, "回收托管内存...");
            System.GC.Collect();
            yield return null; // 让一帧过去
        }

        string target = "Main";
        SetProgress(0.20f, $"加载场景 {target} ...");
        var op = SceneManager.LoadSceneAsync(target, LoadSceneMode.Single);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            float p = Mathf.Lerp(0.2f, 0.9f, op.progress / 0.9f);
            SetProgress(p, $"加载资源 {(int)(p * 100)}%");
            yield return null;
        }

        SetProgress(0.95f, "准备进入游戏...");
        yield return null;

        SetProgress(1f, "请按任意键继续...");
        yield return null;
        
        // 等待任意键按下
        while (!Input.anyKeyDown)
        {
            yield return null; // 继续等待按键
        }
        op.allowSceneActivation = true;
    }

    private void SetProgress(float value, string text)
    {
        if (progressBar) progressBar.value = value;
        if (progressText) progressText.text = text;
    }
}