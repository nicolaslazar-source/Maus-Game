using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player1 : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private float bounceForce = 6f;
    [SerializeField] private float bounceForceMultiplier = 1.3f;

    private float halfHeight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (rigidBody == null)
        {
            rigidBody = GetComponent<Rigidbody2D>();
        }

        if (spriteRenderer != null)
        {
            halfHeight = spriteRenderer.bounds.extents.y;
        }

        if (rigidBody == null)
        {
            Debug.LogError("PlayerCollisions: Rigidbody2D reference is missing.", this);
        }
    }

   private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            CollideWithEnemy(other);
        }
    }

    private void CollideWithEnemy(Collision2D other)
    {
        Enemy enemy = other.gameObject.GetComponentInParent<Enemy>();
        if (enemy == null)
        {
            Debug.LogError("Player collision: the Enemy component is missing from the enemy object or its parents.", other.gameObject);
            return;
        }

        if (rigidBody == null)
        {
            return;
        }

        if (Physics2D.Raycast(transform.position, Vector2.down, halfHeight + 0.1f, LayerMask.GetMask("Enemy")))
        {
            Vector2 linearVelocity = rigidBody.linearVelocity;
            linearVelocity.y = 0f;
            rigidBody.linearVelocity = linearVelocity;

            float force = bounceForce;
            if (Input.GetButton("Jump"))
            {
                force *= bounceForceMultiplier;
            }
            rigidBody.AddForce(Vector2.up * force, ForceMode2D.Impulse);
            enemy.Die();
        }
        else
        {
            enemy.HitPlayer(transform);
        }
    }
}
