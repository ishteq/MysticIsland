using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth;
    [Header("iFrames")]
    [SerializeField] private float immuneDuration;
    [SerializeField] private int numberOfFlash;
    [SerializeField] private SpriteRenderer[] spriteRenderer;

    public float currentHealth {get; private set; }
    private Animator animator;
    public bool dead {get; private set;}
    [SerializeField] private AudioClip hurt;
    [SerializeField] private AudioClip die;
    private void Awake() {
        currentHealth = startingHealth;
        animator = GetComponent<Animator>();
        Physics2D.IgnoreLayerCollision(9, 10, false);
    }

    public void TakeDamage(float _damage) {
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);
        if(currentHealth > 0) {
            SoundManager.instance.PlaySound(hurt);
            animator.SetTrigger("Hurt");
            StartCoroutine(Immune());
        }
        else{
            if(!dead) {
                SoundManager.instance.PlaySound(die);
                animator.SetTrigger("Die");
                dead = true;
            }
        }
    }
    private IEnumerator Immune() {
        Physics2D.IgnoreLayerCollision(9, 10, true);

        for (int i = 0; i < numberOfFlash; i++) {
            for( int j = 0 ; j < spriteRenderer.Length ; j++) {
                spriteRenderer[j].color = new Color(1, 0, 0, 0.5f);
            }
            yield return new WaitForSeconds(immuneDuration / (numberOfFlash * 2));
            for( int j = 0 ; j < spriteRenderer.Length ; j++) {
                spriteRenderer[j].color = Color.white;
            }
            yield return new WaitForSeconds(immuneDuration / (numberOfFlash * 2));
        }
        Physics2D.IgnoreLayerCollision(9, 10, false);
    }
}
