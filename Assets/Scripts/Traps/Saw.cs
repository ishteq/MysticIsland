using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Saw : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private float speed;
    [SerializeField] private float distance;
    private float rightEdge;
    private float leftEdge;
    private bool movingRight;

    private void Awake() {
        leftEdge = transform.position.x - distance;
        rightEdge = transform.position.x + distance;
    }
    private void Update() {
        if(movingRight) {
            if(transform.position.x < rightEdge) {
                transform.position = new Vector3(transform.position.x + speed * Time.deltaTime, transform.position.y, transform.position.z); 
            }
            else {
                movingRight = false;
            }
        }
        else {
            if(transform.position.x > leftEdge) {
                transform.position = new Vector3(transform.position.x - speed * Time.deltaTime, transform.position.y, transform.position.z);
            }
            else {
                movingRight = true;
            }
        }
    }

    private void OnTriggerEnter2D (Collider2D collider2D) {
        if(collider2D.tag == "Player") {
            collider2D.GetComponent<HealthMan>().TakeDamage(damage);
        }
    }
}
