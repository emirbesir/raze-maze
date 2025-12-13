using UnityEngine;

public class AutoSniff : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject sniffWispPrefab;

    [Header("Balancing")]
    [SerializeField] private float baseSniffInterval = 5f;
    [SerializeField] private float minSniffInterval = 2f;
    [SerializeField] private float reductionPerUpgrade = 0.5f;
    [Header("Wisp Settings")]
    [SerializeField] private float wispSpeed = 10f;
    [SerializeField] private float wispLifeTime = 5f;

    private Transform spawnPoint;
    private float timer;

    private void Start()
    {
        spawnPoint = InputUtils.MainCamera.transform;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            PerformSniff();
            ResetTimer();
        }
    }

    private void PerformSniff()
    {
        GameObject target = FindTargetCheese();

        if (target != null)
        {
            GameObject wispObj = Instantiate(sniffWispPrefab, spawnPoint.position, Quaternion.identity);

            SmellWisp wispScript = wispObj.GetComponent<SmellWisp>();
            if (wispScript != null)
            {
                wispScript.Initialize(target.transform.position, wispSpeed, wispLifeTime);
            }
        }
    }

    private void ResetTimer()
    {
        float reduction = UpgradeManager.Instance.SniffLevel * reductionPerUpgrade;
        float nextInterval = Mathf.Max(minSniffInterval, baseSniffInterval - reduction);

        timer = nextInterval + Random.Range(0f, 0.5f);
    }

    private GameObject FindTargetCheese()
    {
        GameObject[] cheeses = GameObject.FindGameObjectsWithTag("Cheese");
        GameObject target = null;
        int highestWeight = int.MinValue;

        foreach (var cheese in cheeses)
        {
            Cheese cheeseScript = cheese.GetComponent<Cheese>();
            if (cheeseScript != null)
            {
                if (cheeseScript.Weight > highestWeight)
                {
                    highestWeight = cheeseScript.Weight;
                    target = cheese;
                }
            }
        }
        return target;
    }
}