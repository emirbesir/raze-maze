using UnityEngine;
using System.Collections;

public class HareketliPlaka : MonoBehaviour
{
    [Header("Ayarlar")]
    public Transform hedefNokta;
    public float hareketHizi = 5f; 
    public float beklemeSuresi = 1f; 

    private Vector3 baslangicPozisyonu;
    private bool hareketEdiyorMu = false;

    void Start()
    {
       
        baslangicPozisyonu = transform.position;
    }

    
    void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player") && !hareketEdiyorMu)
        {
           
            StartCoroutine(GidipGel());
        }
    }

    IEnumerator GidipGel()
    {
        hareketEdiyorMu = true;
        Vector3 hedefPozisyon = hedefNokta.position;

        
        while (Vector3.Distance(transform.position, hedefPozisyon) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, hedefPozisyon, hareketHizi * Time.deltaTime);
            yield return null; //
        }

        yield return new WaitForSeconds(beklemeSuresi);

        
        while (Vector3.Distance(transform.position, baslangicPozisyonu) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, baslangicPozisyonu, hareketHizi * Time.deltaTime);
            yield return null;
        }

       
        hareketEdiyorMu = false;
    }
}