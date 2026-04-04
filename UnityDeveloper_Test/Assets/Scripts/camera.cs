using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera : MonoBehaviour
{

    public Transform target; // Player
    public float distance = 5f;
    public float height = 2f;
    public float smoothSpeed = 10f;
    public Graviti_control gravitySystem;
    public float sensitivity = 200f;
    private float yaw = 0f;
    private float pitch = 20f;

    public LayerMask collisionMask;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void LateUpdate()
    {
        if (target == null || gravitySystem == null) return;

        Vector3 gravityy = gravitySystem.GetCurrentGravity();

        // Use gravity-aware directions
        Vector3 forward = target.forward;
        Vector3 upp = -gravityy;

        // Desired position
        Vector3 desiredPositionn =
            target.position
            - forward * distance
            + upp * height;

        // Collision check
        RaycastHit hit;
        if (Physics.Linecast(target.position, desiredPositionn, out hit, collisionMask))
        {
            desiredPositionn = hit.point + hit.normal * 0.2f;

        }
        // 🔥 KEY FIX: Gravity-based rotation
        Quaternion targetRotation = Quaternion.LookRotation(
            target.position - transform.position,
            upp
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * smoothSpeed
        );
        // Smooth position
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPositionn,
            Time.deltaTime * smoothSpeed
        );
        // Smooth position
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPositionn,
            Time.deltaTime * smoothSpeed
        );






    }
}

