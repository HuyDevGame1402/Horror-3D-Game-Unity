using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class VillianAI : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    public float moveSpeed = 3.5f;
    public Transform startPosition;
    private Vector3 soundLocation;
    public bool isReturing = false;
    private bool isChasing = false;
    private bool isAttacking = false;
    private bool isWaiting = false;
    private bool isDead = false;
    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.speed = moveSpeed;
    }
    private void Update()
    {
        if (isReturing)
        {
            ReturnToStart();
        }
    }
    public void OnsoundHeard(Vector3 location)
    {
        if (isDead) return;
        soundLocation = location;
        isReturing = false;
        isChasing = false;
        isAttacking = false;
        isWaiting = false;
        MoveToSoundLocation();
    }
    private void MoveToSoundLocation()
    {
        navMeshAgent.SetDestination(soundLocation);
        if(Vector3.Distance(transform.position, soundLocation) <= navMeshAgent.stoppingDistance)
        {
            StartCoroutine(WaitBeforeReturning());
        }
    }
    private IEnumerator WaitBeforeReturning()
    {
        isWaiting = true;
        yield return new WaitForSeconds(10f);
        isWaiting = false;
        isReturing = true;
    }

    private void ReturnToStart()
    {
        navMeshAgent.SetDestination(startPosition.position);
        if (Vector3.Distance(transform.position, startPosition.position) <= navMeshAgent.stoppingDistance)
        {
            isReturing = false;
        }
    }
}
