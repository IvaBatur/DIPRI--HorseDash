using UnityEngine;

public class KonjKretanje : MonoBehaviour
{
    public float brzina = 5f;
    public float maksimalnaBrzina = 15f;
    public float ubrzanje = 10f;
    public float brzinaOkretanja = 30f;
    public float silaSkoka = 7f;

    [Header("Provjera tla")]
    public float visinaProvjere = 0.5f;
    public float duljinaProvjere = 1.0f;

    [Header("Zvuk")]
    public AudioSource zvucnikEfekata;
    public AudioClip zvukSkoka;

    [Header("Postavke Realisticnosti Glave")]
    public Transform kostGlave;
    public float jacinaNjihanjaGlave = 2.5f;
    public float brzinaNjihanja = 3f;

    private Rigidbody rb;
    private Animator anim;
    private bool naZemlji = true;
    private float tajmerGlave = 0f;
    private float trenutnaBrzina;
    private float vrijemeSkoka = -10f;
    private float zadnjiDodirTla = -10f;
    private float usporenoDo = 0f;
    private Vector3 zadnjaPozicija;
    private float uLokviDo = 0f;
    private Transform kosti;
    private float pocetnaY;
    private float pomakLokve = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.sleepThreshold = 0f;
        zadnjaPozicija = rb.position;
        anim = GetComponent<Animator>();
        kosti = transform.Find("Horse_001_rig");
        if (kosti != null) pocetnaY = kosti.localPosition.y;
        trenutnaBrzina = brzina;

        if (kostGlave == null && anim != null)
        {
            Transform[] sveKosti = GetComponentsInChildren<Transform>();
            foreach (Transform t in sveKosti)
            {
                if (t.name.ToLower().Contains("head") || t.name.ToLower().Contains("neck"))
                {
                    kostGlave = t;
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && naZemlji == true)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, silaSkoka, rb.linearVelocity.z);
            naZemlji = false;
            vrijemeSkoka = Time.time;

            if (zvucnikEfekata != null && zvukSkoka != null)
            {
                zvucnikEfekata.PlayOneShot(zvukSkoka);
            }
        }
    }

    void FixedUpdate()
    {
        ProvjeriTlo();
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        rb.angularVelocity = Vector3.zero;
        Vector3 pomak = rb.position - zadnjaPozicija;
        float bocno = Vector3.Dot(pomak, transform.right);
        rb.position = rb.position - transform.right * bocno;

        if (naZemlji == false && rb.linearVelocity.y < 0f)
        {
            rb.AddForce(Vector3.down * 15f, ForceMode.Acceleration);
        }

        float naprijed = Input.GetAxis("Vertical");
        float okret = Input.GetAxisRaw("Horizontal");


        if (naprijed != 0 && naZemlji == true)
        {
            Vector3 smjerZrake = transform.forward;

            if (naprijed < 0)
            {
                smjerZrake = -transform.forward;
            }

            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 0.8f, smjerZrake, out hit, 1.6f,
                                ~0, QueryTriggerInteraction.Ignore))
            {
                if (JeLiPodloga(hit.collider) == false)
                {
                    naprijed = 0f;
                    rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                }
            }
        }

        if (naprijed > 0.1f)
        {
            trenutnaBrzina = trenutnaBrzina + ubrzanje * Time.fixedDeltaTime;

            float najveca = maksimalnaBrzina;

            if (Time.time < usporenoDo)
            {
                najveca = maksimalnaBrzina * 0.5f;
            }

            trenutnaBrzina = Mathf.Min(trenutnaBrzina, najveca);
        }
        else
        {
            trenutnaBrzina = brzina;
        }

        transform.Rotate(0, okret * brzinaOkretanja * Time.fixedDeltaTime, 0);
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

        Vector3 kretanje = transform.forward * naprijed * trenutnaBrzina * Time.fixedDeltaTime;

        RaycastHit zidHit;
        if (kretanje.sqrMagnitude > 0f && rb.SweepTest(kretanje.normalized, out zidHit, kretanje.magnitude + 0.05f, QueryTriggerInteraction.Ignore))
        {
            if (JeLiPodloga(zidHit.collider) == false && zidHit.collider.GetComponentInParent<Prepreka>() == null)
            {
                kretanje = Vector3.zero;
            }
        }

        rb.MovePosition(rb.position + kretanje);
        zadnjaPozicija = rb.position + kretanje;

        if (anim != null)
        {
            float stvarnaBrzina = Mathf.Abs(naprijed) * trenutnaBrzina;
            float ciljanaVrijednost = 0f;

            if (stvarnaBrzina > 0.2f)
            {
                ciljanaVrijednost = Mathf.Lerp(1f, 1.5f, stvarnaBrzina / maksimalnaBrzina);
            }

            anim.SetFloat("Vert", ciljanaVrijednost, 0.1f, Time.fixedDeltaTime);
            anim.SetFloat("State", ciljanaVrijednost, 0.1f, Time.fixedDeltaTime);

        }
    }
    public void Uspori(float sekunde)
    {
        usporenoDo = Time.time + sekunde;
    }
    public void UpadniULokvu()
    {
        uLokviDo = Time.time + 0.1f;
    }

    void ProvjeriTlo()
    {
        if (Time.time - vrijemeSkoka < 0.25f)
        {
            naZemlji = false;
            return;
        }

        Vector3 pocetak = transform.position + Vector3.up * visinaProvjere;
        bool zrakaPogodila = Physics.Raycast(pocetak, Vector3.down, duljinaProvjere, ~0, QueryTriggerInteraction.Ignore);
        naZemlji = zrakaPogodila || Time.time - zadnjiDodirTla < 0.15f;
    }

    bool JeLiPodloga(Collider c)
    {
        if (c is TerrainCollider) return true;
        if (c.CompareTag("Staza")) return true;
        return c.gameObject.name.ToLower().Contains("staza");
    }

    void LateUpdate()
    {
        if (kosti != null)
        {
            float cilj = 0f;
            if (Time.time < uLokviDo) cilj = -0.4f;
            pomakLokve = Mathf.Lerp(pomakLokve, cilj, Time.deltaTime * 8f);
            Vector3 p = kosti.localPosition;
            p.y = pocetnaY + pomakLokve;
            kosti.localPosition = p;
        }

        if (kostGlave != null)
        {
            float naprijed = Input.GetAxis("Vertical");
            float okret = Input.GetAxisRaw("Horizontal");

            float klimanjeX = 0f;
            float rotacijaY = 0f;

            if (Mathf.Abs(naprijed) > 0.1f)
            {
                tajmerGlave = tajmerGlave + Time.deltaTime * brzinaNjihanja;
                klimanjeX = Mathf.Sin(tajmerGlave) * jacinaNjihanjaGlave;
            }

            if (Mathf.Abs(okret) > 0.1f)
            {
                rotacijaY = okret * 12f;
            }

            Quaternion ciljanaRotacija = Quaternion.Euler(klimanjeX, rotacijaY, 0);
            kostGlave.localRotation = Quaternion.Slerp(kostGlave.localRotation, kostGlave.localRotation * ciljanaRotacija, Time.deltaTime * 10f);
        }
    }

    
    void OnCollisionStay(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                zadnjiDodirTla = Time.time;
                return;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (naZemlji == true)
        {
            Gizmos.color = Color.green;
        }
        else
        {
            Gizmos.color = Color.red;
        }

        Vector3 pocetak = transform.position + Vector3.up * visinaProvjere;
        Gizmos.DrawLine(pocetak, pocetak + Vector3.down * duljinaProvjere);
    }
}