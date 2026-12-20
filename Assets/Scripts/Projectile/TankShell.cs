using Unity.Services.Lobbies.Models;
using UnityEngine;

public class TankShell : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float lifeTime = 5f;
    [SerializeField] int damageValue = 10;
    float projectileSpeed = 50f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = transform.up * projectileSpeed;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(Player.Tag)){
            PlayerCollisionHandler playerCollisionHandler = collision.gameObject.GetComponent<PlayerCollisionHandler>();
            playerCollisionHandler.TakeDamage(damageValue);
        }
        Destroy(gameObject);
    }
}
