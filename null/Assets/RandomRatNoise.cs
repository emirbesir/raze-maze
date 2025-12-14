using System.Collections;
using UnityEngine;

public class RandomRatNoise : MonoBehaviour
{
    [SerializeField] private AudioClip[] ratNoises;
    [SerializeField] private float minDelay = 5f;
    [SerializeField] private float maxDelay = 15f;

    private void Start()
    {
        StartCoroutine(PlayRandomRatNoises());
    }

    private IEnumerator PlayRandomRatNoises()
    {
        while (true)
        {
            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);

            if (ratNoises.Length > 0)
            {
                int randomIndex = Random.Range(0, ratNoises.Length);
                AudioClip selectedClip = ratNoises[randomIndex];
                AudioManager.Instance.PlaySFX(selectedClip);
            }
        }
    }
}
