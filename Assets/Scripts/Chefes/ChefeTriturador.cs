using System.Collections;
using UnityEngine;

public class ChefeTriturador : ChefeBase, IParteDoChefeOuvinte
{
    [Header("Triturador")]
    public Sprite spriteEspiando;
    [Header("Triturador")]
    public Sprite spriteLevantado;
    [Header("Triturador")]
    public Sprite spriteAberto;
    [Header("Triturador")]
    public Sprite spriteAtordoado;
    [Header("Triturador")]
    public Sprite spriteCansado;
    [Header("Triturador")]
    public Sprite spriteBravo;
    public Projetil prefabOsso;
    public Projetil prefabSerra;
    public Chutavel prefabPimenta;
    public Transform torneira;
    public Rolha rolha;
    public BoxCollider2D boca;     // boca (só "come" quando está aberta)
    public BoxCollider2D cabeca;
    public BoxCollider2D caixaDoCorpo; // corpo (machuca)

    public float escondidoY = 0.2f;
    public float levantadoY = 2.2f;
    public float altoY = 4.2f;

    bool sugando, atordoado, cansado;
    float forcaSuccao = 8f;
    float raloX;

    protected override void Awake()
    {
        vidaMaxima = 5;
        base.Awake();
        raloX = transform.position.x;
    }

    protected override IEnumerator Luta()
    {
        rolha.DefinirBalanco(false);
        while (!Derrotado)
        {
            if (Vida > 3) yield return EtapaPimenta();
            else if (Vida > 1) yield return EtapaLaminas();
            else yield return EtapaRolha();
        }
    }

    void FixedUpdate()
    {
        if (!sugando || !JogadorVivo || Derrotado) return;
        float dx = raloX - JogadorX;
        // suga mais forte de perto
        float k = Mathf.Clamp01(1f - Mathf.Abs(dx) / 22f) * 0.6f + 0.4f;
        if (jogador.Estado != EstadoDoJogador.Segurado) jogador.SomarVento(new Vector2(Mathf.Sign(dx) * forcaSuccao * k, 0));
        if (Random.value < 0.5f)
        {
            var de = new Vector3(raloX - Mathf.Sign(dx) * Random.Range(3f, 14f), chaoY + Random.Range(0.3f, 4f));
            Efeitos.Risco(de, new Vector2(Mathf.Sign(raloX - de.x) * 10f, -1f), new Color(1, 1, 1, 0.45f));
        }
    }

    IEnumerator EtapaPimenta()
    {
        yield return MoverPara(escondidoY, spriteEspiando, 0.3f);
        yield return new WaitForSeconds(0.9f);
        yield return MoverPara(levantadoY, spriteLevantado, 0.25f);
        yield return CuspirOssos(3);
        SoltarPimenta();
        yield return Sugar(4.5f);
        if (!atordoado) yield return MoverPara(escondidoY, spriteEspiando, 0.3f);
    }

    void SoltarPimenta()
    {
        var p = Instantiate(prefabPimenta, torneira.position + new Vector3(Random.Range(-1f, 1f), -0.5f), Quaternion.identity);
        p.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(Random.Range(-1f, 1f) * 6f + (JogadorX < raloX ? -5f : 5f), 2f);
        GerenciadorDeAudio.Tocar("respingo", 1.4f, 0.5f);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("CHUTE A PIMENTA NA BOCA DELE!", new Color(1f, 0.4f, 0.3f), 1.6f);
    }

    IEnumerator Sugar(float tempo)
    {
        corpo.sprite = spriteAberto;
        sugando = true;
        GerenciadorDeAudio.Tocar("suga");
        for (float t = 0; t < tempo && sugando; t += Time.deltaTime)
        {
            if (Mathf.Repeat(t, 1.1f) < Time.deltaTime) GerenciadorDeAudio.Tocar("suga", 1f, 0.6f);
            // engoliu uma pimenta?
            var acertos = Physics2D.OverlapBoxAll(boca.bounds.center, boca.bounds.size, 0);
            foreach (var h in acertos)
            {
                var chute = h.GetComponent<Chutavel>();
                if (chute == null) continue;
                Destroy(chute.gameObject);
                sugando = false;
                yield return Atordoado();
                yield break;
            }
            yield return null;
        }
        sugando = false;
        corpo.sprite = spriteLevantado;
    }

    IEnumerator Atordoado()
    {
        atordoado = true;
        GerenciadorDeAudio.Tocar("fogo");
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ARDEEEU! PISA NA CABEÇA!", new Color(1f, 0.4f, 0.3f), 1.6f);
        yield return MoverPara(altoY, spriteAtordoado, 0.2f);
        for (float t = 0; t < 3.8f && atordoado; t += Time.deltaTime)
        {
            if (Random.value < 0.3f) Efeitos.Pedacos(transform.position + Vector3.up * (altoY + 0.5f), new Color(1f, 0.5f, 0.2f), 1);
            yield return null;
        }
        atordoado = false;
        yield return MoverPara(escondidoY, spriteEspiando, 0.4f);
    }

    IEnumerator EtapaLaminas()
    {
        yield return MoverPara(altoY, spriteBravo, 0.4f);
        GerenciadorDeAudio.Tocar("serra");
        yield return new WaitForSeconds(0.4f);
        Atirar(prefabSerra, transform.position + new Vector3(-2f, 0.6f), new Vector2(-9f, 4f));
        Atirar(prefabSerra, transform.position + new Vector3(2f, 0.6f), new Vector2(9f, 4f));
        yield return new WaitForSeconds(0.8f);
        yield return CuspirOssos(Vida == 2 ? 4 : 3);
        yield return Sugar(1.6f);
        // cansado: língua de fora, dá pra atropelar
        cansado = true;
        corpo.sprite = spriteCansado;
        GerenciadorDeAudio.Tocar("gelatina_treme", 0.5f);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELE CANSOU! MACH 2 NELE!", new Color(1f, 0.85f, 0.3f), 1.4f);
        for (float t = 0; t < 2.6f && cansado; t += Time.deltaTime) yield return null;
        cansado = false;
        if (!Derrotado) yield return MoverPara(levantadoY, spriteLevantado, 0.3f);
    }

    IEnumerator EtapaRolha()
    {
        yield return MoverPara(levantadoY, spriteAberto, 0.3f);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("A ROLHA! SUBA NELA E TAMPE O RALO!", new Color(0.6f, 0.9f, 1f), 2.5f);
        rolha.DefinirBalanco(true);
        forcaSuccao = 5f;
        while (!Derrotado)
        {
            sugando = true;
            corpo.sprite = spriteAberto;
            yield return new WaitForSeconds(2.2f);
            sugando = false;
            corpo.sprite = spriteLevantado;
            // atira ossos em quem está na rolha
            yield return CuspirOssos(2);
            yield return new WaitForSeconds(0.6f);
        }
    }

    // a rolha avisa quando cai
    public bool TentarPlugar(Vector3 posRolha)
    {
        if (Vida > 1 || Derrotado || Mathf.Abs(posRolha.x - raloX) > 2.6f) return false;
        sugando = false;
        Acertar(1, "TAMPADO!");
        return true;
    }

    IEnumerator CuspirOssos(int quantidade)
    {
        corpo.sprite = spriteAberto;
        for (int i = 0; i < quantidade; i++)
        {
            var de = transform.position + Vector3.up * 2.5f;
            var alvo = jogador.transform.position + Vector3.right * Random.Range(-3f, 3f);
            alvo.x = PertoDeMim(alvo.x);
            Atirar(prefabOsso, de, ArcoAte(de, alvo, 1.1f, 9.81f * 3f));
            GerenciadorDeAudio.Tocar("chute", 0.7f, 0.6f);
            yield return new WaitForSeconds(0.35f);
        }
        corpo.sprite = spriteLevantado;
    }

    IEnumerator MoverPara(float localY, Sprite sprite, float tempo)
    {
        if (sprite) corpo.sprite = sprite;
        Vector3 a = corpo.transform.localPosition, b = new Vector3(0, localY - levantadoY);
        for (float t = 0; t < tempo; t += Time.deltaTime)
        {
            corpo.transform.localPosition = Vector3.Lerp(a, b, t / tempo);
            yield return null;
        }
        corpo.transform.localPosition = b;
        caixaDoCorpo.enabled = localY > escondidoY + 0.5f;
    }

    public void AoTocarParte(ParteDoChefe parte, ControleDoJogador p)
    {
        if (Derrotado || p.Estado == EstadoDoJogador.Morto || ApanhouAgora) return;
        bool emCima = p.transform.position.y > cabeca.bounds.center.y - 0.2f && p.Velocidade.y <= 1f;
        if (parte.nomeDaParte == "cabeca" && atordoado && emCima)
        {
            p.Quicar(17f);
            atordoado = false;
            Acertar(1, "BONK!");
            return;
        }
        bool atropelo = (p.Estado == EstadoDoJogador.Mach || p.Estado == EstadoDoJogador.Deslize) && p.NivelMach >= 2;
        if (cansado && (atropelo || (p.Estado == EstadoDoJogador.PancadaNoChao && emCima)))
        {
            cansado = false;
            p.Lancar(new Vector2(-Mathf.Sign(raloX - JogadorX) * 9f, 12f), 0);
            Acertar(1, "ATROPELADO!");
            return;
        }
        if (parte.nomeDaParte == "boca" && sugando)
        {
            // nhac
            p.LevarDano(transform.position);
            p.Lancar(new Vector2(Mathf.Sign(JogadorX - raloX) * 10f, 16f), 0);
            GerenciadorDeAudio.Tocar("pisada", 0.6f);
            return;
        }
        if (atordoado || cansado) return;
        if (parte.nomeDaParte != "boca") p.LevarDano(transform.position);
    }

    protected override IEnumerator SequenciaDeDerrota()
    {
        GerenciadorDeAudio.PararMusica();
        rolha.DefinirBalanco(false);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("TAMPADO!", new Color(0.6f, 0.9f, 1f), 2.5f);
        corpo.sprite = spriteAtordoado;
        for (float t = 0; t < 1.5f; t += Time.deltaTime)
        {
            corpo.transform.localPosition = new Vector3(Mathf.Sin(t * 70f) * 0.1f, corpo.transform.localPosition.y);
            if (Random.value < 0.25f) Efeitos.Anel(transform.position + new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(1f, 3f)), new Color(0.8f, 0.95f, 1f, 0.8f));
            yield return null;
        }
        GerenciadorDeAudio.Tocar("chefe_morre");
        yield return MoverPara(-3f, spriteAtordoado, 0.8f);
        corpo.enabled = false;
        yield return Terminar();
    }
}
