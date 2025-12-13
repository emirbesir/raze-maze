using UnityEngine;
using System.Collections;

public class YanipSonenPlatform : MonoBehaviour
{
    [Header("Parkur Ritmi")]
    public float aktifKalmaSuresi = 3.0f; // 3 saniye üzerinde durabilirsin (Rahat süre)
    public float kapaliKalmaSuresi = 2.0f; // 2 saniye yok olur (Hýzlýca geri gelir)

    [Header("Kaos Ayarý")]
    public bool rastgeleBaslasin = true; // Ýþaretliyse hepsi farklý zamanlarda yanýp söner
    public float maksimumGecikme = 2.0f; // En fazla kaç saniye fark olsun?

    private MeshRenderer goruntu;
    private Collider fizik;

    void Start()
    {
        goruntu = GetComponent<MeshRenderer>();
        fizik = GetComponent<Collider>();

        // Parkurun "doðal" durmasý için baþlangýçta rastgele bir süre bekletiyoruz
        float gecikme = rastgeleBaslasin ? Random.Range(0f, maksimumGecikme) : 0f;

        StartCoroutine(YanipSonDongusu(gecikme));
    }

    IEnumerator YanipSonDongusu(float baslangicGecikmesi)
    {
        // 1. Önce rastgele belirlenen süre kadar bekle (Sadece oyun baþýnda 1 kere)
        yield return new WaitForSeconds(baslangicGecikmesi);

        while (true)
        {
            // --- AÇIL (GÜVENLÝ) ---
            Goster(true);
            yield return new WaitForSeconds(aktifKalmaSuresi);

            // --- KAPAN (TEHLÝKE) ---
            Goster(false);
            yield return new WaitForSeconds(kapaliKalmaSuresi);
        }
    }

    // Kod tekrarý olmasýn diye tek fonksiyonda topladým
    void Goster(bool durum)
    {
        goruntu.enabled = durum;
        fizik.enabled = durum;
    }
}