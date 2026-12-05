using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Efeitos : MonoBehaviour
{
    static Efeitos instancia;

    [Header("Prefabs")]
    [SerializeField] SpriteRenderer prefabParticula;
    [SerializeField] TextoPixelNoMundo prefabTexto;

    [Header("Sprites das partículas")]
    [SerializeField] Sprite pixel;
    [SerializeField] Sprite circulo;
    [SerializeField] Sprite anel;

    readonly Stack<SpriteRenderer> reserva = new Stack<SpriteRenderer>();

    void Awake()
    {
        instancia = this;
    }
    void OnDestroy() { if (instancia == this) instancia = null; }

    SpriteRenderer Pegar(Sprite s, int ordem)
    {
        SpriteRenderer sr = reserva.Count > 0 ? reserva.Pop() : Instantiate(prefabParticula, transform);
        sr.gameObject.SetActive(true);
        sr.sprite = s;
        sr.sortingOrder = ordem;
        sr.flipX = false;
        sr.transform.localScale = Vector3.one;
        sr.transform.rotation = Quaternion.identity;
        return sr;
    }

    void Largar(SpriteRenderer sr)
    {
        sr.gameObject.SetActive(false);
        reserva.Push(sr);
    }

    IEnumerator Animar(SpriteRenderer sr, Vector3 pos, Vector3 vel, float vidaUtil, Color c, Vector3 escalaDe, Vector3 escalaPara, float gravidade = 0f)
    {
        float t = 0;
        while (t < vidaUtil)
        {
            float k = t / vidaUtil;
            pos += vel * Time.deltaTime;
            vel.y -= gravidade * Time.deltaTime;
            sr.transform.position = pos;
            sr.transform.localScale = Vector3.Lerp(escalaDe, escalaPara, k);
            var col = c; col.a = c.a * (1 - k);
            sr.color = col;
            t += Time.deltaTime;
            yield return null;
        }
        Largar(sr);
    }

    public static void Poeira(Vector3 pos, float dir)
    {
        var i = instancia;
        if (i == null) return;
        for (int n = 0; n < 2; n++)
        {
            var sr = i.Pegar(i.circulo, 5);
            var vel = new Vector3(dir * Random.Range(1f, 3f) + Random.Range(-0.5f, 0.5f), Random.Range(0.3f, 1.2f));
            i.StartCoroutine(i.Animar(sr, pos + new Vector3(0, 0.1f), vel, 0.35f, new Color(1f, 0.97f, 0.9f, 0.8f), Vector3.one * 0.6f, Vector3.one * 0.15f));
        }
    }

    public static void Rastro(SpriteRenderer fonte, Transform visual, Color c)
    {
        var i = instancia;
        if (i == null || fonte == null || fonte.sprite == null) return;
        var sr = i.Pegar(fonte.sprite, fonte.sortingOrder - 1);
        sr.flipX = fonte.flipX;
        var escala = visual.localScale;
        sr.transform.rotation = visual.rotation;
        i.StartCoroutine(i.Animar(sr, visual.position, Vector3.zero, 0.25f, c, escala, escala));
    }

    public static void Anel(Vector3 pos, Color c)
    {
        var i = instancia;
        if (i == null) return;
        var sr = i.Pegar(i.anel, 20);
        i.StartCoroutine(i.Animar(sr, pos, Vector3.zero, 0.3f, c, Vector3.one * 0.3f, Vector3.one * 2.2f));
    }

    public static void OndaDeChoque(Vector3 pos)
    {
        var i = instancia;
        if (i == null) return;
        for (int n = -1; n <= 1; n += 2)
        {
            for (int k = 0; k < 4; k++)
            {
                var sr = i.Pegar(i.circulo, 6);
                var vel = new Vector3(n * Random.Range(3f, 7f), Random.Range(0.5f, 2.5f));
                i.StartCoroutine(i.Animar(sr, pos + Vector3.up * 0.1f, vel, 0.4f, new Color(1f, 0.95f, 0.85f, 0.9f), Vector3.one * 0.8f, Vector3.one * 0.1f, 6f));
            }
        }
    }

    public static void Pedacos(Vector3 pos, Color c, int quantidade = 8)
    {
        var i = instancia;
        if (i == null) return;
        for (int n = 0; n < quantidade; n++)
        {
            var sr = i.Pegar(i.pixel, 15);
            var vel = new Vector3(Random.Range(-6f, 6f), Random.Range(4f, 12f));
            float s = Random.Range(3f, 6f);
            i.StartCoroutine(i.Animar(sr, pos, vel, 0.7f, c, Vector3.one * s, Vector3.one * s * 0.5f, 35f));
        }
    }

    public static void Brilho(Vector3 pos, Color c)
    {
        var i = instancia;
        if (i == null) return;
        for (int n = 0; n < 6; n++)
        {
            var sr = i.Pegar(i.pixel, 15);
            float ang = n * Mathf.PI * 2 / 6f;
            var vel = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang)) * 4f;
            i.StartCoroutine(i.Animar(sr, pos, vel, 0.35f, c, Vector3.one * 3f, Vector3.one));
        }
    }

    // risquinho de vento / vapor / sucção
    public static void Risco(Vector3 pos, Vector2 vel, Color c)
    {
        var i = instancia;
        if (i == null) return;
        var sr = i.Pegar(i.pixel, 4);
        float tam = Mathf.Clamp(vel.magnitude * 0.6f, 2f, 7f);
        sr.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg);
        i.StartCoroutine(i.Animar(sr, pos, vel, 0.35f, c, new Vector3(tam, 1, 1), new Vector3(tam * 0.5f, 1, 1)));
    }

    // texto flutuante
    public static void TextoFlutuante(Vector3 pos, string texto, Color c)
    {
        var i = instancia;
        if (i == null) return;
        var pt = Instantiate(i.prefabTexto, pos, Quaternion.identity, i.transform);
        pt.Definir(texto, c);
        i.StartCoroutine(i.MoverTexto(pt));
    }

    IEnumerator MoverTexto(TextoPixelNoMundo pt)
    {
        float t = 0;
        var p = pt.transform.position;
        while (t < 0.8f && pt != null)
        {
            pt.transform.position = p + Vector3.up * (1.2f * Mathf.Sqrt(t / 0.8f));
            pt.DefinirAlfa(1f - Mathf.Clamp01((t - 0.5f) / 0.3f));
            t += Time.deltaTime;
            yield return null;
        }
        if (pt != null) Destroy(pt.gameObject);
    }
}
