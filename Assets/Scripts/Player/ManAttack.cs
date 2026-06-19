using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class ManAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] arrows;
    private Animator animator;
    private ManMovement manMovement;
    private float cooldownTimer = Mathf.Infinity;
    private PlayerInput inputActions;

    private void Awake() {
        animator = GetComponent<Animator>();
        manMovement = GetComponent<ManMovement>();
        inputActions = new PlayerInput();
        inputActions.Man.Enable();
    }

    private void Update() {
        if( inputActions.Man.Arrow.triggered && cooldownTimer > attackCooldown && manMovement.CanAttack()) {
            animator.SetTrigger("Attack");
            cooldownTimer = 0;
        }
        cooldownTimer += Time.deltaTime;
    }

    private void Attack() {
        arrows[FindArrows()].transform.position = firePoint.position;
        arrows[FindArrows()].GetComponent<ArrowProjectile>().SetDirection(Mathf.Sign(transform.localScale.x));
    }

    private int FindArrows() {
        for (int i = 0 ; i < arrows.Length ; i++) {
            if(!arrows[i].activeInHierarchy) {
                return i;
            }
        }
        return 0;
    }
}
