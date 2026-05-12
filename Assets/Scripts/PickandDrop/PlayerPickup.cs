using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public float pickupRadius = 2f;
    public KeyCode pickupKey = KeyCode.P;
    public KeyCode dropKey = KeyCode.O;

    public Transform itemHoldPosition;
    public Transform itemHoldPosition1;
    public Transform itemHoldPosition2;
    public Transform playerBody;
    public Transform keyHolder;

    private GameObject heldItem;
    [SerializeField] private bool isKey;
    [SerializeField] private bool isRifle;
    private Collider[] hitColliders;
    private GameObject closedItem;
    private float closestDistance;
    private float distance;
    [Header("Audio")]
    public AudioClip pickupSound;
    public AudioClip dropSound;
    private AudioSource audioSource;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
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
                isRifle = false;
            }
            else if (hitCollider.CompareTag("Rifle"))
            {
                distance = Vector3.Distance(transform.position, hitCollider.transform
                    .position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closedItem = hitCollider.gameObject;
                }
                isKey = false;
                isRifle = true;
            }
            else if (hitCollider.CompareTag("OtherObjects"))
            {
                distance = Vector3.Distance(transform.position, hitCollider.transform
                    .position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closedItem = hitCollider.gameObject;
                }

                VillianAI villianAI = FindAnyObjectByType<VillianAI>();
                if(villianAI != null)
                {
                    villianAI.OnsoundHeard(transform.position);
                }

                isKey = false;
                isRifle = false;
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
            Debug.Log("Key Picked Up");
        }
        else if (isRifle)
        {
            heldItem.transform.SetParent(playerBody);
            heldItem.transform.position = itemHoldPosition1.position;
            heldItem.transform.rotation = itemHoldPosition1.rotation;
            Debug.Log("Key Picked Up");
        }
        else
        {
            heldItem.transform.SetParent(playerBody);
            heldItem.transform.position = itemHoldPosition2.position;
            heldItem.transform.rotation = itemHoldPosition2.rotation;
            Debug.Log("Key Picked Up");
        }
        PlaySound(pickupSound);
    }
    private void DropItem()
    {
        if(heldItem != null)
        {
            heldItem.GetComponent<Collider>().enabled = true;
            heldItem.transform.position = transform.position + transform.forward;
            if (heldItem.GetComponent<Rigidbody>())
            {
                heldItem.GetComponent<Rigidbody>().isKinematic = false;
            }
            heldItem.transform.SetParent(keyHolder);
            heldItem = null;
            isKey = false;
            isRifle = false;
            PlaySound(dropSound);
        }
        else
        {

        }
    }
    private void PlaySound(AudioClip clip)
    {
        if(clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
