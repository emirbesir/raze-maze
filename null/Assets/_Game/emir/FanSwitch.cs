using UnityEngine;

public class FanSwitch : MonoBehaviour
{
    [Header("Baðlantýlar")]
    public GameObject fanSistemi; 
    public Transform dugmeGorseli; 

    private bool basildiMi = false;

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player") && !basildiMi)
        {
            ButonaBas();
        }
    }

    void ButonaBas()
    {
        basildiMi = true;

        
        if (fanSistemi != null)
        {
            fanSistemi.SetActive(false);
            Debug.Log("Pervane Kapandý!");
        }

        
        if (dugmeGorseli != null)
        {
            dugmeGorseli.localPosition -= new Vector3(0, 0.05f, 0);
            dugmeGorseli.GetComponent<Renderer>().material.color = Color.green; 
        }
    }
}