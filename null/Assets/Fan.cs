using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

public class Fan : MonoBehaviour
{
    [SerializeField] private PressurePlate pressurePlate;
    [SerializeField] private float rotateSpeed = 100f;
    [SerializeField] private Transform fanBlades;
    [SerializeField] private AudioClip fanSound;

    private bool isActive = true;

    private void Start()
    {
        if (fanSound != null)
        AudioManager.Instance.PlayLoopingSFX(fanSound, transform);
    }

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

    private void Update()
    {
        fanBlades.Rotate(Vector3.right, rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isActive)
        {
            GameEvents.RaisePlayerDied();
        }
    }

    private void HandlePlateReleased(object sender, System.EventArgs e)
    {
        if (!isActive)
        {
            StartCoroutine(LerpFanToTargetSpeed(0f, rotateSpeed));
            isActive = true;
        }
    }

    private void HandlePlatePressed(object sender, System.EventArgs e)
    {
        if (isActive)
        {
            StartCoroutine(LerpFanToTargetSpeed(rotateSpeed, 0f));
            isActive = false;
        }
    }

    private IEnumerator LerpFanToTargetSpeed(float initialSpeed, float targetSpeed = 0f)
    {
        float elapsedTime = 0f;
        float duration = 2f;

        while (elapsedTime < duration)
        {
            rotateSpeed = Mathf.Lerp(initialSpeed, targetSpeed, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        rotateSpeed = targetSpeed;
    }
}
