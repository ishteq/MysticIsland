using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Finish : MonoBehaviour
{
    [SerializeField] private int neededDiamond;
    [SerializeField] private Stats stats;
    private BoxCollider2D boxCollider2D;
    private SpriteRenderer spriteRenderer;
    private bool once;
    private void Awake() {
        gameObject.SetActive(true);
        once = true;
        boxCollider2D = GetComponent<BoxCollider2D>();
        boxCollider2D.enabled = false;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        spriteRenderer.enabled = false;
    }
    private void Update() {
        if(once) {
            if(stats.NoOfDiamonds() >= neededDiamond) {
                boxCollider2D.enabled = true;
                spriteRenderer.enabled = true;
                once = false;
            }
        }
    }
}
