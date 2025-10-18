using UnityEngine;

public class Rope : MonoBehaviour
{
    [SerializeField] private Rigidbody2D hook;
    [SerializeField] private GameObject linkGameObject;
    [SerializeField] private Weight weight;
    [SerializeField] private int numberOfLinks;
    [SerializeField] private float distanceBetweenLinks;

    private void Awake()
    {
        GenerateRope();
    }

    private void GenerateRope()
    {
        Rigidbody2D previousRigidBody = hook;
        for (int i = 0; i < numberOfLinks + 1; i++)
        {
            GameObject link = Instantiate(linkGameObject, transform);
            HingeJoint2D joint = link.GetComponent<HingeJoint2D>();
            joint.connectedBody = previousRigidBody;
            previousRigidBody = link.GetComponent<Rigidbody2D>();

            if (i == 0)
            {
                joint.connectedAnchor = Vector2.zero;
                link.GetComponent<Link>().DisableSpriteRenderer();
            }
            else
            {
                joint.connectedAnchor = new Vector2(0.0f, -distanceBetweenLinks);
            }
        }
        weight.ConnectRopeEnd(previousRigidBody);
    }
}
