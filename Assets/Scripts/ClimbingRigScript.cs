using UnityEngine;
using Valve.VR;

[RequireComponent(typeof(Rigidbody))]
public class ClimbingRigScript : MonoBehaviour
{
    public ClimbingHandScript RightHand;
    public ClimbingHandScript LeftHand;
    public SteamVR_Action_Boolean ToggleGripButton;
    public SteamVR_Action_Pose position;

    private bool Climbing;
    private ClimbingHandScript ActiveHand;
    Vector3 prevPosition;

    void Update()
    {
        updateHand(RightHand);
        updateHand(LeftHand);
        if (Climbing)
        {
            Vector3 deltaPosition = ActiveHand.transform.position - prevPosition;
            gameObject.GetComponent<CharacterController>().Move(-deltaPosition);
            // gameObject.transform.position -= deltaPosition;
            prevPosition = ActiveHand.transform.position;
        }
    }

    void updateHand(ClimbingHandScript Hand)
    {
        if (Climbing && Hand == ActiveHand)//if is the hand used for climbing check if we are letting go.
        {
            if (ToggleGripButton.GetStateUp(Hand.Hand) || ActiveHand.TouchedCount <= 0)
            {
                Climbing = false;
                GetComponent<Rigidbody>().useGravity = true;
            }
        }
        else
        {
            if (ToggleGripButton.GetStateDown(Hand.Hand))
            {
                Hand.grabbing = true;
                if (Hand.TouchedCount > 0)
                {
                    ActiveHand = Hand;
                    prevPosition = ActiveHand.transform.position;
                    Climbing = true;
                    GetComponent<Rigidbody>().useGravity = false;

                    Hand.grabbing = false;
                }
            }
        }
    }
}