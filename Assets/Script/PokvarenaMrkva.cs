using UnityEngine;

public class PokvarenaMrkva : MonoBehaviour
{
    public float brzinaRotacije = 100f;
    public float trajanjeUsporavanja = 5f;
    public AudioClip zvuk;

    void Update()
    {
        transform.Rotate(0, brzinaRotacije * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        KonjKretanje konj = other.GetComponentInParent<KonjKretanje>();

        if (konj != null)
        {
            konj.Uspori(trajanjeUsporavanja);

            if (UpraviteljIgre.instanca != null)
            {
                UpraviteljIgre.instanca.PustiZvuk(zvuk);
            }

            Destroy(gameObject);
        }
    }
}