using UnityEngine;

public class MoreValovi : MonoBehaviour
{
    public float brzina = 0.02f;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        float pomak = Time.time * brzina;
        rend.material.mainTextureOffset = new Vector2(pomak, pomak * 0.5f);
    }
}