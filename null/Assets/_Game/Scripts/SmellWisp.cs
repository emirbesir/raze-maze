using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(ParticleSystem))]
public class SmellWisp : MonoBehaviour
{
    private NavMeshAgent agent;
    private ParticleSystem smellParticles;
    private bool isDissipating = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        smellParticles = GetComponent<ParticleSystem>();
    }

    public void Initialize(Vector3 targetPosition, float speed, float lifetime)
    {
        agent.speed = speed;
        agent.acceleration = 100f;
        agent.angularSpeed = 360f;
        agent.stoppingDistance = 0.5f;

        agent.SetDestination(targetPosition);

        StartCoroutine(LifetimeRoutine(lifetime));
    }

    private void Update()
    {
        // Check if we reached the cheese
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            Dissipate();
        }
    }

    private IEnumerator LifetimeRoutine(float time)
    {
        yield return new WaitForSeconds(time);
        Dissipate();
    }

    private void Dissipate()
    {
        if (isDissipating) return;
        isDissipating = true;

        StopAllCoroutines();
        smellParticles.Stop();
        Destroy(gameObject, 0.5f); 
    }
}