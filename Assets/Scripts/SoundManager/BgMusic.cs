using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BgMusic : MonoBehaviour
{
   private AudioSource bg;
   [SerializeField] private float intensity;
   private void Awake() {
    bg = GetComponent<AudioSource>();
   }
   private void Update() {
    if(PlayerPrefs.GetInt("music") == 1) {
            bg.volume = 0;
        }
        else {
            bg.volume = intensity;
        }
   }
}
