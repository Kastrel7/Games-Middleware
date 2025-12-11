using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;
using Unity.Cinemachine;

public class RobotController : NetworkBehaviour
{
    public float damp = 0.1f;

    [Header("Movement")]
    public float moveSpeed = 4f;
    public float sprintSpeed = 6f;
    public float gravity = -9.8f;
    public float jumpHeight = 2f;
    public float rotationSmoothTime = 0.12f;

    [Header("Looking")]
    public GameObject cam;
    public Transform cameraFollowObject;

    [Header("Interaction")]
    public Transform hand;
    public float interactionTargetRadius = 5f;
    public float handReachSpeed = 5f;

    [Header("Footsteps")]
    public AudioClip footstepClip;

    private float targetRotation = 0f;
    private float rotationVelocity;
    private float verticalVelocity;
    private float animationBlend;
    private float handIKWeight = 0f;
    private Transform head;
    private GameObject interactionTarget;
    //private bool holdingInteractionTarget;
    private bool reaching;

    private CharacterController controller;
    private Animator animator;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;

    private NetworkVariable<bool> holdingInteractionTarget = new NetworkVariable<bool>();


    public static Dictionary<ulong, RobotController> players = new();

    void Awake()
    {
        CinemachineCamera cinemachineFreeLook = cam.GetComponent<CinemachineCamera>();
        if (IsOwner)
            cinemachineFreeLook.Follow = cameraFollowObject;

        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        controller.enabled = false;

        head = animator.GetBoneTransform(HumanBodyBones.Head);
        hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        interactionTarget = GameObject.FindGameObjectWithTag("Target");

        playerInput = GetComponent<PlayerInput>();
        playerInput.enabled = false;
        moveAction = playerInput.actions["move"];
        jumpAction = playerInput.actions["jump"];
        sprintAction = playerInput.actions["sprint"];
    }

    public override void OnNetworkSpawn()
    {
        players[OwnerClientId] = this;

        if (!IsOwner) 
            return;

        cam.SetActive(true);
    }

    protected override void OnNetworkPostSpawn()
    {
        if (IsLocalPlayer)
        {
            controller.enabled = true;
            playerInput.enabled = true;
        }
        base.OnNetworkPostSpawn();
    }

    public override void OnNetworkDespawn()
    {
        players.Remove(OwnerClientId);
    }

    void Update()
    {
        if (!IsOwner) return;
        UpdateGravityAndJump();
        UpdateMovement();
    }

    private void LateUpdate()
    {
        HandleHeadLook();
    }

    void UpdateMovement()
    {
        float sprintInput = sprintAction.ReadValue<float>();
        float targetSpeed = sprintInput > 0 ? sprintSpeed : moveSpeed;

        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        if (moveInput == Vector2.zero) targetSpeed = 0f;

        float targetBlend = targetSpeed / 6f;
        animationBlend = Mathf.Lerp(animationBlend, targetBlend, Time.deltaTime * 10);
        if (animationBlend < 0.01f) animationBlend = 0f;

        if (moveInput != Vector2.zero)
        {
            targetRotation = cam.transform.eulerAngles.y;
            float rotation = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetRotation,
                ref rotationVelocity,
                rotationSmoothTime
            );

            transform.rotation = Quaternion.Euler(0f, rotation, 0f);
        }
        Vector3 targetDirection = 
            cam.transform.forward * moveInput.y +
            cam.transform.right * moveInput.x;

        targetDirection.y = 0f;

        controller.Move(targetDirection.normalized * (targetSpeed * Time.deltaTime) +
            new Vector3(0, verticalVelocity, 0) * Time.deltaTime);

        animator.SetFloat("MoveX", moveInput.x, damp, Time.deltaTime);
        animator.SetFloat("MoveY", moveInput.y, damp, Time.deltaTime);
        animator.SetFloat("Speed", animationBlend);
    }

    void UpdateGravityAndJump()
    {
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
                verticalVelocity = -2f;

            float jumpInput = jumpAction.ReadValue<float>();
            if (jumpInput > 0 && controller.isGrounded)
                verticalVelocity += Mathf.Sqrt(jumpHeight * -2f * gravity);

        }
        verticalVelocity += gravity * Time.deltaTime;
    }

    private void HandleHeadLook()
    {
        if (!IsOwner) return;

        float dist = Vector3.Distance(transform.position, interactionTarget.transform.position);
        bool inRange = dist < interactionTargetRadius;

        if (inRange && !holdingInteractionTarget.Value)
        {
            Vector3 toTarget = (interactionTarget.transform.position - transform.position).normalized;

            float dot = Vector3.Dot(transform.forward, toTarget);

            if (dot > 0f)
            {
                Vector3 dir = interactionTarget.transform.position - head.position;
                Quaternion rot = Quaternion.LookRotation(dir) * Quaternion.Euler(0, 0, -90);
                head.rotation = rot;
            }
        }
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (!IsOwner) return;

        float dist = interactionTarget != null
            ? Vector3.Distance(transform.position, interactionTarget.transform.position)
            : Mathf.Infinity;

        if (interactionTarget != null && reaching && dist < interactionTargetRadius)
            handIKWeight = Mathf.Lerp(handIKWeight, 1f, Time.deltaTime * handReachSpeed);
        else
            handIKWeight = Mathf.Lerp(handIKWeight, 0f, Time.deltaTime * handReachSpeed);

        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, handIKWeight);
        animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);

        if (handIKWeight > 0.01f)
            animator.SetIKPosition(AvatarIKGoal.RightHand, interactionTarget.transform.position);
    }

    void OnReach(InputValue value)
    {
        reaching = value.isPressed;
    }

    private void OnFootstep(AnimationEvent animationEvent)
    {
        if (!IsOwner) return;

        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            AudioSource.PlayClipAtPoint(footstepClip, transform.TransformPoint(controller.center), 0.5f);
        }
    }

    void OnBow(InputValue value)
    {
        if (!IsOwner) return;
        if (value.isPressed)
            animator.SetBool("isAiming", true);
        else
            animator.SetBool("isAiming", false);
    }

    void OnPickup(InputValue value)
    {
        if (!IsOwner) return;

        float dist = Vector3.Distance(transform.position, interactionTarget.transform.position);
        bool inRange = dist < interactionTargetRadius;
        if (value.isPressed)
        {
            if (!holdingInteractionTarget.Value)
            {
                if (reaching && inRange)
                    PickupInteractionTargetServerRpc();
            }
            else  
                DropInteractionTargetServerRpc();
        }
    }

    [ServerRpc]
    private void PickupInteractionTargetServerRpc(ServerRpcParams rpcParams = default)
    {
        NetworkPickupObject pickupTarget = interactionTarget.GetComponent<NetworkPickupObject>();
        if (pickupTarget != null)
        {
            pickupTarget.TryPickup(OwnerClientId);
            holdingInteractionTarget.Value = true;
        }
    }

    [ServerRpc]
    private void DropInteractionTargetServerRpc()
    {
        NetworkPickupObject pickupTarget = interactionTarget.GetComponent<NetworkPickupObject>();
        if (pickupTarget != null)
        {
            pickupTarget.TryDrop(OwnerClientId);
            holdingInteractionTarget.Value = false;
        }
    }
}
