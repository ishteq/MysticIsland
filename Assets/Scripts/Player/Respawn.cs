using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    private Transform currentCheckpoint;
    private HealthMan healthMan;
    private UIManager uIManager;
    private Transform yMovement; //for fallzone death
    private bool once;
    private Stats stats;

    private void Awake() {
        healthMan = GetComponent<HealthMan>();
        uIManager = FindObjectOfType<UIManager>();
        yMovement = GetComponent<Transform>();
        stats = GetComponent<Stats>();
    }
    private void Update() {
        if(yMovement.position.y < -10f) {
            if(!once) {
                StartCoroutine(DieSlowly(3));
                once = true;
            }
        }
    }
    private IEnumerator DieSlowly(float _time) {
        healthMan.TakeDamage(3);
        yield return new WaitForSeconds(_time);
        gameObject.SetActive(false);
    }
    private void CheckRespawn() {
        if(currentCheckpoint == null) {
            uIManager.GameOver();
            return;
        }
        transform.position = currentCheckpoint.position;
        healthMan.Respawn();
    }
    private void OnTriggerEnter2D (Collider2D collider2D) {
        if(collider2D.tag == "Checkpoint") {
            currentCheckpoint = collider2D.transform;
            collider2D.GetComponent<Collider2D>().enabled = false;
            collider2D.GetComponent<Animator>().SetTrigger("Out");
        }
        if(collider2D.tag == "Finish") {
            uIManager.GameWin();
            stats.Pass();

        }
    }
}
