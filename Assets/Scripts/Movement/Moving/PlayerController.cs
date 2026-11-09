using System;
using UnityEngine;
using FishNet.Object;
using Steamworks;
using UnityEngine.Serialization;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private GameObject playerObject;
    [SerializeField] private GameObject headPlayer;
    [SerializeField] private CharacterManager characterManager;
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float playerSpeed;
    [SerializeField] private PickUpObjects pickUpObjects;


    //[SerializeField] private Animator animator;
    private Vector3 _moveDirection, _mouseDirection;
    private bool IsJumpValue, IsPuckUpValue, IsDropValue, IsOpenMenuValue;
    private float _jumpForce = 10f;
    private float _moveSpeed = 10f;
    private float maxAngleY = 45f;
    private float minAngleY = -25f;
    private float sensitivity = 100f;
    private float currenRotationAngleY;
    private float currenRotationAngleX;
    private GameInput _gameInput;

    private void Start()
    {
        if (characterManager == null)
        {
            characterManager = FindObjectOfType<CharacterManager>();
        }
    }

    private void Update()
    {
        // SteamClient.RunCallbacks();
        // MouseRotate();
    }

    private void FixedUpdate()
    {
        //if (!IsOwner) return;
        //Move();
        //Drop();
        //PickUp();
        // Jump();
    }

    private void OnEnable()
    {
        characterManager.KeyboardMove += OnMove;
        characterManager.MouseRotation += OnMouseRotation;
        characterManager.KeyboardJump += OnJump;
        characterManager.PickUpKeyboard += OnPuckUp;
        characterManager.DropKeyboard += OnDrop;
        characterManager.OpenMenu += OpenMenu;
    }

    private void OnDisable()
    {
        characterManager.KeyboardMove -= OnMove;
        characterManager.MouseRotation -= OnMouseRotation;
        characterManager.KeyboardJump -= OnJump;
        characterManager.PickUpKeyboard -= OnPuckUp;
        characterManager.DropKeyboard -= OnDrop;
        characterManager.OpenMenu -= OpenMenu;
    }

    private void OnDestroy()
    {
        //SteamClient.Shutdown();
    }

    private void Move(Vector2 dir)
    {
        var direction = new Vector3(dir.x, 0, dir.y).normalized;
        direction = transform.TransformDirection(direction);
        var velocity = player.linearVelocity;
        velocity.x = direction.x * playerSpeed;
        velocity.z = direction.z * playerSpeed;
        player.linearVelocity = velocity;
        //playerObject.transform.Translate(new Vector3(_moveDirection.x * playerSpeed, 0, _moveDirection.y * playerSpeed), Space.Self);
    }

    private void Jump()
    {
        player.AddForce(new Vector3(0, _jumpForce, 0), ForceMode.VelocityChange);
        IsJumpValue = false;
        // player.linearVelocity = new Vector3(0, 1, 0) *  _jumpForce;
    }

    private void MouseRotate(Vector2 delta)
    {
        currenRotationAngleY += -delta.y * SettingManager.MouseSensitivity;
        currenRotationAngleX += delta.x * SettingManager.MouseSensitivity;
        currenRotationAngleY = Math.Clamp(currenRotationAngleY, minAngleY, maxAngleY);
        player.transform.localRotation = Quaternion.Euler(0, currenRotationAngleX, 0);
        headPlayer.transform.localRotation = Quaternion.Euler(currenRotationAngleY, 0, 0);
    }

    private void PickUp()
    {
        if (IsPuckUpValue)
        {
            pickUpObjects.OnPickedUp();
            IsPuckUpValue = false;
        }
    }

    private void Drop()
    {
        if (IsDropValue)
        {
            pickUpObjects.Drop();
            IsDropValue = false;
        }
    }

    private void OpenMenu(bool value)
    {
        IsOpenMenuValue = value;
        Debug.Log($"OpenMenu: {IsOpenMenuValue}" );
    }

    private void OnMove(Vector2 delta)
    {
        if (IsOpenMenuValue) return;
        Move(delta);
    }

    private void OnMouseRotation(Vector2 delta)
    {
        if (IsOpenMenuValue) return;
        MouseRotate(delta);
    }

    private void OnJump(bool value)
    {
        IsJumpValue = value;
        if (IsJumpValue)
        {
            //Jump();
        }
    }

    private void OnPuckUp(bool value) => IsPuckUpValue = value;
    private void OnDrop(bool value) => IsDropValue = value;
}