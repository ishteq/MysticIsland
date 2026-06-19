using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private float damage;
    private void OnTriggerEnter2D(Collider2D collider2D) {
        if(collider2D.tag == "Player") {
            collider2D.GetComponent<HealthMan>().TakeDamage(damage);
        }
    }
}
