using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public float pickupRadius = 2f;
    public KeyCode pickupKey = KeyCode.P;
    public KeyCode dropKey = KeyCode.O;

    public Transform itemHoldPosition;
    public Transform playerBody;
    public Transform keyHolder;

    private GameObject heldItem;
    private bool isKey;
    private Collider[] hitColliders;
    private GameObject closedItem;
    private float closestDistance;
    private float distance;
    private void Update()
    {
        if (Input.GetKeyDown(pickupKey))
        {
            TryPickupItem();
        }
        if (Input.GetKeyDown(dropKey))
        {
            DropItem();
        }
    }
    private void TryPickupItem()
    {
        if(heldItem != null)
        {
            return;
        }
        hitColliders = Physics.OverlapSphere(transform.position, pickupRadius);
        closestDistance = pickupRadius;

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("PickupItem"))
            {
                distance = Vector3.Distance(transform.position, hitCollider.transform
                    .position);
                if(distance < closestDistance)
                {
                    closestDistance = distance;
                    closedItem = hitCollider.gameObject;
                }
                isKey = true;
            }
        }
        if(closedItem != null)
        {
            Pickup(closedItem);
        }
    }
    private void Pickup(GameObject item)
    {
        heldItem = item;
        heldItem.GetComponent<Collider>().enabled = false;
        if (heldItem.GetComponent<Rigidbody>())
        {
            heldItem.GetComponent<Rigidbody>().isKinematic = true;
        }
        if (isKey)
        {
            heldItem.transform.SetParent(playerBody);
            heldItem.transform.position = itemHoldPosition.position;
            heldItem.transform.rotation = itemHoldPosition.rotation;
        }
    }
    private void DropItem()
    {
        if(heldItem != null)
        {
            heldItem.GetComponent<Collider>().enabled = true;
            heldItem.transform.position = transform.position + transform.forward;
            if (heldItem.GetComponent<Rigidbody>())
            {
                heldItem.GetComponent<Rigidbody>().isKinematic = true;
            }
            heldItem.transform.SetParent(keyHolder);
            heldItem = null;
            isKey = false;
        }
        else
        {

        }
    }
}
