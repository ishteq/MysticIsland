using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class UIManager : MonoBehaviour
{  [Header ("GameOver")]
   [SerializeField] private GameObject gameOverScreen;
   [Header("Pause")]
   [SerializeField] private GameObject pauseScreen;
   [Header("Win")]
   [SerializeField] private GameObject winScreen;
   [SerializeField] private GameObject controller;
   [Header("Diamonds")]
   [SerializeField] private TextMeshProUGUI textMeshPro;
   [SerializeField] private Stats stats;
   private void Awake() {
      gameOverScreen.SetActive(false);
      pauseScreen.SetActive(false);
      controller.SetActive(true);
      winScreen.SetActive(false);
   }
    private void Update() {
      if(!pauseScreen.activeInHierarchy) {
         Time.timeScale = 1;
      }
      if(pauseScreen.activeInHierarchy || winScreen.activeInHierarchy || gameOverScreen.activeInHierarchy) {
         controller.SetActive(false);
      }
      else {
         controller.SetActive(true);
      }
      textMeshPro.text = $"{stats.NoOfDiamonds()}";
   }
   #region  Game Over
   public void GameOver() {
    gameOverScreen.SetActive(true);
   }
   public void GameWin() {
    winScreen.SetActive(true);
   }
   public void Restart() {
      SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
   }
   public void MainMenu() {
      SceneManager.LoadScene(1);
   }
   public void Quit() {
      Application.Quit();
   }
   public void Level2() {
      SceneManager.LoadScene(3);
   }
   public void Level3() {
      SceneManager.LoadScene(4);
   }
   #endregion
   #region Pause
   public void PauseMenu(bool _status) {
      pauseScreen.SetActive(_status);
      if(_status) {
         Time.timeScale = 0;
         controller.SetActive(false);
      }
      else {
         Time.timeScale = 1;
      }
   }

   #endregion
}
