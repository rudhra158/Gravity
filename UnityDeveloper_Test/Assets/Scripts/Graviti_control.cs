using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Graviti_control : MonoBehaviour
{
    public Transform player;
    public Transform hologram;

    public float gravityStrength = 15f;
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    private Vector3 currentGravity = Vector3.down;
    private Vector3 selectedGravity = Vector3.down;

    public GameObject hologramm;

    private bool upToggle = false;

    private bool downToggle = false;

    public Rigidbody rb;
    public float jumpForce = 5;

    private bool isGrounded = false;

    private Vector3 velocity;
    public float groundCheckDistance = 1.2f;

    public Animator animator;

    public float distance = 0.1f;

    public float rotation_speed;

    private float fallTimer = 0f;









    // Start is called before the first frame update
    void Start()
    {
        if (hologram != null)
            hologram.gameObject.SetActive(false);
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    // Update is called once per frame
    void Update()
    {
        HandleDirectionInput();
        HandleGravityApply();
        ApplyGravity();
        HandleMovement();
        CheckGround();
        

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }


    }
    void HandleDirectionInput()
    {
        bool pressed = false;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            upToggle = !upToggle;

            if (upToggle)
                selectedGravity = transform.forward;
            else
                selectedGravity = transform.up;

            pressed = true;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            downToggle = !downToggle;
            if (downToggle)
                selectedGravity = -transform.forward;
            else
                selectedGravity = -transform.up;
            pressed = true;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            selectedGravity = -transform.right;
            pressed = true;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            selectedGravity = transform.right;
            pressed = true;
        }
        

        // Show hologram preview
        if (pressed && hologram != null)
        {
            
            hologramm.gameObject.SetActive(true);
            hologram.position = player.position + selectedGravity * 1.8f + player.up * 1f;

            // Face opposite of gravity (like player feet direction)
            Vector3 axis = Vector3.Cross(player.up, -selectedGravity);
            hologram.rotation = Quaternion.AngleAxis(90f, axis) * player.rotation;
        }
    }
    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Add jump force instead of replacing everything
            velocity += -currentGravity * jumpForce;
        }
    }
    void CheckGround()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, currentGravity, out hit, groundCheckDistance))
        {
            isGrounded = true;
            fallTimer = 0f;
            animator.SetBool("onground", true);
        }
        else
        {
            isGrounded = false;
            fallTimer += Time.deltaTime;
            animator.SetBool("onground", false);
        }

        Debug.DrawRay(transform.position, currentGravity * groundCheckDistance, Color.red);
    }
    void Jump()
    {
        // Reset velocity in gravity direction (prevents weird stacking)
        Vector3 velocity = rb.velocity;
        velocity -= Vector3.Project(velocity, currentGravity);
        rb.velocity = velocity;

        // Jump opposite to gravity
        rb.AddForce(-currentGravity * jumpForce, ForceMode.Impulse);
    }
    void HandleGravityApply()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            currentGravity = selectedGravity;

            // Rotate player smoothly
            Quaternion targetRotation = Quaternion.FromToRotation(player.up, -currentGravity) * player.rotation;
            StopAllCoroutines();
            StartCoroutine(SmoothRotate(targetRotation));

            // Hide hologram
            if (hologram != null)
                hologramm.gameObject.SetActive(false);
        }
    }

    System.Collections.IEnumerator SmoothRotate(Quaternion target)
    {
        while (Quaternion.Angle(player.rotation, target) > 0.1f)
        {
            player.rotation = Quaternion.Slerp(player.rotation, target, Time.deltaTime * rotationSpeed);
            yield return null;
        }

        player.rotation = target;
    }
    void ApplyGravity()
    {
        rb.AddForce(currentGravity * gravityStrength, ForceMode.Acceleration);
    }
    void HandleMovement()
    {
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.A)) h = -1f;
        if (Input.GetKey(KeyCode.D)) h = 1f;
        if (Input.GetKey(KeyCode.W)) v = 1f;
        if (Input.GetKey(KeyCode.S)) v = -1f;

        Vector3 move =
            (transform.forward * v + transform.right * h) * moveSpeed;

        

        if (move != Vector3.zero)
        {
            animator.SetBool("ismoving", true);
            Quaternion torotation = Quaternion.LookRotation(move, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(transform.rotation, torotation, rotation_speed * Time.deltaTime);

        }
        else
        {
            animator.SetBool("ismoving", false);
        }

        if (move.magnitude > 0.1f)
        {
            // MOVE
            rb.MovePosition(rb.position + move * moveSpeed * Time.deltaTime);

            // ROTATE TOWARD MOVEMENT (GRAVITY AWARE)
            Quaternion targetRotation = Quaternion.LookRotation(
                move,
                -currentGravity
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * 5f
            );
        }
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public float GetFallTime()
    {
        return fallTimer;
    }
    public Vector3 GetCurrentGravity()
    {
        return currentGravity;
    }



}
