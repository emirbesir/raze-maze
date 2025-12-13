using UnityEngine;

public class FareHareket : MonoBehaviour
{
    [Header("Ayarlar")]
    public float hiz = 5f;
    public float donusHizi = 2f;
    public float ziplamaGucu = 5f;

    [Header("Eksen Tamiri (Buradan Düzelt)")]
    public bool hareketTersMi = true;      // W basýnca geri gidiyorsan bunu aç/kapa
    public bool eksenlerKarisikMi = false; // W basýnca yan gidiyorsan bunu aç/kapa

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. GÝRDÝLERÝ AL
        float yatay = Input.GetAxis("Horizontal"); // A-D
        float dikey = Input.GetAxis("Vertical");   // W-S

        // Eðer "Ters" kutucuðu seçiliyse girdileri -1 ile çarp (Tersine çevir)
        if (hareketTersMi)
        {
            yatay *= -1;
            dikey *= -1;
        }

        // 2. YÖNÜ HESAPLA (Eksen karýþýklýðý varsa right ve forward'ý takas et)
        Vector3 hareketYonu;

        if (eksenlerKarisikMi)
        {
            // Eksenler karýþýksa: Forward yerine Right kullanýyoruz
            hareketYonu = transform.right * dikey + transform.forward * yatay;
            // Not: Normalde dikey (W-S) forward ile çarpýlýr, burada deðiþtirdik.
        }
        else
        {
            // Normal Düzen
            hareketYonu = transform.right * yatay + transform.forward * dikey;
        }

        // 3. HAREKETÝ UYGULA
        rb.velocity = new Vector3(hareketYonu.x * hiz, rb.velocity.y, hareketYonu.z * hiz);

        // 4. MOUSE ÝLE DÖNÜÞ
        float fareX = Input.GetAxis("Mouse X") * donusHizi;
        transform.Rotate(0, fareX, 0);

        // 5. ZIPLAMA
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            rb.AddForce(Vector3.up * ziplamaGucu, ForceMode.Impulse);
        }
    }
}