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
        halfHeight = spriteRenderer.bounds.extents.y;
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
            Destroy(other.gameObject);
        }
        else
        {
            
        }
    }
}
