using UnityEngine;

public class Lokva : MonoBehaviour
{
    public float trajanjeUsporavanja = 1f;
    public ParticleSystem prskanje;
    public AudioClip zvuk;

    private void OnTriggerEnter(Collider other)
    {
        KonjKretanje konj = other.GetComponentInParent<KonjKretanje>();
        if (konj != null && zvuk != null && UpraviteljIgre.instanca != null)
        {
            UpraviteljIgre.instanca.PustiZvuk(zvuk);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        KonjKretanje konj = other.GetComponentInParent<KonjKretanje>();
        if (konj != null)
        {
            konj.Uspori(trajanjeUsporavanja);
            konj.UpadniULokvu();
            if (prskanje != null)
            {
                prskanje.transform.position = konj.transform.position;
                prskanje.Emit(3);
            }
        }
    }
}