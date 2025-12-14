using UnityEngine;

public class CharacterPush : MonoBehaviour
{
    [SerializeField] private float pushForce = 2f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;

        // Skip if no rigidbody or if it's kinematic
        if (rb == null || rb.isKinematic)
            return;

        Vector3 forceDir = hit.transform.position - transform.position;
        forceDir.y = 0;
        forceDir.Normalize();

        // Apply force
        rb.AddForceAtPosition(forceDir * pushForce, transform.position, ForceMode.Impulse);
    }
}