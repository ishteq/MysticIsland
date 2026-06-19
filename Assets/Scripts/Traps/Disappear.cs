using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Disappear : MonoBehaviour
{
    [SerializeField] private float disTime;
    private void Awake() {
        gameObject.SetActive(true);
    }
    private void OnTriggerEnter2D(Collider2D collider2D) {
        StartCoroutine(Deactive());
    }
    private IEnumerator Deactive() {
        yield return new WaitForSeconds(disTime);
        gameObject.SetActive(false);
    }
}
