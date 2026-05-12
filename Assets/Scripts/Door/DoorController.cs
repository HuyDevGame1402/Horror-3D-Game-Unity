using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Animator animator;
    public Transform player;
    public float dectectionDistance = 3f;
    public LayerMask playerLayer;
    private bool isPlayerNear = false;
    public string keyLayerName = "";
    private RaycastHit hit;
    private Vector3 directionToPlayer;
    private bool playerHasKey;

    public AudioClip audioClip;
    private AudioSource audioSource;

    private void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = player.gameObject.GetComponent<AudioSource>();
    }
    private void Update()
    {
        CheckPlayerDistance();
        if(isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            OnDoorButtonPress();
        }
    }
    private void CheckPlayerDistance()
    {
        directionToPlayer = player.position - transform.position;
        if (Physics.Raycast(transform.position, directionToPlayer, out hit, 
            dectectionDistance, playerLayer))
        {
            if(hit.transform == player)
            {
                isPlayerNear = true;
                return;
            }
        }
        isPlayerNear = false;
    }
    private void OpenDoor()
    {
        if(animator != null)
        {
            if (!string.IsNullOrEmpty(keyLayerName))
            {
                playerHasKey = false;
                foreach(Transform key in player)
                {
                    if(key.gameObject.layer == LayerMask.NameToLayer(keyLayerName))
                    {
                        playerHasKey = true;
                        break;
                    }
                }
                if (!playerHasKey)
                {
                    return;
                }
            }
            animator.SetTrigger("Open");
            PlaySound(audioClip);
        }
    }
    public void OnDoorButtonPress()
    {
        OpenDoor();
    }
    private void PlaySound(AudioClip clip)
    {
        if(clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
