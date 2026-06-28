using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class KontrolVideo : MonoBehaviour
{
    [Header("Komponen Utama")]
    public VideoPlayer mesinVideo;
    public Slider sliderWaktu;

    [Header("Tombol UI")]
    public GameObject ikonPlay;
    public GameObject ikonPause;

    private bool sedangDigeser = false;

    void Start()
    {
        // Asumsi awal: Video otomatis diputar, jadi ikon Pause yang muncul
        if (ikonPlay != null) ikonPlay.SetActive(false);
        if (ikonPause != null) ikonPause.SetActive(true);
    }

    void Update()
    {
        // Jika video sedang jalan dan slider TIDAK sedang digeser oleh siswa,
        // gerakkan slider otomatis mengikuti waktu video.
        if (mesinVideo.frameCount > 0 && !sedangDigeser)
        {
            sliderWaktu.value = (float)(mesinVideo.frame / (double)mesinVideo.frameCount);
        }
    }

    // --- FUNGSI TOMBOL PLAY / PAUSE ---
    public void TekanPlayPause()
    {
        if (mesinVideo.isPlaying)
        {
            mesinVideo.Pause();
            ikonPlay.SetActive(true);
            ikonPause.SetActive(false);
        }
        else
        {
            mesinVideo.Play();
            ikonPlay.SetActive(false);
            ikonPause.SetActive(true);
        }
    }

    // --- FUNGSI TOMBOL STOP ---
    public void TekanStop()
    {
        mesinVideo.Stop();
        mesinVideo.frame = 0; // Kembalikan video ke frame awal
        sliderWaktu.value = 0;
        ikonPlay.SetActive(true);
        ikonPause.SetActive(false);
    }

    // --- FUNGSI SLIDER (DIGESER MANUAL) ---
    // Dipanggil saat siswa mulai menyentuh/menarik slider
    public void MulaiGeserSlider()
    {
        sedangDigeser = true;
    }

    // Dipanggil saat siswa melepaskan tarikan slider
    public void SelesaiGeserSlider()
    {
        // Lompat ke frame sesuai posisi persentase slider
        float frameTujuan = sliderWaktu.value * mesinVideo.frameCount;
        mesinVideo.frame = (long)frameTujuan;
        sedangDigeser = false;
    }
}