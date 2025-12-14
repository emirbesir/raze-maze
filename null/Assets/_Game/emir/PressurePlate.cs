using UnityEngine;
using UnityEngine.Events; // Inspector'da olay tanýmlamak için gerekli

public class PressurePlate : MonoBehaviour
{
    [Header("Ayarlar")]
    // Plakaya kimler basabilir? (Tag isimleri)
    public string[] allowedTags = { "Player", "Box" };

    [Header("Olaylar")]
    public UnityEvent OnPressed;  // Basýlýnca ne olsun?
    public UnityEvent OnReleased; // Býrakýlýnca ne olsun?

    // Plakanýn üstünde kaç obje var? (Hem oyuncu hem kutu basarsa saçmalamasýn diye)
    private int objectsOnPlate = 0;

    // Görsel hareket için baþlangýç pozisyonu
    private Vector3 initialPos;

    void Start()
    {
        initialPos = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Çarpan þeyin Tag'i izin verilenler listesinde var mý?
        if (CheckTags(other.tag))
        {
            objectsOnPlate++;

            // Eðer plakaya basan ÝLK þeyse çalýþtýr (0'dan 1'e çýktýysa)
            if (objectsOnPlate == 1)
            {
                OnPressed.Invoke();
                Debug.Log("Plaka Aktif!");

                // Görsel efekt: Plakayý biraz aþaðý göm
                transform.position = initialPos - new Vector3(0, 0.05f, 0);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (CheckTags(other.tag))
        {
            objectsOnPlate--;

            // Güvenlik: Sayý eksiye düþmesin
            if (objectsOnPlate < 0) objectsOnPlate = 0;

            // Eðer plakanýn üstünde KÝMSE KALMADIYSA çalýþtýr
            if (objectsOnPlate == 0)
            {
                OnReleased.Invoke();
                Debug.Log("Plaka Pasif!");

                // Görsel efekt: Plakayý yukarý kaldýr
                transform.position = initialPos;
            }
        }
    }

    // Tag kontrol fonksiyonu
    private bool CheckTags(string targetTag)
    {
        foreach (string tag in allowedTags)
        {
            if (tag == targetTag) return true;
        }
        return false;
    }
}