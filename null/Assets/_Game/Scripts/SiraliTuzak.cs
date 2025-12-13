using UnityEngine;
using System.Collections;

public class SiraliTuzak : MonoBehaviour
{
    [Header("Ayarlar")]
    public GameObject[] cubuklar;       // Hareket edecek çubuklarý buraya sýrayla at
    public float siraylaBekleme = 0.5f; // Her çubuk arasýndaki tetiklenme süresi (Dalga hýzý)
    public float asagidaKalmaSuresi = 1f; // Çubuk ne kadar süre "çökük" kalacak?
    public float hareketHizi = 5f;      // Ýnip kalkma hýzý

    [Header("Hareket Yönü")]
    public Vector3 cokmeYonu = new Vector3(0, -2, 0); // Varsayýlan: 2 birim aþaðý iner

    private void Start()
    {
        // Oyun baþlayýnca döngüyü baþlat
        StartCoroutine(TuzakDongusu());
    }

    // Sonsuz döngüyü yöneten ana komutan
    IEnumerator TuzakDongusu()
    {
        while (true)
        {
            // Listeye eklediðin her çubuk için sýrayla iþlem yap
            for (int i = 0; i < cubuklar.Length; i++)
            {
                if (cubuklar[i] != null)
                {
                    StartCoroutine(CubuguOynat(cubuklar[i]));
                }
                // Bir sonraki çubuða geçmeden önce azýcýk bekle (Dalga efekti burasý)
                yield return new WaitForSeconds(siraylaBekleme);
            }

            // Tüm dalga bittikten sonra yeni dalga baþlamadan önce biraz bekle
            yield return new WaitForSeconds(2f);
        }
    }

    // Tek bir çubuðun inip kalkma iþini yapan iþçi
    IEnumerator CubuguOynat(GameObject cubuk)
    {
        Vector3 baslangicPoz = cubuk.transform.position;
        Vector3 hedefPoz = baslangicPoz + cokmeYonu;

        // 1. AÞAÐI ÝN (ÇÖKME)
        while (Vector3.Distance(cubuk.transform.position, hedefPoz) > 0.01f)
        {
            cubuk.transform.position = Vector3.MoveTowards(cubuk.transform.position, hedefPoz, Time.deltaTime * hareketHizi);
            yield return null;
        }

        // 2. BEKLE
        yield return new WaitForSeconds(asagidaKalmaSuresi);

        // 3. YUKARI ÇIK (GERÝ GELME)
        while (Vector3.Distance(cubuk.transform.position, baslangicPoz) > 0.01f)
        {
            cubuk.transform.position = Vector3.MoveTowards(cubuk.transform.position, baslangicPoz, Time.deltaTime * hareketHizi);
            yield return null;
        }
    }
}