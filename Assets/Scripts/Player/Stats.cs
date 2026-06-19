using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Stats : MonoBehaviour
{
    [SerializeField] private AudioClip life;
    private int diamond;
    private void OnTriggerEnter2D(Collider2D collider2D) {
        if(collider2D.tag == "Diamond") {
            SoundManager.instance.PlaySound(life);
            diamond++;
        }
    }
    public int NoOfDiamonds() {
        return diamond;
    }
    public void Pass() {
        int currentLevel = SceneManager.GetActiveScene().buildIndex - 1;
        if(currentLevel >= PlayerPrefs.GetInt("levelsUnlocked")) {
            PlayerPrefs.SetInt("levelsUnlocked",currentLevel + 1);
        }
        if(SceneManager.GetActiveScene().buildIndex == 4) {
            PlayerPrefs.SetInt("final",1);
        }
    }
}
