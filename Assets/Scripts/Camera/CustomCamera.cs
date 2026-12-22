using Unity.Cinemachine;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEngine;

public class CustomCamera : MonoBehaviour
{
    [SerializeField] GameObject playerGameobject;
    CinemachineCamera cmCamera;
    bool playerFound = false;

    void Awake()
    {
        cmCamera = GetComponent<CinemachineCamera>();
    }

    // Update is called once per frame
    void Update()
    {
        SetCameraToPlayer();
    }

    GameObject FindPlayer()
    {
        playerFound = true;
        if (Player.localPlayer != null)
        {
            return Player.localPlayer.gameObject;
        }
        playerFound = false;
        return null;
    }
    
    void SetCameraToPlayer()
    {
        if (!playerFound)
        {
            playerGameobject = FindPlayer();
            if(playerGameobject != null)
            {
                cmCamera.Target.TrackingTarget = playerGameobject.transform;
                CinemachineFollow follow = cmCamera.GetComponent<CinemachineFollow>();

                if (follow == null)
                    follow = cmCamera.gameObject.AddComponent<CinemachineFollow>();
            }
        }
    }
}
