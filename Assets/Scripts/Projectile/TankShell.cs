using Unity.Netcode;
using Unity.Services.Lobbies.Models;
using Unity.VisualScripting;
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
        if(!collision.gameObject.TryGetComponent<Player>(out Player player)) {Destroy (gameObject); return;};   //destroy and return if collider doesn't have player component
        bool isOtherPlayer =  player.OwnerClientId != NetworkManager.Singleton.LocalClientId;
        if (isOtherPlayer){ //if not hit player itself
            player.TakeDamageServerRpc(damageValue);
        }
        Destroy(gameObject);    //destroy in all cases
    }
}
