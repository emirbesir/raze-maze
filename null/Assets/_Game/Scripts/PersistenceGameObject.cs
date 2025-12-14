using UnityEngine;

public class PersistenceGameObject : MonoBehaviour
{
    private void Awake()
    {
        if (FindObjectsOfType<PersistenceGameObject>().Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        
        DontDestroyOnLoad(gameObject);
    }
}
