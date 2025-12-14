using System.Collections;
using UnityEngine;

public class DoubleDoor : MonoBehaviour
{
    [SerializeField] private PressurePlate pressurePlate;

    [Header("Door References")]
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Transform rightDoor;

    [Header("Door Positions")]
    [SerializeField] private Vector3 leftOpenPosition;
    [SerializeField] private Vector3 rightOpenPosition;
    [SerializeField] private Vector3 leftClosedPosition;
    [SerializeField] private Vector3 rightClosedPosition;

    private void OnEnable()
    {
        pressurePlate.OnPressed += HandlePlatePressed;
        pressurePlate.OnReleased += HandlePlateReleased;
    }

    private void OnDisable()
    {
        pressurePlate.OnPressed -= HandlePlatePressed;
        pressurePlate.OnReleased -= HandlePlateReleased;
    }

    private void HandlePlatePressed(object sender, System.EventArgs e)
    {
        StopAllCoroutines();
        StartCoroutine(OpenDoors());
    }

    private void HandlePlateReleased(object sender, System.EventArgs e)
    {
        StopAllCoroutines();
        StartCoroutine(CloseDoors());
    }

    private IEnumerator OpenDoors()
    {
        float elapsedTime = 0f;
        float duration = 1f;

        Vector3 leftStartPos = leftDoor.localPosition;
        Vector3 rightStartPos = rightDoor.localPosition;

        while (elapsedTime < duration)
        {
            leftDoor.localPosition = Vector3.Lerp(leftStartPos, leftOpenPosition, (elapsedTime / duration));
            rightDoor.localPosition = Vector3.Lerp(rightStartPos, rightOpenPosition, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        leftDoor.localPosition = leftOpenPosition;
        rightDoor.localPosition = rightOpenPosition;
    }

    private IEnumerator CloseDoors()
    {
        float elapsedTime = 0f;
        float duration = 1f;

        Vector3 leftStartPos = leftDoor.localPosition;
        Vector3 rightStartPos = rightDoor.localPosition;

        while (elapsedTime < duration)
        {
            leftDoor.localPosition = Vector3.Lerp(leftStartPos, leftClosedPosition, (elapsedTime / duration));
            rightDoor.localPosition = Vector3.Lerp(rightStartPos, rightClosedPosition, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        leftDoor.localPosition = leftClosedPosition;
        rightDoor.localPosition = rightClosedPosition;
    }
}
