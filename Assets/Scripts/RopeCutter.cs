using UnityEngine;
using UnityEngine.InputSystem;

public class RopeCutter : MonoBehaviour
{
    [SerializeField] LayerMask layerMask;
    [SerializeField] bool destroyHookAndLink = false;

    private float waitDurationToCutParent = 1f;

    private void Update()
    {
        if (GameInput.Instance.IsCutActionPressed())
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mouseWorldPosition.z = 0.0f;

            // Get all hits. We do not use layerMask here as the z-axis position of hook and link is same. Therefore, they are both identified.
            RaycastHit2D[] hits = Physics2D.RaycastAll(mouseWorldPosition, Vector2.zero);
            if (hits.Length > 0)
            {
                // Sort by SpriteRenderer sorting order (visual top)
                System.Array.Sort(hits, (a, b) =>
                {
                    var aRenderer = a.collider.gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>();
                    var bRenderer = b.collider.gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>();
                    int aOrder = aRenderer ? aRenderer.sortingOrder : 0;
                    int bOrder = bRenderer ? bRenderer.sortingOrder : 0;
                    return bOrder.CompareTo(aOrder);
                });

                // Get the layer index of the first (top) object
                int layerIndex = hits[0].collider.gameObject.layer;

                // Check if layer index is included in the layerMask value
                bool isInMask = (layerMask.value & (1 << layerIndex)) != 0;
                if (isInMask)
                {
                    // destroy just the cut link
                    Destroy(hits[0].collider.gameObject);

                    // destroy the links and hook from the parent
                    Transform parent = hits[0].transform.parent;
                    if (destroyHookAndLink)
                    {
                        // destroy hook and other links in the parent object
                        Destroy(parent.gameObject, waitDurationToCutParent);
                    }
                    else
                    {
                        // destroy other links in the parent object
                        foreach (Transform child in parent)
                        {
                            if (child.gameObject.layer == layerIndex)
                            {
                                Destroy(child.gameObject, waitDurationToCutParent);
                            }
                        }
                    }
                }
            }
        }
    }
}
