using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityScript : MonoBehaviour
{
    Vector3 playerVelocity;
    const float gravity = 9.81f;
    Vector3 prevPos;
    Vector3 deltaPos;
    private const float maxHorizontalVelocity = 5;
    private const float maxVerticalVelocity = 5;
    public Camera playerHead;
    // Start is called before the first frame update
    void Start()
    {
        prevPos = gameObject.transform.position;
    }

    private Vector3 Clamp(Vector3 vectorObj)
    {
        float clampX = Mathf.Max(Mathf.Min(maxHorizontalVelocity, vectorObj.x), -maxHorizontalVelocity);
        float clampY = Mathf.Max(Mathf.Min(maxVerticalVelocity, vectorObj.y), -100);
        float clampZ = Mathf.Max(Mathf.Min(maxHorizontalVelocity, vectorObj.z), -maxHorizontalVelocity);
        vectorObj = new Vector3(clampX, clampY, clampZ);
        return vectorObj;
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.GetComponent<CharacterController>().height = playerHead.transform.position.y - gameObject.transform.position.y - 1f;
        gameObject.GetComponent<CharacterController>().center = new Vector3(0, (playerHead.transform.position.y - gameObject.transform.position.y) / 2 + 0.6f, 0);
        deltaPos = gameObject.transform.position - prevPos;
        if (!IsOnGround() && gameObject.GetComponent<Rigidbody>().useGravity)
        {
            playerVelocity.y -= gravity * Time.deltaTime;
            playerVelocity = Clamp(playerVelocity);
            gameObject.GetComponent<CharacterController>().Move(playerVelocity * Time.deltaTime);
        }
        else
        {
            playerVelocity = deltaPos * 150;
        }
        prevPos = gameObject.transform.position;
        Debug.Log($"Is on ground: {IsOnGround()}, Velocity: {playerVelocity}, Delta position: {deltaPos}");
    }

    bool IsOnGround()
    {
        RaycastHit hit;
        Vector3 rayCoords = gameObject.GetComponent<CharacterController>().center + gameObject.transform.position;
        Ray ray = new Ray(rayCoords, Vector3.down);
        Physics.Raycast(ray, out hit);
        Debug.Log($"Ground found: {hit.collider != null}, Distance to ground: {hit.distance}\nRay starting coords: {rayCoords}");
        return hit.distance <= gameObject.GetComponent<CharacterController>().height / 2 + gameObject.GetComponent<CharacterController>().radius + 0.02f && hit.collider != null;
    }
}
