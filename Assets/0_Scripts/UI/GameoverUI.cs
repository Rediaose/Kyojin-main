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
            gameOverPanel.SetActive(false);
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }
        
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
        
        private void GoToMainMenu()
        {
            SceneManager.LoadScene("Scenes/Start");
        }

        private void Update()
        {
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