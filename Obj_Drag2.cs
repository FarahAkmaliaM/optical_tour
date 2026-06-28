using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems; // BARIS INI WAJIB DITAMBAHKAN

public class Obj_Drag2 : MonoBehaviour
{
    public Vector2 SavePosisi;
    public bool IsDiAtasObj;

    Transform SaveObj;
    public int ID;

    // --- TAMBAHAN BARU: Variabel untuk mengunci drag ---
    private bool isBolehDrag = true; 

    void Start()
    {
        SavePosisi = transform.position;
    }

    // --- FUNGSI BARU: Mengecek saat pertama kali objek diklik/disentuh ---
    private void OnMouseDown()
    {
        isBolehDrag = true; // Reset status setiap kali disentuh baru

        if (EventSystem.current != null)
        {
            // 1. Cek Sentuhan Jari (Untuk HP Android)
            if (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began)
            {
                if (EventSystem.current.IsPointerOverGameObject(Input.touches[0].fingerId))
                {
                    isBolehDrag = false; // Terhalang UI! Kunci objeknya.
                }
            }
            // 2. Cek Klik Mouse (Untuk di Unity Editor / PC)
            else if (EventSystem.current.IsPointerOverGameObject())
            {
                isBolehDrag = false; // Terhalang UI! Kunci objeknya.
            }
        }
    }

    private void OnMouseDrag()
    {
        // Jika terhalang UI saat pertama diklik, jangan jalankan kode drag di bawah ini
        if (!isBolehDrag) return; 

        Vector2 Pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = Pos;
    }

    private void OnMouseUp()
    {
        // Jika terhalang UI saat pertama diklik, jangan jalankan kode drop di bawah ini
        if (!isBolehDrag) return;

        if (IsDiAtasObj)
        {
            int ID_TempatDrop = SaveObj.GetComponent<Tempat_Drop2>().ID;

            if (ID == ID_TempatDrop)
            {
                // 1. Jadikan anak dari keranjang (agar rapi di Hierarchy)
                transform.SetParent(SaveObj);
                
                // Kode posisi acak dan mengecil sudah dihapus.
                // Objek sekarang akan otomatis diam tepat di posisi kamu melepaskan mouse!

                // 2. Matikan collider agar tidak bisa ditarik lagi
                GetComponent<Collider2D>().enabled = false;

                // 3. Munculkan Pop Up Benar
                GameManager2.Instance.TampilkanPopUp(true);

                // 4. Cek game selesai
                CekGameSelesai();
            }
            else
            {
                // Jika salah keranjang
                transform.position = SavePosisi;
                GameManager2.Instance.TampilkanPopUp(false);
                GameManager2.Instance.LoseLife(); 
            }
        }
        else
        {
            // Jika dilepas di luar keranjang
            transform.position = SavePosisi;
            GameManager2.Instance.TampilkanPopUp(false);
            GameManager2.Instance.LoseLife();
        }
    }

    private void OnTriggerStay2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = true;
            SaveObj = trig.gameObject.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = false;
        }
    }

    private void CekGameSelesai()
    {
        Obj_Drag2[] semuaObjek = FindObjectsOfType<Obj_Drag2>();
        bool semuaSelesai = true;

        foreach (Obj_Drag2 obj in semuaObjek)
        {
            if (obj.GetComponent<Collider2D>().enabled == true)
            {
                semuaSelesai = false;
                break; 
            }
        }

        if (semuaSelesai)
        {
            GameManager2.Instance.GameSuccess(); 
        }
    }
}