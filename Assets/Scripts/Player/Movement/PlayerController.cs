using System;
using UnityEngine;
using FishNet.Object;
using Steamworks;
using UnityEngine.Serialization;
using UnityEngine.Rendering;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private GameObject playerObject;
    [SerializeField] private GameObject headPlayer;
    [SerializeField] private CharacterManager characterManager;
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float playerSpeed;
    [SerializeField] private PickUpObjects pickUpObjects;
    [SerializeField] private Animator animator;
    [SerializeField] private float jumpSpeed = 2f;
    private Vector3 _moveDirection, _mouseDirection;
    private bool IsJumpValue, IsPuckUpValue, IsDropValue, IsOpenMenu, IsOpenMenuValue;
    private float positiveAngleY = -125f;
    private float negativeAngleY = 45f;
    private float sensitivity = 100f;
    private float currenRotationAngleY;
    private float currenRotationAngleX;
    private GameInput _gameInput;
    private Collider _collider;
    private const float MouseSensitivityConst = 0.1f;


    public bool IsGrounded { get; private set; }

    private void Awake()
    {
        _collider = player.GetComponent<Collider>();
    }

    private void Start()
    {
        if (characterManager == null)
        {
            characterManager = FindObjectOfType<CharacterManager>();
        }
    }

    public override void OnStartClient()
    {
        //В старте запрещает
        if (IsOwner)
            HideOwnBody();
    }

    //Пришлось закомментить и вернуть большую часть старой логики, т.к сейчас работа с событиями доведена не до конца.
    //В противном случае я не могу работать с анимациями
    //Имеется ввиду, что опрос идет единожды и при зажатой клавише сила по новой не прикладывалась к игроку и мы стоппались.
    

    private void FixedUpdate()
    {
        if (!IsOwner) return;
        IsGrounded = CheckGrounded();
        animator.SetFloat("Speed", _moveDirection.sqrMagnitude > 0.01f ? playerSpeed : 0f);
        animator.SetBool("isGrounded", IsGrounded);
        animator.SetBool("isJumping", player.linearVelocity.y > 0.1f);
        Move();
        Drop();
        PickUp();
        //Jump();
        //Gravitation();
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

    private void Move()  //(Vector2 dir)
    {
        var directionPlayer = new Vector3(_moveDirection.x, 0, _moveDirection.y).normalized;
        directionPlayer = transform.TransformDirection(directionPlayer);
        var velocity = player.linearVelocity;
        var targetMoveVelocity = directionPlayer * playerSpeed;
        var gravityDir = -player.transform.up; 
        var currentGravityVel = Vector3.Project(velocity, gravityDir);
        targetMoveVelocity = Vector3.ProjectOnPlane(targetMoveVelocity, gravityDir);
        player.linearVelocity = currentGravityVel + targetMoveVelocity;
    }
    
    private void MouseRotate(Vector2 delta)
    {
        currenRotationAngleY += -delta.y * SettingManager.MouseSensitivity * MouseSensitivityConst;
        currenRotationAngleX += delta.x * SettingManager.MouseSensitivity * MouseSensitivityConst;
        currenRotationAngleY = Math.Clamp(currenRotationAngleY, positiveAngleY, negativeAngleY);
        player.transform.Rotate(Vector3.up, delta.x * SettingManager.MouseSensitivity * MouseSensitivityConst, Space.Self);
        headPlayer.transform.localRotation = Quaternion.Euler(currenRotationAngleY, 0, 0);
    }

    private bool CheckGrounded()
    {
        var bound = _collider.bounds;
        return Physics.Raycast(bound.center, Vector3.down, bound.extents.y + 0.1f, 
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    private void Jump()
    {
        if (!IsJumpValue) 
            return;
        IsJumpValue = false;
        if (!IsGrounded) 
            return;
        var velocity = player.linearVelocity;
        velocity.y = jumpSpeed;
        player.linearVelocity = velocity;
    }
    private void Gravitation()
    {
        player.AddForce(Physics.gravity * player.mass);
    }


    private void HideOwnBody()
    {
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>())
            r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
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
        IsOpenMenu = value;
    }

    private void OnMove(Vector2 delta)
    {
        if (IsOpenMenu) return;
        _moveDirection = IsOpenMenu ? Vector3.zero : (Vector3)delta;
    }

    private void OnMouseRotation(Vector2 delta)
    {
        if (IsOpenMenu) return;
        MouseRotate(delta);
    }

    private void OnJump(bool value)
    {
        if (IsOpenMenu) 
            return;
        if (value)
            IsJumpValue = true;
    }

    private void OnPuckUp(bool value) => IsPuckUpValue = value;
    private void OnDrop(bool value) => IsDropValue = value;
}