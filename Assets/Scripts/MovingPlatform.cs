using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform posA;
    public Transform posB;
    public float speed = 3.0f;

    Vector3 targetPos;
    Rigidbody playerRb;

    void Start()
    {
        targetPos = posB.position;
    }

    void FixedUpdate()
    {
        if (Vector3.Distance(transform.position, posA.position) < 0.1f) targetPos = posB.position;
        if (Vector3.Distance(transform.position, posB.position) < 0.1f) targetPos = posA.position;

        Vector3 newPosition = Vector3.MoveTowards(transform.position, targetPos, speed * Time.fixedDeltaTime);
        Vector3 movementDelta = newPosition - transform.position;

        transform.position = newPosition;

        if (playerRb != null)
        {
            playerRb.MovePosition(playerRb.position + movementDelta);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerRb = collision.gameObject.GetComponent<Rigidbody>();
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerRb = null;
        }
    }
}