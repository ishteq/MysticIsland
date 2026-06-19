using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HealthCollectables : MonoBehaviour
{
   [SerializeField] private float healthRestore;
   private void OnTriggerEnter2D(Collider2D collider2D) {
    if(collider2D.tag == "Player") {
        collider2D.GetComponent<HealthMan>().AddHealth(healthRestore);
        gameObject.SetActive(false);
    }
   }

}
