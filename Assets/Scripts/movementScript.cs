using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class movementScript : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float jumpForce = 12f;
    public float extraGravity = 30f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    public AudioClip jumpSound;

    Rigidbody rb;
    Animator anim;
    AudioSource audioSource;
    bool isGrounded;
    bool canDoubleJump;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.useGravity = false;
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        bool physicsCheck = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (physicsCheck && rb.velocity.y <= 2f)
        {
            isGrounded = true;
            canDoubleJump = true;
        }
        else
        {
            isGrounded = false;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                PerformJump();
            }
            else if (canDoubleJump)
            {
                PerformJump();
                canDoubleJump = false;
            }
        }

        float xInput = Input.GetAxisRaw("Horizontal");
        float zInput = Input.GetAxisRaw("Vertical");
        float inputMagnitude = new Vector2(xInput, zInput).magnitude;

        if (anim != null)
        {
            anim.SetFloat("Hiz", inputMagnitude);
        }
    }

    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 moveBy = transform.right * x + transform.forward * z;
        rb.MovePosition(rb.position + moveBy.normalized * moveSpeed * Time.fixedDeltaTime);

        rb.AddForce(Vector3.down * extraGravity * rb.mass);
    }

    void PerformJump()
    {
        if (anim != null) anim.SetTrigger("Zipla");

        if (audioSource != null && jumpSound != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }

        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}