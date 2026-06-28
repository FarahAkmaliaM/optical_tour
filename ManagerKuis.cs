using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Menggunakan ini agar cocok dengan objek "angka" milikmu
using UnityEngine.Networking;

public class ManagerKuis : MonoBehaviour
{
    [Header("Daftar Soal")]
    public GameObject[] daftarSoal; 
    private List<GameObject> soalDiacak; 
    private int indeksSoalSekarang = 0;

    [Header("Pop Up Feedback")]
    public GameObject popUpBenar;
    public GameObject popUpSalah;
    public float waktuTungguPopUp = 1.0f; 
    public float durasiAnimasiZoom = 0.2f; 

    [Header("Pengaturan Skor")]
    public int poinBenar = 10;
    public int poinSalah = -2;
    private int skorSiswa = 0;

    [Header("Tampilan Akhir & Database")]
    public GameObject panelHasilAkhir;
    // Diubah menjadi Text biasa agar kamu bisa memasukkan objek "angka"
    public Text teksSkorAkhir; 
    public string URL_DATABASE = "PASTE_URL_KAMU_DI_SINI"; 

    private bool sedangProses = false; 

    void Start()
    {
        if (popUpBenar != null) popUpBenar.SetActive(false);
        if (popUpSalah != null) popUpSalah.SetActive(false);
        if (panelHasilAkhir != null) panelHasilAkhir.SetActive(false);

        AcakSoal();

        foreach (GameObject soal in daftarSoal)
        {
            soal.SetActive(false);
        }
        
        if (soalDiacak.Count > 0)
        {
            soalDiacak[0].SetActive(true);
        }
    }

    void AcakSoal()
    {
        soalDiacak = new List<GameObject>(daftarSoal);
        for (int i = 0; i < soalDiacak.Count; i++)
        {
            GameObject temp = soalDiacak[i];
            int randomIndex = Random.Range(i, soalDiacak.Count);
            soalDiacak[i] = soalDiacak[randomIndex];
            soalDiacak[randomIndex] = temp;
        }
    }

    public void CekJawaban(bool isBenar)
    {
        if (sedangProses) return; 
        StartCoroutine(ProsesJawaban(isBenar));
    }

    private IEnumerator ProsesJawaban(bool isBenar)
    {
        sedangProses = true; 

        GameObject popUpAktif = isBenar ? popUpBenar : popUpSalah;

        if (isBenar) skorSiswa += poinBenar;
        else skorSiswa += poinSalah;

        PlayerPrefs.SetInt("skor", skorSiswa);

        // --- EFEK MUNCUL (ZOOM OUT / MEMBESAR) ---
        popUpAktif.SetActive(true);
        popUpAktif.transform.localScale = Vector3.zero; 

        float waktu = 0;
        while (waktu < durasiAnimasiZoom)
        {
            waktu += Time.deltaTime;
            float skala = waktu / durasiAnimasiZoom;
            popUpAktif.transform.localScale = new Vector3(skala, skala, skala);
            yield return null; 
        }
        popUpAktif.transform.localScale = Vector3.one; 

        yield return new WaitForSeconds(waktuTungguPopUp);

        // --- EFEK HILANG (ZOOM IN / MENGECIL) ---
        waktu = 0;
        while (waktu < durasiAnimasiZoom)
        {
            waktu += Time.deltaTime;
            float skala = 1f - (waktu / durasiAnimasiZoom);
            popUpAktif.transform.localScale = new Vector3(skala, skala, skala);
            yield return null; 
        }
        popUpAktif.transform.localScale = Vector3.zero;
        popUpAktif.SetActive(false);


        soalDiacak[indeksSoalSekarang].SetActive(false);
        indeksSoalSekarang++;

        if (indeksSoalSekarang < soalDiacak.Count)
        {
            soalDiacak[indeksSoalSekarang].SetActive(true);
            sedangProses = false; 
        }
        else
        {
            KuisSelesai();
        }
    }

    private void KuisSelesai()
    {
        Debug.Log("Kuis Selesai! Total Skor: " + skorSiswa);
        
        panelHasilAkhir.SetActive(true);
        if (teksSkorAkhir != null) teksSkorAkhir.text = skorSiswa.ToString();

        StartCoroutine(KirimSkorKeDatabase());
    }

    private IEnumerator KirimSkorKeDatabase()
    {
        string namaSiswa = PlayerPrefs.GetString("NamaPemain", "Siswa Tanpa Nama");

        WWWForm form = new WWWForm();
        form.AddField("nama", namaSiswa);
        form.AddField("skor", skorSiswa.ToString()); 

        UnityWebRequest www = UnityWebRequest.Post(URL_DATABASE, form);
        yield return www.SendWebRequest(); 

        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Skor sukses masuk ke spreadsheet!");
        }
    }
}