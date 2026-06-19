using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private AudioClip impact;
    [SerializeField] private AudioClip arrow;
    private float direction;
    private bool hit;
    private BoxCollider2D boxCollider2D;
    private float lifeTime;
    private float movementSpeed;

    private void Awake() {
        boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void Update() {
        if(hit) {
            return;
        }
        movementSpeed = speed * Time.deltaTime * direction;
        transform.Translate(movementSpeed, 0 , 0);
        lifeTime += Time.deltaTime;
        if(lifeTime > 5) {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider2D) {
        if(collider2D.tag == "Enemy" || collider2D.tag == "Wall" || collider2D.tag == "Ground" || collider2D.tag == "Skeleton") {
            SoundManager.instance.PlaySound(impact);
            hit = true;
            boxCollider2D.enabled = false;
            if(collider2D.tag == "Skeleton") {
                collider2D.GetComponent<EnemyHealth>().TakeDamage(1);
                StartCoroutine(ArrowDisable(1));
                return;
            }
            if(collider2D.tag == "Enemy") {
                StartCoroutine(ArrowDisable(0));
            }
            StartCoroutine(ArrowDisable(3));
        }
    }

    public void SetDirection(float _direction) {
        SoundManager.instance.PlaySound(arrow);
        lifeTime = 0;
        direction = _direction;
        gameObject.SetActive(true);
        hit = false;
        boxCollider2D.enabled = true;

        float localScaleX = transform.localScale.x;
        if(Mathf.Sign(localScaleX) != _direction) {
            localScaleX = -localScaleX;
        }
        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
    }
    private IEnumerator ArrowDisable(float _time) {
        yield return new WaitForSeconds(_time);
        gameObject.SetActive(false);
    }
}
