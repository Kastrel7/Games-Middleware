using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;


public class KyleController : NetworkBehaviour
{
    public float walkSpeed = 5f;
    public float sprintSpeed = 7f;
    public float jumpHeight = 1f;
    public float gravity = -9.81f;
    public float damp = 0.1f;

    private float currentSpeed;
    private Vector3 velocity;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool jumpPressed;
    private bool sprinting;

    //[Header("Camera")]
    //public Camera cam;
    public Transform head;
    //public Vector2 sensitivity = new Vector2(100f, 100f);
    //public float distance = 5f;
    //public float smoothTime = 0.05f;
    //private Vector2 currentRotation;
    //private Vector2 lookInput;

    [Header("Looking")]
    public float lookRadius = 10f;
    public float lookWeightSpeed = 5f;

    [Header("Interaction")]
    public Transform hand;
    public float handReachSpeed = 5f;
    public float handIKWeight = 0f;
    private bool reaching = false;

    [Header("Footstep")]
    public AudioSource audioSource;
    public AudioClip footstepClip;
    public LayerMask groundMask;
    public float footRayDistance = 0.2f;
    private bool leftFootWasGrounded = false;
    private bool rightFootWasGrounded = false;

    private CharacterController controller;
    private Animator animator;
    private Transform target;
    private bool holdingBall = false;


    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        target = GameObject.FindGameObjectWithTag("Target").transform;
    }

    // Update is called once per frame
    //void Update()
    //{
    //    currentSpeed = sprinting ? sprintSpeed : walkSpeed;
    //    isGrounded = controller.isGrounded;

    //    controller.Move(move() * currentSpeed * Time.deltaTime);

    //    if (jumpPressed && isGrounded)
    //    {
    //        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    //        jumpPressed = false;
    //    }

    //    velocity.y += gravity * Time.deltaTime;
    //    controller.Move(velocity * Time.deltaTime);
    //    float speed = Mathf.InverseLerp(walkSpeed, sprintSpeed, currentSpeed);
    //    animator.SetFloat("MoveX", moveInput.x, damp, Time.deltaTime);
    //    animator.SetFloat("MoveY", moveInput.y, damp, Time.deltaTime);
    //    animator.SetFloat("Speed", speed, damp, Time.deltaTime);

    //}

    //void LateUpdate()
    //{
    //    //currentRotation.x += lookInput.x * sensitivity.x * Time.deltaTime;
    //    //Quaternion rotation = Quaternion.Euler(0, currentRotation.x, 0);
    //    //Vector3 offset = new Vector3(0, 2f, 0);
    //    //Vector3 desiredPosition = transform.position + offset - rotation * Vector3.forward * distance;

    //    //cam.transform.position = Vector3.Lerp(cam.transform.position, desiredPosition, 1 - Mathf.Exp(-smoothTime * 60));
    //    //cam.transform.LookAt(head.position);

    //    HandleHeadLook();
    //}

    //private void HandleHeadLook()
    //{
    //    float dist = Vector3.Distance(transform.position, target.position);
    //    bool inRange = dist < lookRadius;

    //    if (inRange)
    //    {
    //        Vector3 toTarget = (target.position - transform.position).normalized;

    //        float dot = Vector3.Dot(transform.forward, toTarget);

    //        if (dot > 0f)
    //        {
    //            Vector3 dir = target.position - head.position;
    //            Quaternion rot = Quaternion.LookRotation(dir) * Quaternion.Euler(0, 0, -90);
    //            head.rotation = rot;
    //        }
    //    }
    //}

    //Vector3 move()
    //{
    //    //Vector3 camForward = cam.transform.forward;
    //    //Vector3 camRight = cam.transform.right;
    //    //camForward.y = 0;
    //    //camRight.y = 0;
    //    //camForward.Normalize();
    //    //camRight.Normalize();

    //    //Vector3 move = camRight * moveInput.x + camForward * moveInput.y;
    //    bool isMoving = move.sqrMagnitude > 0.01f;
    //    if (isMoving)
    //    {
    //        Quaternion targetRotation = Quaternion.LookRotation(camForward);
    //        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);

    //        float playerYaw = transform.eulerAngles.y;
    //        //currentRotation.x = Mathf.LerpAngle(currentRotation.x, playerYaw, 5f * Time.deltaTime);
    //    }
    //    return move;
    //}

    //void OnAnimatorIK(int layerIndex)
    //{
    //    float dist = target != null
    //        ? Vector3.Distance(transform.position, target.position)
    //        : Mathf.Infinity;

    //    if (target != null && reaching && dist < lookRadius)
    //        handIKWeight = Mathf.Lerp(handIKWeight, 1f, Time.deltaTime * handReachSpeed);
    //    else
    //        handIKWeight = Mathf.Lerp(handIKWeight, 0f, Time.deltaTime * handReachSpeed);

    //    animator.SetIKPositionWeight(AvatarIKGoal.RightHand, handIKWeight);
    //    animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);

    //    if (handIKWeight > 0.01f)
    //        animator.SetIKPosition(AvatarIKGoal.RightHand, target.position);

    //    DetectFootstep(AvatarIKGoal.LeftFoot, footstepClip, ref leftFootWasGrounded);
    //    DetectFootstep(AvatarIKGoal.RightFoot, footstepClip, ref rightFootWasGrounded);
    //}

    //void DetectFootstep(AvatarIKGoal foot, AudioClip clip, ref bool wasGrounded)
    //{
    //    Vector3 footPos = animator.GetIKPosition(foot);

    //    bool grounded = Physics.Raycast(
    //        footPos + Vector3.up * 0.1f,
    //        Vector3.down,
    //        out RaycastHit hit,
    //        footRayDistance,
    //        groundMask
    //    );

    //    if (grounded && !wasGrounded)
    //        if (clip != null && audioSource != null)
    //            audioSource.PlayOneShot(clip);

    //    wasGrounded = grounded;
    //}


    //public void OnMove(InputAction.CallbackContext c) { moveInput = c.ReadValue<Vector2>(); }
    //public void OnLook(InputAction.CallbackContext c) { lookInput = c.ReadValue<Vector2>(); }
    //public void OnJump(InputAction.CallbackContext c) { if (c.performed) jumpPressed = true; if (c.canceled) jumpPressed = false; }
    //public void OnSprint(InputAction.CallbackContext c) { if (c.performed) sprinting = true; if (c.canceled) sprinting = false; }
    //public void DoBowPull(InputAction.CallbackContext c) { if (c.performed) animator.SetBool("isAiming", true); if (c.canceled) animator.SetBool("isAiming", false); }
    //public void OnInteract(InputAction.CallbackContext c) { if (c.performed) reaching = true; if (c.canceled) reaching = false; }
    //public void OnBall(InputAction.CallbackContext c)
    //{
    //    if (c.performed)
    //        if (!holdingBall && reaching)
    //            PickupBallServerRpc();
    //        else
    //            DropBallServerRpc();
    //}

    //[ServerRpc]
    //private void PickupBallServerRpc(ServerRpcParams rpcParams = default)
    //{
    //    var ball = FindBall();
    //    if (ball != null)
    //    {
    //        ball.TryPickup(OwnerClientId);
    //        holdingBall = true;
    //    }
    //}

    //[ServerRpc]
    //private void DropBallServerRpc()
    //{
    //    var ball = FindBall();
    //    if (ball != null)
    //    {
    //        ball.TryDrop(OwnerClientId);
    //        holdingBall = false;
    //    }
    //}

    //private NetworkPickupObject FindBall()
    //{
    //    GameObject obj = GameObject.FindGameObjectWithTag("Target");
    //    if (obj == null) return null;
    //    return obj.GetComponent<NetworkPickupObject>();
    //}

}
