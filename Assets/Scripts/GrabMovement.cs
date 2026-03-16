using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class GrabMovement : MonoBehaviour
{
    public SteamVR_Action_Vector2 trackpadPosition;
    public float maxSpeed;
    public float sensitivity;
    public Rigidbody head;

    private float speed = 0;

    private void Update()
    {
        if (trackpadPosition.axis.y > 0)
        {
            Vector3 direction = Player.instance.hmdTransform.TransformDirection(new Vector3(0, 0, trackpadPosition.axis.y));
            speed = trackpadPosition.axis.y * sensitivity;
            speed = Mathf.Min(speed, maxSpeed);
            transform.position += speed * Time.deltaTime * Vector3.ProjectOnPlane(direction, Vector3.up);
            
        }
    }

}