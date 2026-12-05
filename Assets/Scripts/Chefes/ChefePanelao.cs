using System.Collections;
using UnityEngine;

public class ChefePanelao : ChefeBase, IParteDoChefeOuvinte
{
    [Header("Panelão")]
    public Sprite spriteParado;
    [Header("Panelão")]
    public Sprite spritePulo;
    [Header("Panelão")]
    public Sprite spriteApito;
    [Header("Panelão")]
    public Sprite spriteDano;
    public Transform ponteiro; // ponteiro do manômetro
    public AreaDeVento colunaDeVapor;
    public Perigo jatoEsquerdo;
    public Perigo jatoDireito;
    public GameObject avisoJatoEsquerdo;
    public GameObject avisoJatoDireito;
    public Projetil prefabGrao;
    public float[] queimadorX = { 8, 16, 24, 32 };

    public float larguraDoVapor = 6f;

    float pressao;
    bool apitando;
    float semDano;
    Vector2 tamanhoOriginalDoVapor, deslocOriginalDoVapor;

    protected override void Awake()
    {
        vidaMaxima = 3;
        base.Awake();
        colunaDeVapor.gameObject.SetActive(false);
        DefinirJatos(false, false);
    }

    protected override IEnumerator Luta()
    {
        while (!Derrotado)
        {
            yield return PularProQueimador();
            int jatos = Vida == 3 ? 1 : 2;
            for (int i = 0; i < jatos && pressao < 1f; i++) yield return JatosLaterais();
            if (Vida <= 2 && pressao < 1f) yield return EspalharGraos(Vida == 1 ? 7 : 5);
            if (pressao >= 1f) yield return Apitar();
            yield return new WaitForSeconds(0.3f);
        }
    }

    protected override void Update()
    {
        base.Update();
        if (semDano > 0) semDano -= Time.deltaTime;
        if (!comecou || Derrotado) return;
        if (!apitando)
        {
            bool pegandoFogo = false;
            foreach (var x in queimadorX) if (Mathf.Abs(transform.position.x - x) < 1f) pegandoFogo = true;
            float taxa = (Vida == 3 ? 0.07f : Vida == 2 ? 0.09f : 0.12f) * (pegandoFogo ? 1.8f : 1f);
            pressao = Mathf.Min(1f, pressao + taxa * Time.deltaTime);
        }
        // ponteiro treme quando está no vermelho
        float tremor = pressao > 0.8f ? Mathf.Sin(Time.time * 50f) * 6f : 0f;
        ponteiro.localRotation = Quaternion.Euler(0, 0, 70f - pressao * 140f + tremor);
    }

    IEnumerator PularProQueimador()
    {
        float alvo = queimadorX[Random.Range(0, queimadorX.Length)];
        if (Mathf.Abs(alvo - transform.position.x) < 1f) alvo = queimadorX[(System.Array.IndexOf(queimadorX, alvo) + 2) % queimadorX.Length];
        corpo.sprite = spritePulo;
        yield return new WaitForSeconds(0.35f);
        Vector3 a = transform.position, b = new Vector3(alvo, chaoY);
        float tempo = 0.8f;
        for (float t = 0; t < tempo; t += Time.deltaTime)
        {
            float k = t / tempo;
            transform.position = Vector3.Lerp(a, b, k) + Vector3.up * 5f * 4f * k * (1 - k);
            yield return null;
        }
        transform.position = b;
        corpo.sprite = spriteParado;
        GerenciadorDeAudio.Tocar("pancada", 0.7f);
        CameraSegueJogador.Tremer(0.25f, 0.25f);
        Efeitos.OndaDeChoque(transform.position);
        pressao = Mathf.Min(1f, pressao + 0.1f);
        yield return new WaitForSeconds(0.5f);
    }

    IEnumerator JatosLaterais()
    {
        bool esquerda = JogadorX < transform.position.x || Vida == 1;
        bool direita = JogadorX > transform.position.x || Vida == 1;
        if (avisoJatoEsquerdo) avisoJatoEsquerdo.SetActive(esquerda);
        if (avisoJatoDireito) avisoJatoDireito.SetActive(direita);
        GerenciadorDeAudio.Tocar("vapor", 1.3f, 0.5f);
        // fumacinha avisando antes do jato
        for (float t = 0; t < 0.6f; t += Time.deltaTime)
        {
            if (Random.value < 0.4f)
            {
                if (esquerda) Efeitos.Risco(jatoEsquerdo.transform.position + new Vector3(2.5f, Random.Range(-0.3f, 0.3f)), new Vector2(-3, 1), new Color(1, 1, 1, 0.5f));
                if (direita) Efeitos.Risco(jatoDireito.transform.position + new Vector3(-2.5f, Random.Range(-0.3f, 0.3f)), new Vector2(3, 1), new Color(1, 1, 1, 0.5f));
            }
            yield return null;
        }
        if (avisoJatoEsquerdo) avisoJatoEsquerdo.SetActive(false);
        if (avisoJatoDireito) avisoJatoDireito.SetActive(false);
        DefinirJatos(esquerda, direita);
        GerenciadorDeAudio.Tocar("vapor");
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            if (esquerda) Efeitos.Risco(jatoEsquerdo.transform.position + new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(-0.3f, 0.3f)), new Vector2(-10, 0), new Color(1, 1, 1, 0.7f));
            if (direita) Efeitos.Risco(jatoDireito.transform.position + new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(-0.3f, 0.3f)), new Vector2(10, 0), new Color(1, 1, 1, 0.7f));
            yield return null;
        }
        DefinirJatos(false, false);
        pressao = Mathf.Min(1f, pressao + 0.05f);
        yield return new WaitForSeconds(0.4f);
    }

    void DefinirJatos(bool esquerda, bool direita)
    {
        jatoEsquerdo.gameObject.SetActive(esquerda);
        jatoDireito.gameObject.SetActive(direita);
    }

    IEnumerator EspalharGraos(int quantidade)
    {
        GerenciadorDeAudio.Tocar("plugue", 1.2f, 0.5f);
        for (int i = 0; i < quantidade; i++)
        {
            float a = Mathf.Lerp(-60f, 60f, i / (float)(quantidade - 1)) * Mathf.Deg2Rad;
            Atirar(prefabGrao, transform.position + Vector3.up * 3f, new Vector2(Mathf.Sin(a) * alcanceDosTiros * 0.85f, 12f + Mathf.Cos(a) * 3f));
        }
        yield return new WaitForSeconds(1f);
    }

    IEnumerator Apitar()
    {
        apitando = true;
        corpo.sprite = spriteApito;
        GerenciadorDeAudio.Tocar("apito");
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("PRESSÃO MÁXIMA! SUBA NO VAPOR!", new Color(1f, 0.85f, 0.3f), 2f);
        yield return new WaitForSeconds(0.5f);
        var caixaDoVapor = colunaDeVapor.GetComponent<BoxCollider2D>();
        if (caixaDoVapor != null && tamanhoOriginalDoVapor == Vector2.zero) { tamanhoOriginalDoVapor = caixaDoVapor.size; deslocOriginalDoVapor = caixaDoVapor.offset; }
        if (caixaDoVapor != null)
        {
            float topo = colunaDeVapor.transform.position.y + deslocOriginalDoVapor.y + tamanhoOriginalDoVapor.y / 2f;
            float baixo = chaoY + 0.1f;
            caixaDoVapor.size = new Vector2(larguraDoVapor, topo - baixo);
            caixaDoVapor.offset = new Vector2(deslocOriginalDoVapor.x, (topo + baixo) / 2f - colunaDeVapor.transform.position.y);
        }
        colunaDeVapor.gameObject.SetActive(true);
        float dur = Vida == 1 ? 3.5f : 4.5f;
        for (float t = 0; t < dur && apitando; t += Time.deltaTime)
        {
            if (Random.value < 0.6f)
                Efeitos.Risco(colunaDeVapor.transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(-5f, 5f)), new Vector2(0, 12f), new Color(1, 1, 1, 0.6f));
            yield return null;
        }
        colunaDeVapor.gameObject.SetActive(false);
        if (apitando)
        {
            // ninguém tampou a válvula
            apitando = false;
            pressao = 0.55f;
            corpo.sprite = spriteParado;
        }
    }

    public void AoTocarParte(ParteDoChefe parte, ControleDoJogador p)
    {
        if (Derrotado || p.Estado == EstadoDoJogador.Morto) return;
        // logo depois de quicar nele ainda ta encostando, nao pode machucar
        if (semDano > 0) return;
        // pancada ou pulo em cima dele so quica, nao machuca
        bool porCima = p.Velocidade.y <= 0 && p.transform.position.y > transform.position.y + 2.5f;
        if (p.Estado == EstadoDoJogador.PancadaNoChao || porCima)
        {
            if (parte.nomeDaParte == "valvula" && apitando && p.Estado == EstadoDoJogador.PancadaNoChao)
            {
                p.Quicar(18f, false);
                semDano = 0.6f;
                StartCoroutine(TampaVoa());
            }
            else
            {
                p.Quicar(12f, false);
                semDano = 0.6f;
                GerenciadorDeAudio.Tocar("batida", 0.8f, 0.6f);
            }
            return;
        }
        if (parte.nomeDaParte == "valvula")
        {
            if (apitando && p.Estado == EstadoDoJogador.PancadaNoChao && p.Velocidade.y < 0)
            {
                p.Quicar(18f, false);
                StartCoroutine(TampaVoa());
            }
            else if (!p.Invulneravel && !apitando)
            {
                // tampa quente
                p.LevarDano(transform.position);
            }
            return;
        }
        if (ApanhouAgora || apitando) return;
        p.LevarDano(transform.position);
    }

    IEnumerator TampaVoa()
    {
        apitando = false;
        colunaDeVapor.gameObject.SetActive(false);
        corpo.sprite = spriteDano;
        GerenciadorDeAudio.Tocar("canhao", 0.7f);
        Efeitos.Pedacos(transform.position + Vector3.up * 3f, Color.white, 14);
        Acertar(1, "A TAMPA ESTOUROU!");
        pressao = 0f;
        yield return new WaitForSeconds(1f);
        if (!Derrotado) corpo.sprite = spriteParado;
    }

    protected override IEnumerator SequenciaDeDerrota()
    {
        GerenciadorDeAudio.PararMusica();
        GerenciadorDeAudio.Tocar("chefe_morre");
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("FEIJOADA PRA TODO MUNDO!", new Color(1f, 0.85f, 0.3f), 2.5f);
        colunaDeVapor.gameObject.SetActive(false);
        DefinirJatos(false, false);
        corpo.sprite = spriteDano;
        // explode em grãos que viram pontos
        for (int i = 0; i < 24; i++)
        {
            float a = Random.Range(-70f, 70f) * Mathf.Deg2Rad;
            var grao = Atirar(prefabGrao, transform.position + Vector3.up * 3f, new Vector2(Mathf.Sin(a) * 10f, 14f));
            if (grao != null) { grao.machPraQuebrar = 0; grao.GetComponent<Collider2D>().enabled = false; }
            if (i % 4 == 0) { CameraSegueJogador.Tremer(0.2f, 0.1f); Efeitos.Anel(transform.position + Vector3.up * 2f, new Color(1f, 0.7f, 0.3f)); }
            yield return new WaitForSeconds(0.05f);
        }
        corpo.enabled = false;
        yield return Terminar();
    }
}
