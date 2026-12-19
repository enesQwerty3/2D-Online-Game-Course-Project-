using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    //child gameobjects
    GameObject tankTreads;
    //components 
    Rigidbody2D rb;
    //propperties
    float movementSpeed = 20f;
    float rotationSpeed = 40f;
    bool playerMoving = false;
    bool playerRotating = false;
    //coroutines
    Coroutine movementCoroutine;
    Coroutine rotateCoroutine;
    //child names
    const string TANK_TREADS_NAME = "Tank Treads";
    public override void OnNetworkSpawn()   //instead start
    {
        if(!IsOwner) { return; }
        SetComponents();
    }

    public override void OnNetworkDespawn() //instead destroy
    {
        if(!IsOwner) { return; }
    }

    void Update()
    {
        
    }

    //set components
    void SetComponents()
    {
        rb = GetComponent<Rigidbody2D>();
        tankTreads = transform.Find(TANK_TREADS_NAME).gameObject;
    }

    //move methods
    public void Move(float movementDirection)
    {
        if(movementCoroutine != null) StopCoroutine(movementCoroutine);
        playerMoving = true;
        Debug.Log(movementDirection);
        movementCoroutine = StartCoroutine(MoveToDirection(movementDirection, movementSpeed));
    }

    public void StopMove()
    {
        playerMoving = false;
        if(movementCoroutine != null) StopCoroutine(movementCoroutine);
    }

    IEnumerator MoveToDirection(float targetDirection, float speed)
    {
        while (playerMoving)
        {
            Vector2 tankThreadsForward = new Vector2(tankTreads.transform.up.x, tankTreads.transform.up.y);
            rb.MovePosition(rb.position + tankThreadsForward * targetDirection * movementSpeed * Time.fixedDeltaTime);
            yield return null;
        }
        
    }

    //rotate body methods
    public void Rotate(float rotateDirerction)
    {
        if(rotateCoroutine != null) StopCoroutine(rotateCoroutine);
        playerRotating = true;
        rotateCoroutine = StartCoroutine(RotateToDirection(rotateDirerction, rotationSpeed));
    }

    public void StopRotate()
    {
        if(rotateCoroutine != null) StopCoroutine(rotateCoroutine);
        playerRotating = false;
    }

     IEnumerator RotateToDirection(float targetDirection, float speed)
    {
        while (playerRotating)
        {
            float turningRate = targetDirection * rotationSpeed * Time.fixedDeltaTime;
            tankTreads.transform.Rotate(new Vector3(0f, 0f, turningRate));
            yield return null;
        }
        
    }

}
