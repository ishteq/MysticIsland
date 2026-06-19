using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Misson : MonoBehaviour
{
    [SerializeField] private float displayTime;
    private void Awake() {
        gameObject.SetActive(true);
    }
    private void Start() {
        StartCoroutine(ClearScreen());
    }

    private IEnumerator ClearScreen() {
        yield return new WaitForSeconds(displayTime);
        gameObject.SetActive(false);
    }
}
