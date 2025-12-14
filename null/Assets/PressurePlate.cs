using System;
using System.Collections;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private Transform plateTransform;
    private Vector3 initialPosition;

    public event EventHandler OnPressed;
    public event EventHandler OnReleased;

    private int _objectsOnPlate = 0;

    private void Start()
    {
        initialPosition = plateTransform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        _objectsOnPlate++;
        
        if (_objectsOnPlate == 1)
        {   
            StartCoroutine(PressPlate());
            OnPressed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _objectsOnPlate--;
        
        if (_objectsOnPlate == 0)
        {
            plateTransform.localPosition = initialPosition;
            OnReleased?.Invoke(this, EventArgs.Empty);
        }
    }

    private IEnumerator PressPlate()
    {
        Vector3 initialPosition = plateTransform.localPosition;
        Vector3 pressedPosition = initialPosition + new Vector3(0, -0.1f, 0);
        float elapsedTime = 0f;
        float duration = 0.2f;

        while (elapsedTime < duration)
        {
            plateTransform.localPosition = Vector3.Lerp(initialPosition, pressedPosition, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        plateTransform.localPosition = pressedPosition;
    }
}
