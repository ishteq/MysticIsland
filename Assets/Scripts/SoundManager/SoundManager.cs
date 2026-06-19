using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance{get; private set;}
    private AudioSource source;
    private AudioSource bg;
    private void Awake() {
        source = GetComponent<AudioSource>();
        bg = transform.GetChild(0).GetComponent<AudioSource>();
        if(instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if(instance != null && instance != this) {
            Destroy(gameObject);
        }
    }
    private void Start() {
        PlayerPrefs.GetInt("music",0);
        PlayerPrefs.GetInt("sfx",0);
        PlayerPrefs.GetInt("final",0);
    }
    private void Update() {
        if(SceneManager.GetActiveScene().buildIndex != 0) {
            bg.Pause();
        }
        else {
            bg.UnPause();
        }
        if(PlayerPrefs.GetInt("music") == 0) {
            bg.volume = 1;
        }
        else {
            bg.volume = 0;
        }
    }
    public void PlaySound(AudioClip audio) {
        if(PlayerPrefs.GetInt("sfx") == 0) {
            source.PlayOneShot(audio);
        }
    }
}
