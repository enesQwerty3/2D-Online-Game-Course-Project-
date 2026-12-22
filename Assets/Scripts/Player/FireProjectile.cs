using System;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;

public class FireProjectile : NetworkBehaviour
{
    [SerializeField] GameObject serverProjectilePrefab;
    [SerializeField] GameObject clientProjectilePrefab;
    GameObject turretPivot;
    Transform projectileSpawnPos;
    const string PROJECTILE_SPAWN_POS_NAME = "Turret Pivot/ProjectileSpawnPos";
    [SerializeField] float projectileNewSpeed = 50f;
   
    public override void OnNetworkSpawn()   //instead start
    {
        if(!IsOwner) {enabled = false; return; }
        enabled = true;
        SetComponents();
    }


    public override void OnNetworkDespawn() //instead destroy
    {
        if(!IsOwner) { return; }
    }

    private void SetComponents()
    {
        projectileSpawnPos = gameObject.transform.Find(PROJECTILE_SPAWN_POS_NAME); 
        turretPivot = gameObject.transform.Find("Turret Pivot").gameObject;
    }
    
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    void PrimaryFireServerRPC()
    {
        SpawnProjectileClientAndHostRPC();
    }

    [Rpc(SendTo.ClientsAndHost)]
    void SpawnProjectileClientAndHostRPC()
    {
        SpawnProjectile();
    }

    public void PrimaryFire()
    {
        if (!IsOwner) return;
        PrimaryFireServerRPC();
    }

    void SpawnProjectile()
    {
        GameObject projectile = Instantiate(clientProjectilePrefab, projectileSpawnPos.position, Quaternion.identity);
        projectile.transform.rotation = turretPivot.transform.rotation;
    }


}
