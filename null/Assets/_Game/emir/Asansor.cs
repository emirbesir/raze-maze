using UnityEngine;

public class Asansor : MonoBehaviour
{
    [Header("Ayarlar")]
    public Transform noktaA; // Baþlangýç noktasý
    public Transform noktaB; // Bitiþ noktasý
    public float hiz = 3f;   // Ne kadar hýzlý gitsin?

    private Vector3 hedef;

    void Start()
    {
        // Ýlk baþta B noktasýna doðru yola çýksýn
        hedef = noktaB.position;
    }

    void Update()
    {
      
        transform.position = Vector3.MoveTowards(transform.position, hedef, hiz * Time.deltaTime);

        
        if (Vector3.Distance(transform.position, hedef) < 0.1f)
        {
         
            if (hedef == noktaA.position)
                hedef = noktaB.position;
            else
                hedef = noktaA.position;
        }
    }

  

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
          
            other.transform.SetParent(this.transform);
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
         
            other.transform.SetParent(null);
        }
    }
}