using System.Collections;
using UnityEngine;

// rolha da pia pendurada numa corrente
[RequireComponent(typeof(Rigidbody2D))]
public class Rolha : MonoBehaviour
{
    public ChefeTriturador chefe;
    public Transform pivo;
    public SpriteRenderer corrente;
    public float comprimento = 6f;
    public float anguloBalanco = 55f;
    public float periodo = 3.4f;

    public Vector2 Velocidade { get; private set; }

    Rigidbody2D rb;
    bool balancando, caindo;
    float t, mistura;
    Vector3 posDescanso;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        posDescanso = transform.position;
    }

    public void DefinirBalanco(bool ligado)
    {
        balancando = ligado;
    }

    void FixedUpdate()
    {
        if (caindo) { Velocidade = Vector2.zero; return; }
        if (balancando) t += Time.fixedDeltaTime;
        float ang = balancando ? Mathf.Sin(t * Mathf.PI * 2f / periodo) * anguloBalanco * Mathf.Deg2Rad : 0f;
        Vector2 alvo = (Vector2)pivo.position + new Vector2(Mathf.Sin(ang), -Mathf.Cos(ang)) * comprimento;
        mistura = Mathf.MoveTowards(mistura, balancando ? 1f : 0f, Time.fixedDeltaTime * 0.7f);
        alvo = Vector2.Lerp(posDescanso, alvo, Mathf.SmoothStep(0, 1, mistura));
        Velocidade = (alvo - rb.position) / Time.fixedDeltaTime;
        rb.MovePosition(alvo);
        AtualizarCorrente();
    }

    void AtualizarCorrente()
    {
        if (corrente == null) return;
        Vector2 a = pivo.position, b = transform.position;
        corrente.transform.position = (a + b) / 2f;
        corrente.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg + 90f);
        corrente.size = new Vector2(corrente.size.x, Vector2.Distance(a, b));
        corrente.enabled = !caindo;
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (caindo || !balancando) return;
        var p = outro.GetComponent<ControleDoJogador>();
        if (p == null || p.Estado != EstadoDoJogador.PancadaNoChao) return;
        StartCoroutine(Soltar(p));
    }

    IEnumerator Soltar(ControleDoJogador p)
    {
        caindo = true;
        GerenciadorDeAudio.Tocar("plugue", 0.6f);
        AtualizarCorrente();
        float vy = 0;
        while (transform.position.y > chefe.chaoY + 0.6f)
        {
            vy -= 60f * Time.deltaTime;
            transform.position += Vector3.up * vy * Time.deltaTime;
            yield return null;
        }
        CameraSegueJogador.Tremer(0.25f, 0.2f);
        GerenciadorDeAudio.Tocar("pancada");
        if (chefe.TentarPlugar(transform.position))
        {
            transform.position = new Vector3(transform.position.x, chefe.chaoY + 0.3f);
            yield break;
        }
        // errou o ralo: quica e volta pra corrente
        Efeitos.OndaDeChoque(transform.position);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ERROU O RALO! ESPERE ELA BALANÇAR EM CIMA DELE", new Color(0.6f, 0.9f, 1f), 1.8f);
        yield return new WaitForSeconds(1.5f);
        Vector3 de = transform.position;
        Vector3 para = (Vector3)(Vector2)pivo.position + Vector3.down * comprimento;
        for (float k = 0; k < 1f; k += Time.deltaTime / 0.8f)
        {
            transform.position = Vector3.Lerp(de, para, k);
            yield return null;
        }
        t = 0;
        caindo = false;
    }
}
