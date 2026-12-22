using Unity.Netcode;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class Player : NetworkBehaviour
{
    //local player
    public static Player localPlayer {get; private set;}
    //tag
    public static readonly string Tag = "Player";
    
    //network variables
    public NetworkVariable<int> health;

    //properties
    public int maxHealth {get ; private set;} = 100;
    public bool isDead = false;
    
    //OverHeadCanvas
    [SerializeField] DisplayPlayerUI playerUI;
    const string OVER_HEAD_CANVAS_NAME = "OverHeadCanvas";
    
    public override void OnNetworkSpawn()   //instead start
    {
        SetComponents();
        health.OnValueChanged += OnHealthChanged;
        //only set health value by server
        if(IsServer)
        {
            health.Value = maxHealth;
            OnHealthChanged(0, health.Value);   //first ui update    
        }

        if (IsOwner)
        {
            localPlayer = this;
        }
    }

    public override void OnNetworkDespawn() //instead destroy
    {
        health.OnValueChanged -= OnHealthChanged;
        if (IsOwner)
        {
            localPlayer = this ? localPlayer = null : localPlayer = localPlayer;
        }
    }

    void SetComponents()
    {
        playerUI = transform.Find(OVER_HEAD_CANVAS_NAME).GetComponent<DisplayPlayerUI>();
    }

    private void OnHealthChanged(int previousValue, int newValue)
    {
        playerUI.SetHealthBarVolume((float)newValue / maxHealth);
    }

    [Rpc(SendTo.Server)]
    public void TakeDamageServerRpc(int damage)
    {
        TakeDamage(damage); 
    }

    void TakeDamage(int damage)
    {
        if(isDead) { return; }
        health.Value-=damage;
        health.Value = Mathf.Clamp(health.Value, 0, maxHealth);
        if(health.Value == 0)
        {
            isDead = true;
        }
        Debug.Log("Player take damage: " + damage.ToString());
    }

    [Rpc(SendTo.Server)]
    public void RestoreHealthServerRpc(int heal)
    {
        RestoreHealth(heal);
    }

    void RestoreHealth(int heal)
    {
        if(isDead) { return; }
        health.Value+=heal;
        health.Value = Mathf.Clamp(health.Value, 0, maxHealth);
    }

}
