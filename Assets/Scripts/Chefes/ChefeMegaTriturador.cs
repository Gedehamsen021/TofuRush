using System.Collections;
using UnityEngine;

public class ChefeMegaTriturador : ChefeBase, IParteDoChefeOuvinte
{
    [Header("Mega Triturador")]
    public Sprite[] quadrosCorrendo;
    public Sprite spriteAberto;
    public Sprite spriteAssustado;
    public Sprite spriteDano;
    public SpriteRenderer lingua;
    public SpriteRenderer linguaCaindo;
    public Vector2 deslocBoca = new Vector2(2.1f, 4.5f);
    public BoxCollider2D gatilhoDaLingua;
    public Projetil prefabLata; // lata que rola
    public Projetil prefabOnda; // onda de lixo do pisão
    public OrbeDeMach prefabOrbe;
    public Gaveta portaoDeEntrada;
    public Gaveta portaoDeSaida;
    public float inicioDaArenaX = 200f;
    public float fimDaArenaX = 236f;
    public float lixeiraX = 344f;
    public SpriteRenderer tampaDaLixeira;
    public Sprite tampaAberta;
    public Sprite tampaFechada;

    enum Etapa { Perseguicao, Arena, Fuga, Fim }
    Etapa etapa = Etapa.Perseguicao;
    float velocidade, atordoar, tempoDoQuadro;
    bool linguaSaindo, linguaNoChao, cornered;
    float olhando = 1f;
    int orbesFora;

    protected override void Awake()
    {
        vidaMaxima = 9;
        base.Awake();
        lingua.gameObject.SetActive(false);
        if (linguaCaindo) linguaCaindo.gameObject.SetActive(false);
    }

    protected override void Start()
    {
        base.Start();
        portaoDeEntrada.Abrir();
        if (tampaDaLixeira) tampaDaLixeira.sprite = tampaAberta;
    }

    protected override IEnumerator Luta()
    {
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELE VOLTOU! CORRA!", new Color(1f, 0.35f, 0.3f), 2f);
        yield return Perseguir();
        yield return LutaNaArena();
        yield return Fugir();
    }

    protected override void Update()
    {
        base.Update();
        if (etapa == Etapa.Fim || Derrotado) return;
        if (corpo.sprite == null || (System.Array.IndexOf(quadrosCorrendo, corpo.sprite) >= 0))
        {
            tempoDoQuadro += Time.deltaTime * Mathf.Max(4f, velocidade);
            corpo.sprite = quadrosCorrendo[(int)(tempoDoQuadro * 0.5f) % quadrosCorrendo.Length];
        }
        corpo.flipX = olhando < 0;
    }

    IEnumerator Perseguir()
    {
        etapa = Etapa.Perseguicao;
        olhando = 1f;
        while (JogadorX < inicioDaArenaX + 3f)
        {
            if (atordoar > 0) { atordoar -= Time.deltaTime; yield return null; continue; }
            float progresso = Mathf.InverseLerp(0, inicioDaArenaX, transform.position.x);
            float vao = JogadorX - transform.position.x;
            velocidade = Mathf.Lerp(9f, 12.5f, progresso);
            if (vao > 22f) velocidade = 17f;
            if (JogadorVivo) transform.position += Vector3.right * velocidade * Time.deltaTime;
            // engoliu?
            if (JogadorVivo && vao < 2.2f && Mathf.Abs(jogador.transform.position.y - chaoY) < 5f)
            {
                if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ENGOLIDO!", new Color(1f, 0.35f, 0.3f), 1.5f);
                GerenciadorDeAudio.Tocar("pisada", 0.5f);
                jogador.Matar();
            }
            if (Random.value < 0.08f) CameraSegueJogador.Tremer(0.06f, 0.05f);
            yield return null;
        }
    }

    public void PanelaAcertou()
    {
        if (etapa != Etapa.Perseguicao) return;
        Acertar(1, "NA BOCA!");
        corpo.sprite = spriteDano;
        StartCoroutine(Empurrao(-14f, 0.5f));
        atordoar = 1.3f;
    }

    IEnumerator Empurrao(float dx, float tempo)
    {
        Vector3 a = transform.position, b = a + Vector3.right * dx;
        for (float t = 0; t < tempo; t += Time.deltaTime)
        {
            transform.position = Vector3.Lerp(a, b, t / tempo) + Vector3.up * Mathf.Sin(t / tempo * Mathf.PI) * 2f;
            yield return null;
        }
        transform.position = b;
        corpo.sprite = quadrosCorrendo[0];
    }

    protected override void AoJogadorRenascer(Vector3 em)
    {
        if (etapa == Etapa.Perseguicao) transform.position = new Vector3(em.x - 16f, chaoY);
    }

    IEnumerator LutaNaArena()
    {
        etapa = Etapa.Arena;
        velocidade = 0;
        portaoDeEntrada.Fechar();
        yield return PularPara(fimDaArenaX - 7f, 7f, 1.1f);
        olhando = -1f;
        corpo.sprite = spriteAberto;
        GerenciadorDeAudio.Tocar("chefe_ruge");
        yield return new WaitForSeconds(0.5f);
        // inspira... e come o medidor de Mach
        GerenciadorDeAudio.Tocar("suga");
        for (float t = 0; t < 1.4f; t += Time.deltaTime)
        {
            if (JogadorVivo) jogador.SomarVento(new Vector2(4f * Mathf.Sign(transform.position.x - JogadorX), 0));
            Efeitos.Risco(transform.position + new Vector3(Random.Range(-12f, -2f), Random.Range(1f, 5f)), new Vector2(12f, 0), new Color(1, 1, 1, 0.5f));
            yield return null;
        }
        GerenciadorDeAudio.Tocar("roubo");
        jogador.DefinirMachMaximo(0);
        if (HUD.Instancia != null) HUD.Instancia.DefinirLimiteDoMach(0, true);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELE COMEU SEU MACH!!", new Color(1f, 0.35f, 0.3f), 2.5f);
        CameraSegueJogador.Tremer(0.2f, 0.4f);
        corpo.sprite = quadrosCorrendo[0];
        yield return new WaitForSeconds(1f);

        while (Vida > 3 || jogador.MachMaximo < 3)
        {
            if (Vida > 3)
            {
                int r = Random.Range(0, 3);
                if (r == 0) yield return Pisotear();
                else if (r == 1) yield return ChuvaDeLixo(4);
                yield return AtaqueDeLingua();
            }
            yield return new WaitForSeconds(0.4f);
        }
    }

    IEnumerator Pisotear()
    {
        float alvo = Mathf.Clamp(JogadorX, inicioDaArenaX + 4f, fimDaArenaX - 4f);
        yield return PularPara(alvo, 6f, 0.9f);
        CameraSegueJogador.Tremer(0.35f, 0.3f);
        Efeitos.OndaDeChoque(transform.position);
        GerenciadorDeAudio.Tocar("pancada", 0.6f);
        Atirar(prefabOnda, transform.position + new Vector3(-2.2f, 0.3f), new Vector2(-1, 0));
        Atirar(prefabOnda, transform.position + new Vector3(2.2f, 0.3f), new Vector2(1, 0));
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator ChuvaDeLixo(int quantidade)
    {
        corpo.sprite = spriteAberto;
        for (int i = 0; i < quantidade; i++)
        {
            var de = transform.position + Vector3.up * 4f;
            // mira em cima do jogador, com um pouco de erro
            var alvo = jogador.transform.position + Vector3.right * Random.Range(-1.5f, 1.5f);
            alvo.x = PertoDeMim(alvo.x);
            var lata = Atirar(prefabLata, de, ArcoAte(de, alvo, 1f, 9.81f * 3f));
            if (lata) lata.rola = false;
            GerenciadorDeAudio.Tocar("chute", 0.6f, 0.6f);
            yield return new WaitForSeconds(0.3f);
        }
        corpo.sprite = quadrosCorrendo[0];
    }

    IEnumerator AtaqueDeLingua()
    {
        olhando = DirecaoDoJogador;
        corpo.sprite = spriteAberto;
        GerenciadorDeAudio.Tocar("gelatina_treme", 0.5f);
        yield return new WaitForSeconds(0.6f);
        linguaSaindo = true;
        float alcanceDaBoca = deslocBoca.x + 1.2f;
        float tamMax = olhando > 0 ? fimDaArenaX - transform.position.x - alcanceDaBoca - 1f : transform.position.x - inicioDaArenaX - alcanceDaBoca - 1f;
        tamMax = Mathf.Max(3f, tamMax);
        GerenciadorDeAudio.Tocar("plugue", 0.5f);
        if (linguaCaindo)
        {
            linguaCaindo.gameObject.SetActive(true);
            for (float t = 0; t < 0.15f; t += Time.deltaTime) { DefinirQueda(t / 0.15f); yield return null; }
            DefinirQueda(1f);
        }
        // ...e depois desliza pelo chão até o Tofu
        lingua.gameObject.SetActive(true);
        for (float t = 0; t < 0.25f; t += Time.deltaTime) { DefinirLingua(Mathf.Lerp(0.5f, tamMax, t / 0.25f)); yield return null; }
        DefinirLingua(tamMax);
        linguaSaindo = false;
        linguaNoChao = true;
        CameraSegueJogador.Tremer(0.15f, 0.15f);
        for (float t = 0; t < 1.9f && linguaNoChao; t += Time.deltaTime) yield return null;
        linguaNoChao = false;
        for (float t = 0; t < 0.3f; t += Time.deltaTime) { DefinirLingua(Mathf.Lerp(tamMax, 0.5f, t / 0.3f)); yield return null; }
        lingua.gameObject.SetActive(false);
        if (linguaCaindo)
        {
            for (float t = 0; t < 0.12f; t += Time.deltaTime) { DefinirQueda(1f - t / 0.12f); yield return null; }
            linguaCaindo.gameObject.SetActive(false);
        }
        corpo.sprite = quadrosCorrendo[0];
    }

    // pedaço que sai da boca e encosta no chão
    void DefinirQueda(float k)
    {
        Vector2 boca = (Vector2)transform.position + new Vector2(olhando * deslocBoca.x, deslocBoca.y);
        Vector2 chao = new Vector2(transform.position.x + olhando * (deslocBoca.x + 1.2f), chaoY + 0.35f);
        Vector2 fim = Vector2.Lerp(boca, chao, k);
        linguaCaindo.transform.position = (boca + fim) / 2f;
        Vector2 d = fim - boca;
        linguaCaindo.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        linguaCaindo.size = new Vector2(Mathf.Max(0.1f, d.magnitude), linguaCaindo.size.y);
    }

    void DefinirLingua(float tam)
    {
        float inicioX = transform.position.x + olhando * (deslocBoca.x + 1.2f);
        lingua.transform.position = new Vector3(inicioX + olhando * tam / 2f, chaoY + 0.25f);
        lingua.size = new Vector2(tam, lingua.size.y);
        lingua.flipX = olhando < 0;
        gatilhoDaLingua.size = new Vector2(tam, 1.2f);
    }

    IEnumerator Fugir()
    {
        etapa = Etapa.Fuga;
        olhando = 1f;
        corpo.sprite = spriteAssustado;
        GerenciadorDeAudio.Tocar("alarme");
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("AGORA É VOCÊ QUEM PERSEGUE! MACH 3 NELE!", new Color(1f, 0.85f, 0.3f), 2.5f);
        portaoDeSaida.Abrir();
        yield return new WaitForSeconds(1f);
        corpo.sprite = quadrosCorrendo[0];
        float tempoDoArremesso = 1.5f;
        while (!Derrotado)
        {
            if (atordoar > 0) { atordoar -= Time.deltaTime; yield return null; continue; }
            float vao = transform.position.x - JogadorX;
            if (!cornered)
            {
                velocidade = vao > 24f ? 9f : vao < 8f ? 17.5f : 15f;
                transform.position += Vector3.right * velocidade * Time.deltaTime;
                if (transform.position.x >= lixeiraX - 5f) { cornered = true; corpo.sprite = spriteAssustado; if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ENCURRALADO!", new Color(1f, 0.85f, 0.3f), 1.5f); }
                tempoDoArremesso -= Time.deltaTime;
                if (tempoDoArremesso <= 0 && vao < 30f)
                {
                    tempoDoArremesso = Vida == 1 ? 1.1f : 1.6f;
                    Atirar(prefabLata, transform.position + new Vector3(-2f, 0.5f), new Vector2(-6f, 3f));
                }
            }
            else
            {
                velocidade = 0;
                // encurralado
                yield return new WaitForSeconds(1.2f);
                if (Derrotado) yield break;
                if (Vida > 1 && Random.value < 0.6f) yield return InvestidaDesesperada();
            }
            yield return null;
        }
    }

    IEnumerator InvestidaDesesperada()
    {
        olhando = -1f;
        corpo.sprite = spriteAberto;
        GerenciadorDeAudio.Tocar("chefe_ruge", 1.2f, 0.7f);
        yield return new WaitForSeconds(0.5f);
        corpo.sprite = quadrosCorrendo[0];
        float volta = transform.position.x - 16f;
        while (transform.position.x > volta) { velocidade = 18f; transform.position += Vector3.left * 18f * Time.deltaTime; yield return null; }
        olhando = 1f;
        while (transform.position.x < lixeiraX - 5f) { transform.position += Vector3.right * 12f * Time.deltaTime; yield return null; }
        corpo.sprite = spriteAssustado;
    }

    public void AoTocarParte(ParteDoChefe parte, ControleDoJogador p)
    {
        if (Derrotado || p.Estado == EstadoDoJogador.Morto || ApanhouAgora) return;
        if (parte.nomeDaParte == "lingua")
        {
            if (linguaNoChao && p.DeuPancada)
            {
                linguaNoChao = false;
                p.Quicar(14f, false);
                if (Acertar(1, "AAAI!")) CuspirOrbe();
            }
            else if (linguaSaindo) p.LevarDano(lingua.transform.position);
            return;
        }
        if (etapa == Etapa.Fuga)
        {
            bool atropelo = (p.Estado == EstadoDoJogador.Mach || p.Estado == EstadoDoJogador.Deslize) && p.NivelMach >= 3;
            if (atropelo)
            {
                p.Lancar(new Vector2(-6f, 10f), 0);
                Acertar(1, Vida <= 1 ? null : "ATROPELADO!");
                if (!Derrotado) { corpo.sprite = spriteDano; atordoar = 0.8f; StartCoroutine(Empurrao(cornered ? 0f : 6f, 0.4f)); }
                return;
            }
            if (p.Estado == EstadoDoJogador.Mach && p.NivelMach < 3)
            {
                p.Lancar(new Vector2(-8f, 8f), 0);
                if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("SÓ MACH 3!", new Color(1f, 0.85f, 0.3f), 1f);
                return;
            }
            if (velocidade > 12f || cornered && velocidade > 0) p.LevarDano(transform.position);
            return;
        }
        if (etapa == Etapa.Perseguicao) { p.Matar(); return; }
        p.LevarDano(transform.position);
    }

    void CuspirOrbe()
    {
        orbesFora++;
        var orbe = Instantiate(prefabOrbe, transform.position + Vector3.up * 3f, Quaternion.identity);
        orbe.CuspirEm(jogador, jogador.MachMaximo + 1);
    }

    IEnumerator PularPara(float x, float altura, float tempo)
    {
        Vector3 a = transform.position, b = new Vector3(x, chaoY);
        for (float t = 0; t < tempo; t += Time.deltaTime)
        {
            float k = t / tempo;
            transform.position = Vector3.Lerp(a, b, k) + Vector3.up * altura * 4f * k * (1 - k);
            yield return null;
        }
        transform.position = b;
        CameraSegueJogador.Tremer(0.3f, 0.25f);
        GerenciadorDeAudio.Tocar("pancada", 0.6f);
    }

    protected override IEnumerator SequenciaDeDerrota()
    {
        etapa = Etapa.Fim;
        GerenciadorDeAudio.PararMusica();
        corpo.sprite = spriteDano;
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("LIXO NO LIXO!", new Color(1f, 0.85f, 0.3f), 3f);
        GerenciadorDeAudio.Tocar("chefe_morre");
        // voa girando pra dentro da lixeira
        Vector3 a = transform.position, b = new Vector3(lixeiraX, chaoY + 2f);
        for (float t = 0; t < 1.1f; t += Time.deltaTime)
        {
            float k = t / 1.1f;
            transform.position = Vector3.Lerp(a, b, k) + Vector3.up * 8f * 4f * k * (1 - k);
            corpo.transform.localRotation = Quaternion.Euler(0, 0, -k * 720f);
            yield return null;
        }
        corpo.enabled = false;
        if (tampaDaLixeira) tampaDaLixeira.sprite = tampaFechada;
        GerenciadorDeAudio.Tocar("gaveta", 1.2f);
        CameraSegueJogador.Tremer(0.4f, 0.4f);
        Efeitos.Pedacos(b, new Color(0.6f, 0.65f, 0.7f), 16);
        yield return new WaitForSeconds(0.8f);
        jogador.DefinirMachMaximo(3);
        if (HUD.Instancia != null) HUD.Instancia.DefinirLimiteDoMach(3, false);
        yield return Terminar();
    }
}
