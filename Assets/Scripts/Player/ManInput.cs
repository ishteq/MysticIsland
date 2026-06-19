using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ManInput : MonoBehaviour
{
    [SerializeField] private float rateOfSpeed;
    private float horizontalMov;
    private PlayerInput playerInput;
    private float rawValue;
    private void Awake() {
        playerInput = new PlayerInput();
        playerInput.Man.Enable();
    }
    private void Update() {
        rawValue = playerInput.Man.Movement.ReadValue<float>();
        if(rawValue == 1) {
            horizontalMov = Mathf.Clamp(horizontalMov + rateOfSpeed, 0, 1);
        }
        else if(rawValue == -1) {
            horizontalMov = Mathf.Clamp(horizontalMov - rateOfSpeed, -1, 0);
        }
        else {
            horizontalMov = 0;
        }
    }
    public float GetDir() {
        return horizontalMov;
    }
    }
