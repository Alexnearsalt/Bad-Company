using System;
using UnityEngine;
using FishNet.Object;
using UnityEngine.Rendering;
using Zenject;

public class PlayerController : NetworkBehaviour
{
    [Inject(Optional = true)] private SettingManager settings;
    [Inject(Optional = true)] private PauseMenu pauseMenu;
    [SerializeField] private Rigidbody player;
    [SerializeField] private GameObject playerObject;
    [SerializeField] private GameObject headPlayer;
    [SerializeField] private CharacterManager characterManager;
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float playerSpeed;
    [SerializeField] private PickUpObjects pickUpObjects;
    [SerializeField] private Animator animator;
    [SerializeField] private float jumpSpeed = 2f;
    [SerializeField] private CustomGravityPlayer  gravityPlayer;
    private Vector3 _moveDirection, _mouseDirection;
    private bool IsJumpValue, IsPuckUpValue, IsDropValue, IsOpenMenuValue;
    private bool IsOpenMenu => pauseMenu != null ? pauseMenu.IsOpen : IsOpenMenuValue;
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
        if (characterManager == null)
            characterManager = GetComponentInChildren<CharacterManager>(true);
    }

    public override void OnStartClient()
    {
        //В старте запрещает
        if (IsOwner) HideOwnBody();
    }

    //Пришлось закомментить и вернуть большую часть старой логики, т.к сейчас работа с событиями доведена не до конца.
    //В противном случае я не могу работать с анимациями
    //Имеется ввиду, что опрос идет единожды и при зажатой клавише сила по новой не прикладывалась к игроку и мы стоппались.
    

    private void OnSlotSelected(int slot)
    {
        if (IsOwner && !IsOpenMenu)
            pickUpObjects.SelectSlot(slot);
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;
        IsGrounded = CheckGrounded();
        var menuOpen = IsOpenMenu;
        var movement = menuOpen ? Vector3.zero : _moveDirection;
        animator.SetFloat("Speed", movement.sqrMagnitude > 0.01f ? playerSpeed : 0f);
        animator.SetBool("isGrounded", IsGrounded);
        animator.SetBool("isJumping", player.linearVelocity.y > 0.1f);
        Move(movement);
        if (menuOpen)
        {
            IsJumpValue = IsDropValue = IsPuckUpValue = false;
            return;
        }
        Drop();
        PickUp();
        //Jump();
    }

    private void OnEnable()
    {
        characterManager.KeyboardMove += OnMove;
        characterManager.MouseRotation += OnMouseRotation;
        characterManager.KeyboardJump += OnJump;
        characterManager.PickUpKeyboard += OnPuckUp;
        characterManager.DropKeyboard += OnDrop;
        characterManager.SlotSelected += OnSlotSelected;
        characterManager.OpenMenu += OpenMenu;
    }

    private void OnDisable()
    {
        characterManager.KeyboardMove -= OnMove;
        characterManager.MouseRotation -= OnMouseRotation;
        characterManager.KeyboardJump -= OnJump;
        characterManager.PickUpKeyboard -= OnPuckUp;
        characterManager.DropKeyboard -= OnDrop;
        characterManager.SlotSelected -= OnSlotSelected;
        characterManager.OpenMenu -= OpenMenu;
    }

    private void OnDestroy()
    {
        //SteamClient.Shutdown();
    }

    private void Move(Vector3 movement)
    {
        if (!Physics.Raycast(transform.position, -player.transform.up, out RaycastHit hit, 1.5f)) return;
        var directionPlayer = new Vector3(movement.x, 0, movement.y).normalized;
        directionPlayer = transform.TransformDirection(directionPlayer);
        var velocity = player.linearVelocity;
        var gravityDir = -player.transform.up; 
        var targetMoveVelocity = Vector3.ProjectOnPlane(directionPlayer , gravityDir).normalized * playerSpeed;
        var currentGravityVel = Vector3.Project(velocity, gravityDir);
        player.linearVelocity = currentGravityVel + targetMoveVelocity;
    }
    
    private void MouseRotate(Vector2 delta)
    {
        var mouseScale = (settings?.MouseSensitivity ?? SettingManager.DefaultMouseSensitivity) * MouseSensitivityConst;
        currenRotationAngleY += -delta.y * mouseScale;
        currenRotationAngleX += delta.x * mouseScale;
        currenRotationAngleY = Math.Clamp(currenRotationAngleY, positiveAngleY, negativeAngleY);
        player.transform.Rotate(Vector3.up, delta.x * mouseScale, Space.Self);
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
        IsOpenMenuValue = value;
    }

    private void OnMove(Vector2 delta)
    {
        _moveDirection = delta;
    }

    private void OnMouseRotation(Vector2 delta)
    {
        if (IsOpenMenu) return;
        if (gravityPlayer.IsRotatingPlayer) return;
        MouseRotate(delta);
    }

    private void OnJump(bool value)
    {
        if (IsOpenMenu) 
            return;
        if (value)
            IsJumpValue = true;
    }

    private void OnPuckUp(bool value) => IsPuckUpValue = value && !IsOpenMenu;
    private void OnDrop(bool value) => IsDropValue = value && !IsOpenMenu;
}
