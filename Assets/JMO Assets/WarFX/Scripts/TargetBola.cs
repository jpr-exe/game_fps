using UnityEngine;
using System.Collections;

public class TargetBola : MonoBehaviour
{
    private Renderer renderBola;
    private Collider colliderBola;

    void Start()
    {
        renderBola = GetComponent<Renderer>();
        colliderBola = GetComponent<Collider>();
        AcakWarna();
        PindahPosisiAman(); 
    }

    public void AcakWarna()
    {
        Color warnaAcak = new Color(Random.Range(0.2f, 1f), Random.Range(0.2f, 1f), Random.Range(0.2f, 1f));
        renderBola.material.color = warnaAcak;
    }

    public void KenaTembak()
    {
        StartCoroutine(ProsesMenghilang());
    }

    IEnumerator ProsesMenghilang()
    {
        renderBola.enabled = false;
        colliderBola.enabled = false;
        yield return new WaitForSeconds(5f);
        PindahPosisiAman();
        AcakWarna();
        renderBola.enabled = true;
        colliderBola.enabled = true;
    }

    void PindahPosisiAman()
    {
        bool posisiAman = false;
        Vector3 posisiBaru = Vector3.zero;
        int batasPercobaan = 20; 
        while (!posisiAman && batasPercobaan > 0) {
            float acakX = Random.Range(-20f, 20f); // Kiri ke kanan
            float acakY = Random.Range(1f, 20f);    // Bawah ke atas
            float acakZ = Random.Range(-20f, 20f);  // Jarak dari pemain ke depan
            
            posisiBaru = new Vector3(acakX, acakY, acakZ);

            if (!Physics.CheckSphere(posisiBaru, 1.5f)) {
                posisiAman = true; 
            }
            batasPercobaan--;
        }
        transform.position = posisiBaru;
    }
}