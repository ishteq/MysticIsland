using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Intro : MonoBehaviour
{
    [Header ("Intro")]
    [SerializeField] private GameObject intro;
    [SerializeField] private GameObject setting;
    [SerializeField] private GameObject faq;
    [SerializeField] private GameObject about;
    [SerializeField] private GameObject music;
    [SerializeField] private GameObject sound;

    private void Awake() {
        intro.SetActive(true);
        setting.SetActive(false);
        faq.SetActive(false);
        about.SetActive(false);
    }
    private void Update() {
        if(PlayerPrefs.GetInt("music") == 0) {
            music.transform.GetChild(0).gameObject.SetActive(true);
            music.transform.GetChild(1).gameObject.SetActive(false);
        }
        else if(PlayerPrefs.GetInt("music") == 1){
            music.transform.GetChild(1).gameObject.SetActive(true);
            music.transform.GetChild(0).gameObject.SetActive(false);
        }
        if(PlayerPrefs.GetInt("sfx") == 0) {
            sound.transform.GetChild(0).gameObject.SetActive(true);
            sound.transform.GetChild(1).gameObject.SetActive(false);
        }
        else if(PlayerPrefs.GetInt("sfx") == 1) {
            sound.transform.GetChild(1).gameObject.SetActive(true);
            sound.transform.GetChild(0).gameObject.SetActive(false);
        }
    }
    public void Play() {
        SceneManager.LoadScene(1);
    }
    public void Quit() {
        Application.Quit();
    }
    public void Setting() {
        setting.SetActive(true);
    }
    public void Music() {
        if (PlayerPrefs.GetInt("music") == 1) {
            PlayerPrefs.SetInt("music", 0);
        }
        else if(PlayerPrefs.GetInt("music") == 0) {
            PlayerPrefs.SetInt("music", 1);
        }
    }
    public void Sound() {
        if (PlayerPrefs.GetInt("sfx") == 1) {
            PlayerPrefs.SetInt("sfx", 0);
        }
        else if(PlayerPrefs.GetInt("sfx") == 0) {
            PlayerPrefs.SetInt("sfx", 1);
        }
    }
    public void Back() {
        setting.SetActive(false);
        faq.SetActive(false);
        about.SetActive(false);
    }
    public void Faq() {
        faq.SetActive(true);
    }
    public void About() {
        about.SetActive(true);
    }
}
