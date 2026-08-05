using System;
using UnityEngine;
using FishNet.Object;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private GameObject headPlayer;
    [SerializeField] private CharacterManager characterManager;

    //[SerializeField] private Animator animator;
    private Vector3 _moveDirection, _mouseDirection;
    private bool _jumpDirection;

    private float _jumpForce = 10f;
    private float _moveSpeed = 10f;
    private float maxAngleY = 45f;
    private float minAngleY = -25f;
    private float sensitivity = 100;
    private float currenRotationAngleY;
    private float currenRotationAngleX;

    private void Start()
    {
        if (characterManager == null)
        {
            characterManager = FindObjectOfType<CharacterManager>();
        }
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;
        Move();
        MouseRotate();
    }

    private void OnEnable()
    {
        characterManager.KeyboardMove += OnMove;
        characterManager.MouseRotation += OnMouseRotation;
        characterManager.KeyboardJump += OnJump;
    }

    private void OnDisable()
    {
        characterManager.KeyboardMove -= OnMove;
        characterManager.MouseRotation -= OnMouseRotation;
        characterManager.KeyboardJump -= OnJump;
    }

    private void Move()
    {
        //player.AddForce(new Vector3(_moveDirection.x, 0, _moveDirection.y));
        //player.linearVelocity = new Vector3(_moveDirection.x, 0, _moveDirection.y) * _moveSpeed +
        //   new Vector3(0, player.linearVelocity.y, 0);
        player.MovePosition(new Vector3(_moveDirection.x, 0, _moveDirection.y));
    }

    private void MouseRotate()
    {
        var mouseXInput = -_mouseDirection.y * sensitivity * Time.deltaTime;
        var mouseYInput = _mouseDirection.x * sensitivity * Time.deltaTime;
        currenRotationAngleY += mouseXInput;
        currenRotationAngleX += mouseYInput;
        currenRotationAngleY = Math.Clamp(currenRotationAngleY, minAngleY, maxAngleY);
        player.transform.localRotation = Quaternion.Euler(0, currenRotationAngleX, 0);
        headPlayer.transform.localRotation = Quaternion.Euler(currenRotationAngleY, 0, 0);
    }

    private void OnMove(Vector2 delta) => _moveDirection = delta;


    private void OnMouseRotation(Vector2 delta) => _mouseDirection = delta;


    private void OnJump(bool jump) => _jumpDirection = jump;
}