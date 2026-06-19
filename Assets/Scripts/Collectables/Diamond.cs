using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Diamond : MonoBehaviour
{
    private void Awake() {
        gameObject.SetActive(true);
    }
    private void OnTriggerEnter2D(Collider2D collider2D) {
        if(collider2D.tag == "Player") {
            gameObject.SetActive(false);
        }
    }
}
