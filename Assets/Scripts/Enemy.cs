using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Vector2 knockbackToSelf = new Vector2(3f, 5f);
    [SerializeField] private Vector2 knockbackToPlayer = new Vector2(3f, 5f);
    [SerializeField] private float knockbackDelayToSelf = 1.5f;
    [SerializeField] private int damage = 3;

    public void Die()
    {
        Destroy(gameObject);
    }

    public void HitPlayer(Transform playerTransfrom)
    {
        int direction = GetDirection(playerTransfrom);
        FindAnyObjectByType<PlayerMovement>().KnockbackPlayer(knockbackToPlayer, direction);
        FindAnyObjectByType<PlayerHealth>().TakeDamage(damage);
        GetComponent<EnemyMovement>().KnockbackEnemy(knockbackToSelf, -direction, knockbackDelayToSelf);
    }

    private int GetDirection(Transform playerTransfrom)
    {
        if (transform.position.x > playerTransfrom.position.x)
        {
            return -1;
        }
        else
        {
            return 1;
        }
       
    }
}
