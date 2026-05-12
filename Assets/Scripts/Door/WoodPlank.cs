using UnityEngine;

public class WoodPlank : MonoBehaviour
{
    public float fallForce = 2f;
    private bool isFalling = false;
    private static int fallenPlankCount = 0;

    private void Update()
    {
        if (isFalling)
        {
            Rigidbody rb = gameObject.AddComponent<Rigidbody>();
            rb.AddForce(transform.forward * fallForce, ForceMode.Impulse);
            isFalling = false;
            fallenPlankCount++;
            if(fallenPlankCount >= 2)
            {

            }
        }
    }
    public void MakeFall()
    {
        isFalling = true;
    }
}
