using System.Collections;
using UnityEngine;

public class PlataformaQueRacha : MonoBehaviour
{
    public float atraso = 0.45f;
    public float tempoDeRenascer = 3f;
    public Sprite spriteNormal;
    public Sprite spriteRachado;

    SpriteRenderer sr;
    Collider2D col;
    bool rachando;
    Vector3 inicio;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        inicio = sr.transform.localPosition;
    }

    public void Pisar()
    {
        if (!rachando) StartCoroutine(Rachar());
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (rachando || c.collider.GetComponent<ControleDoJogador>() == null) return;
        if (c.transform.position.y < transform.position.y + 0.3f) return;
        StartCoroutine(Rachar());
    }

    IEnumerator Rachar()
    {
        rachando = true;
        GerenciadorDeAudio.Tocar("rachadura", Random.Range(0.9f, 1.1f), 0.7f);
        sr.sprite = spriteRachado;
        for (float t = 0; t < atraso; t += Time.deltaTime)
        {
            sr.transform.localPosition = inicio + new Vector3(Mathf.Sin(t * 90f) * 0.05f, 0);
            yield return null;
        }
        sr.transform.localPosition = inicio;
        Efeitos.Pedacos(transform.position, new Color(0.75f, 0.92f, 1f), 6);
        col.enabled = false;
        sr.enabled = false;
        yield return new WaitForSeconds(tempoDeRenascer);
        sr.sprite = spriteNormal;
        sr.enabled = true;
        col.enabled = true;
        rachando = false;
    }
}
