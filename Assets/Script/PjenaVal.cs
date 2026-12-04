using UnityEngine;

public class PjenaVal : MonoBehaviour
{
    public float pomak = 0.6f;
    public float brzina = 1f;
    private Vector3 pocetak;
    private Renderer rend;
    private Color boja;

    void Start()
    {
        pocetak = transform.position;
        rend = GetComponent<Renderer>();
        boja = rend.material.color;
    }

    void Update()
    {
        float val = Mathf.Sin(Time.time * brzina);
        transform.position = pocetak + transform.right * val * pomak;
        Color c = boja;
        c.a = boja.a * (0.6f + 0.4f * val);
        rend.material.color = c;
    }
}