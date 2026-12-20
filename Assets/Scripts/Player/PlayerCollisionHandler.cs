using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    Player player;
    void Awake()
    {
        player = GetComponent<Player>();
    }
    public void TakeDamage(int damage)
    {
        player.health-=damage;
        if(player.health <= 0)
        {
            player.health = 0;
        }        
    }
}
