using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Levels : MonoBehaviour
{
   [Header ("Level")]
   [SerializeField] private GameObject levelMenu;
   [SerializeField] private GameObject[] levels;
   [SerializeField] private Button[] buttons;
   private int LevelUnlocked;
   private void Awake() {
      levelMenu.SetActive(true);
      //PlayerPrefs.SetInt("levelsUnlocked", 1);
      //PlayerPrefs.SetInt("final",0);
   }
   private void Start() {
      LevelUnlocked = PlayerPrefs.GetInt("levelsUnlocked", 1);
      if(LevelUnlocked == 4) {
         LevelUnlocked = 3;
      }
      for(int i = 0 ; i < buttons.Length ; i++) {
         buttons[i].interactable = false;
      }
      for(int i = 0 ; i < LevelUnlocked ; i++) {
         buttons[i].interactable = true;
      }
   }
   private void Update() {
      for(int i = 0 ; i < buttons.Length ; i++) {
         if(buttons[i].interactable) {
            levels[i].transform.GetChild(1).gameObject.SetActive(false);
            levels[i].transform.GetChild(0).gameObject.SetActive(true);
         }
         else {
            levels[i].transform.GetChild(1).gameObject.SetActive(true);
            levels[i].transform.GetChild(0).gameObject.SetActive(false);
         }
      }
      for (int i = 0; i < PlayerPrefs.GetInt("levelsUnlocked") - 1 ; i++)
      {
         levels[i].transform.GetChild(2).gameObject.SetActive(true);
      }
      if(PlayerPrefs.GetInt("final") == 1) {
         levels[2].transform.GetChild(2).gameObject.SetActive(true);
      }
      else {
         levels[2].transform.GetChild(2).gameObject.SetActive(false);
      }
   }
   public void Level1() {
    SceneManager.LoadScene(2);
   }
   public void Level2() {
      SceneManager.LoadScene(3);
   }
   public void Level3() {
      SceneManager.LoadScene(4);
   }
   public void Back() {
    SceneManager.LoadScene(0);
   }
}
