using UnityEngine;

public class Trap : MonoBehaviour
{
    private Vector3 baslangicNoktasi;
    private GameObject oyuncu;

    void Start()
    {
      
        oyuncu = GameObject.FindGameObjectWithTag("Player");

        if (oyuncu != null)
        {
          
            baslangicNoktasi = oyuncu.transform.position;
        }
        else
        {
            Debug.LogError("HATA: Sahnede 'Player' tag'ine sahip obje bulunamadý!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Tuzaða çarpan þey Oyuncu mu?
        if (other.CompareTag("Player"))
        {
            Sifirla();
        }
    }

    void Sifirla()
    {
       
        CharacterController cc = oyuncu.GetComponent<CharacterController>();

        if (cc != null)
        {
            
            cc.enabled = false;
            oyuncu.transform.position = baslangicNoktasi;
            cc.enabled = true;
        }
        else
        {
            oyuncu.transform.position = baslangicNoktasi;
        }
    }
}