using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FireTrap : MonoBehaviour
{
    [SerializeField] private float damage;
    [Header("FireTrap Timer")]
    [SerializeField] private float activationDelay;
    [SerializeField] private float activationTime;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private bool trigger;
    private bool active;
    private HealthMan player;
    private void Awake() {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D collider2D) {
        if(collider2D.tag == "Player") {
            player = collider2D.GetComponent<HealthMan>();
            if(!trigger) {
                StartCoroutine(ActivateFireTraps());
            }
            if(active) {
                player.TakeDamage(damage);
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collider) {
        player = null;
    }
    private IEnumerator ActivateFireTraps() {
        trigger = true;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(activationDelay);
        spriteRenderer.color = Color.white;
        active = true;
        animator.SetBool("Activated", active);
        if(player != null) {
            player.TakeDamage(damage);
        }
        yield return new WaitForSeconds(activationTime);
        active = false;
        trigger = false;
        animator.SetBool("Activated", active);
    }
}
