using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManeger : MonoBehaviour
{
    private PlayerMoveMent playerInput;
    public PlayerMoveMent.OnFootActions onFoot;

    private PlayMotor motor;
    private PlayerLook look;
    // Start is called before the first frame update
    void Awake()
    {
        playerInput  = new PlayerMoveMent();
        onFoot = playerInput.OnFoot;
        motor = GetComponent<PlayMotor>();
        look = GetComponent<PlayerLook>();

        onFoot.Jump.performed += ctx => motor.Jump();
        onFoot.Crouch.performed += ctx => motor.Crouch();
        onFoot.Sprint.performed += ctx => motor.Sprint();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        motor.ProcessMove(onFoot.MoveMent.ReadValue<Vector2>());
    }

    private void LateUpdate()
    {
        look.Processlook(onFoot.Look.ReadValue<Vector2>());
    }

    private void OnEnable()
    {
        onFoot.Enable();
    }
    private void OnDisable()
    {
        onFoot.Disable();
    }
}
