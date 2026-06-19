using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
public class HealthMan : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth;
    [SerializeField] private AudioClip life;
    [SerializeField] private AudioClip hurt;
    [SerializeField] private AudioClip die;
    [Header("iFrames")]
    [SerializeField] private float immuneDuration;
    [SerializeField] private int numberOfFlash;
    [SerializeField] private SpriteRenderer[] spriteRenderer;

    [Header("Components")]
    [SerializeField] private Behaviour[] components;
    public float currentHealth {get; private set; }
    private Animator animator;
    public bool dead {get; private set;}
    private new Rigidbody2D rigidbody2D;
    private void Awake() {
        currentHealth = startingHealth;
        animator = GetComponent<Animator>();
        rigidbody2D = GetComponent<Rigidbody2D>();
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
                foreach (Behaviour component in components) {
                    component.enabled = false;
                }
                SoundManager.instance.PlaySound(die);
                animator.SetBool("IsJumping", false);
                animator.SetTrigger("Die");
                rigidbody2D.constraints = RigidbodyConstraints2D.FreezePositionX;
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
    public void Respawn() {
        dead = false;
        AddHealth(startingHealth);
        animator.ResetTrigger("Die");
        animator.Play("Idle");
        foreach (Behaviour component in components) {
                    component.enabled = true;
        }
        rigidbody2D.constraints = RigidbodyConstraints2D.None;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
    public void AddHealth(float _value) {
        SoundManager.instance.PlaySound(life);
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }
}
