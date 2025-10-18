using UnityEngine;

public class Weight : MonoBehaviour
{
    [SerializeField] private float distanceToRopeEnd;

    public void ConnectRopeEnd(Rigidbody2D rigidBody2D)
    {
        HingeJoint2D joint = this.gameObject.AddComponent<HingeJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedBody = rigidBody2D;
        joint.anchor = Vector2.zero;
        joint.connectedAnchor = new Vector2(0f, -distanceToRopeEnd);
    }
}
