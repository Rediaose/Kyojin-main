using System;
using _0_Scripts.BaseClass;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _0_Scripts.UI
{
    public class GameOverUI : SingletonMono<GameOverUI>
    {
        public GameObject gameOverPanel; // 游戏结束面板
        public TextMeshProUGUI gameOverText; // 游戏结束文本
        public Button mainMenuButton; // 返回主界面按钮
        public Image gameOverColor;
        public GameObject cliker;

        private void Start()
        {
            // 初始化时隐藏UI
            gameOverPanel.SetActive(false);

            // 给按钮添加点击事件
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }

        // 游戏结束时调用
        public void ShowGameOver(bool isVictory)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
            cliker.SetActive(false);
            gameOverText.text = isVictory ? "游戏通关" : "游戏失败";
            gameOverColor.color = isVictory ? new Color(0.42f, 0.49f, 1, 0.39f) : new Color(1, 0.42f, 0.42f, 0.39f);
        }

        public void ShowPause()
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
            cliker.SetActive(false);

            gameOverText.text = "游戏暂停";
            gameOverColor.color = new Color(0.42f, 0.49f, 1, 0.39f);
        }

        public void StopShowPause()
        {
            gameOverPanel.SetActive(false);
            Time.timeScale = 1;
            cliker.SetActive(true);
        }

        // 返回主界面
        private void GoToMainMenu()
        {
            // 假设主界面的Scene名称为"MainMenu"
            SceneManager.LoadScene("Scenes/Start");
        }

        private void Update()
        {
            // 检测是否按下Esc键来显示游戏结束界面
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (gameOverPanel.activeSelf)
                {
                    StopShowPause();
                }
                else
                {
                    ShowPause();
                }
            }
        }
    }
}