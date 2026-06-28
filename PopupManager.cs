using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PopupManager : MonoBehaviour
{
    public GameObject info1;
    public GameObject info2;

    // Fungsi untuk tombol Next
    public void NextPopup()
    {
        info1.SetActive(false); // Sembunyikan pop up saat ini
        info2.SetActive(true);  // Tampilkan pop up berikutnya
    }

    // Fungsi untuk tombol Previous (Pref)
    public void PrevPopup()
    {
        info2.SetActive(false); // Sembunyikan pop up saat ini
        info1.SetActive(true);  // Tampilkan pop up sebelumnya
    }
}
