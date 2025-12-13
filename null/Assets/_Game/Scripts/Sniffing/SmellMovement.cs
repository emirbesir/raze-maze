using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SmellMovement : MonoBehaviour
{
    [SerializeField] private float smellSpeed = 10f;
    [SerializeField] private float smellLifeTime = 2f;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform targetTransform;
    
    private NavMeshAgent navMeshAgent;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        if (navMeshAgent != null && targetTransform != null && playerTransform != null)
        {   
            transform.position = playerTransform.position;
            StartCoroutine(SetMovementTarget());
        }
    }

    private void Update()
    {
        if (navMeshAgent == null || targetTransform == null) return;

        navMeshAgent.Move(transform.forward * smellSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetTransform.position) < 0.5f)
        {
            StopAllCoroutines();
            gameObject.SetActive(false);
        }
    }

    private IEnumerator SetMovementTarget()
    {
        navMeshAgent.speed = smellSpeed;
        navMeshAgent.SetDestination(targetTransform.position);

        yield return new WaitForSeconds(smellLifeTime);

        gameObject.SetActive(false);
    }
}
