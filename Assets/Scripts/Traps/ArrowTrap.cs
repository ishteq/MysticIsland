using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowTrap : MonoBehaviour
{
  [SerializeField] private float attactCooldown;
  [SerializeField] GameObject[] arrows;
  [SerializeField] Transform firepoint;
  private float cooldownTimer;
  private void Attack() {
    cooldownTimer = 0;
    arrows[FindArrows()].transform.position = firepoint.position;
    arrows[FindArrows()].GetComponent<EnemyProjectile>().SetDirection(Mathf.Sign(transform.localScale.x));
  }
  private int FindArrows() {
    for(int i = 0 ; i < arrows.Length ; i++) {
        if(!arrows[i].activeInHierarchy) {
            return i;
        }
    }
    return (arrows.Length-1);
  }
  private void Update() {
    cooldownTimer += Time.deltaTime;
    if(cooldownTimer >= attactCooldown) {
        Attack();
    }
  }
}
