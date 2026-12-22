using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerCollisionHandler : NetworkBehaviour
{
    Player player;

    public override void OnNetworkSpawn()   //instead start
    {
        SetComponents();
    }
    public override void OnNetworkDespawn() //instead destroy
    {

    }

    private void SetComponents()
    {
        player = GetComponent<Player>();

    }

}
