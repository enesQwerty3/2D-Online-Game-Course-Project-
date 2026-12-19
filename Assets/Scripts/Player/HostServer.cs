using Unity.Netcode;
using UnityEngine;

public class HostServer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Host()
    {
        NetworkManager.Singleton.StartHost();
    }
}
