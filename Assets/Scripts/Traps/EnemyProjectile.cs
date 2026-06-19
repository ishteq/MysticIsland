using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed;
    private float direction;
    private bool hit;
    private BoxCollider2D boxCollider2D;
    private float lifeTime;
    private float movementSpeed;
    private Transform transForm;
    private float localScaleX;

    private void Awake() {
        boxCollider2D = GetComponent<BoxCollider2D>();
        transForm = GetComponent<Transform>();
    }

    private void Update() {
        if(hit) {
            return;
        }
        movementSpeed = speed * Time.deltaTime * direction;
        transForm.Translate(movementSpeed, 0 , 0);
        lifeTime += Time.deltaTime;
        if(lifeTime > 5) {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider2D) {
        if(collider2D.tag == "Player" || collider2D.tag == "Wall" || collider2D.tag == "Ground") {
            hit = true;
            boxCollider2D.enabled = false;
            if(collider2D.tag == "Player") {
                collider2D.GetComponent<HealthMan>().TakeDamage(1);
                gameObject.SetActive(false);
            }
            else {
                if(gameObject.activeInHierarchy) {
                    StartCoroutine(ArrowDisable());
                }
            }
        }
    }

    public void SetDirection(float _direction) {
        lifeTime = 0;
        direction = _direction;
        gameObject.SetActive(true);
        hit = false;
        boxCollider2D.enabled = true;

        localScaleX = transForm.localScale.x;
        if(Mathf.Sign(localScaleX) != _direction) {
            localScaleX = -localScaleX;
        }
        transForm.localScale = new Vector3(localScaleX, transForm.localScale.y, transForm.localScale.z);
    }
    private IEnumerator ArrowDisable() {
        yield return new WaitForSeconds(8);
        gameObject.SetActive(false);
    }
}
