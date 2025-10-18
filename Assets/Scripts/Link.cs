using UnityEngine;

public class Link : MonoBehaviour
{
    public void DisableSpriteRenderer()
    {
        Transform spriteTransform = this.gameObject.transform.GetChild(0);
        spriteTransform.GetComponent<SpriteRenderer>().enabled = false;
    }
}
