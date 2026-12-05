using System.Collections;
using UnityEngine;

public class ChefeLiquidificador : ChefeBase, IParteDoChefeOuvinte
{
    [Header("Liquidificador")]
    public Sprite spriteParado;
    [Header("Liquidificador")]
    public Sprite spriteTampaAberta;
    [Header("Liquidificador")]
    public Sprite spriteGiro;
    [Header("Liquidificador")]
    public Sprite spriteDesligado;
    [Header("Liquidificador")]
    public Sprite spriteBravo;
    public Projetil prefabFruta;
    public Transform tomada;
    public SpriteRenderer plugue;
    public SpriteRenderer cordWall;
    public SpriteRenderer cordFloor;
    public BoxCollider2D cordTrigger;
    public ParteDoChefe parteTomada;

    enum Modo { Atacando, Travado, Guardando, Desligado }
    Modo modo = Modo.Atacando;
    Coroutine ataque;
    bool succao, investindo, noAr;
    float tempoTravado;
    Vector3 casaDoPlugue;

    protected override void Awake()
    {
        vidaMaxima = 4;
        base.Awake();
        casaDoPlugue = plugue.transform.position;
        parteTomada.dono = this;
        cordTrigger.GetComponent<ParteDoChefe>().dono = this;
    }

    protected override IEnumerator Luta()
    {
        while (!Derrotado)
        {
            if (Vida <= 1 && modo != Modo.Guardando) { yield return Guardar(); continue; }
            if (modo == Modo.Atacando && ataque == null) ataque = StartCoroutine(CicloDeAtaque());
            yield return null;
        }
    }

    IEnumerator CicloDeAtaque()
    {
        int r = Random.Range(0, Vida <= 2 ? 4 : 3);
        if (r == 0) yield return PularGirando();
        else if (r == 1) yield return CanhaoDeFruta(3);
        else if (r == 2) yield return InvestidaTurbo();
        else yield return Succao(2.5f);
        yield return new WaitForSeconds(Vida <= 2 ? 0.5f : 0.9f);
        ataque = null;
    }

    protected override void Update()
    {
        base.Update();
        AtualizarFio();
    }

    void FixedUpdate()
    {
        if (!succao || !JogadorVivo) return;
        float dx = transform.position.x - JogadorX;
        jogador.SomarVento(new Vector2(Mathf.Sign(dx) * 7.5f, 0));
        if (Random.value < 0.4f)
            Efeitos.Risco(jogador.transform.position + (Vector3)Random.insideUnitCircle * 2f, new Vector2(Mathf.Sign(dx) * 8f, 0), new Color(1, 1, 1, 0.5f));
    }

    IEnumerator PularGirando()
    {
        for (int i = 0; i < 2; i++)
        {
            corpo.sprite = spriteGiro;
            GerenciadorDeAudio.Tocar("serra", 1f, 0.6f);
            yield return new WaitForSeconds(0.3f);
            float alvo = Mathf.Clamp(JogadorX, arenaMinX + 2, arenaMaxX - 4);
            yield return Saltar(alvo, 4.5f, 0.75f);
            CameraSegueJogador.Tremer(0.2f, 0.2f);
            Efeitos.OndaDeChoque(transform.position);
            GerenciadorDeAudio.Tocar("pancada", 0.9f);
        }
        corpo.sprite = spriteParado;
    }

    IEnumerator CanhaoDeFruta(int tiros)
    {
        corpo.sprite = spriteTampaAberta;
        GerenciadorDeAudio.Tocar("plugue", 1.4f, 0.5f);
        yield return new WaitForSeconds(0.4f);
        for (int i = 0; i < tiros; i++)
        {
            var de = transform.position + Vector3.up * 3f;
            var alvo = jogador.transform.position + Vector3.right * Random.Range(-2.5f, 2.5f);
            alvo.x = PertoDeMim(alvo.x);
            Atirar(prefabFruta, de, ArcoAte(de, alvo, 1f, 9.81f * 3f));
            GerenciadorDeAudio.Tocar("canhao", 1.6f, 0.4f);
            yield return new WaitForSeconds(Vida <= 2 ? 0.3f : 0.45f);
        }
        corpo.sprite = spriteParado;
    }

    IEnumerator InvestidaTurbo()
    {
        corpo.sprite = spriteBravo;
        float dir = DirecaoDoJogador;
        for (float t = 0; t < 0.6f; t += Time.deltaTime)
        {
            corpo.transform.localPosition = new Vector3(Mathf.Sin(t * 90f) * 0.08f, 0);
            yield return null;
        }
        corpo.transform.localPosition = Vector3.zero;
        corpo.sprite = spriteGiro;
        investindo = true;
        GerenciadorDeAudio.Tocar("serra");
        float fim = dir > 0 ? arenaMaxX - 2 : arenaMinX + 2;
        while (Mathf.Abs(transform.position.x - fim) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(fim, transform.position.y), 17f * Time.deltaTime);
            if (Random.value < 0.3f) Efeitos.Poeira(transform.position, -dir);
            yield return null;
        }
        investindo = false;
        CameraSegueJogador.Tremer(0.15f, 0.15f);
        GerenciadorDeAudio.Tocar("batida", 0.7f);
        corpo.sprite = spriteParado;
        yield return new WaitForSeconds(0.3f);
        yield return Saltar((arenaMinX + arenaMaxX) / 2f + Random.Range(-6f, 6f), 3f, 0.6f);
    }

    IEnumerator Succao(float tempo)
    {
        corpo.sprite = spriteTampaAberta;
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELE VAI TE BATER!", new Color(1f, 0.6f, 0.4f), 1.2f);
        GerenciadorDeAudio.Tocar("suga");
        succao = true;
        yield return new WaitForSeconds(tempo);
        succao = false;
        corpo.sprite = spriteParado;
    }

    IEnumerator Saltar(float alvoX, float altura, float tempo)
    {
        noAr = true;
        Vector3 a = transform.position, b = new Vector3(alvoX, chaoY);
        for (float t = 0; t < tempo; t += Time.deltaTime)
        {
            float k = t / tempo;
            transform.position = Vector3.Lerp(a, b, k) + Vector3.up * altura * 4f * k * (1 - k);
            yield return null;
        }
        transform.position = b;
        noAr = false;
    }

    void AtualizarFio()
    {
        if (cordFloor == null) return;
        // vai até o fio da parede
        float cantoX = cordWall != null ? cordWall.transform.position.x + 0.06f : tomada.position.x - 0.3f;
        float baseX = transform.position.x + 1f;
        float tam = Mathf.Max(0.1f, cantoX - baseX);
        bool plugado = modo != Modo.Desligado;
        cordFloor.gameObject.SetActive(plugado && !noAr);
        cordFloor.transform.position = new Vector3((cantoX + baseX) / 2f, chaoY + 0.12f);
        cordFloor.size = new Vector2(tam, cordFloor.size.y);
        cordTrigger.size = new Vector2(tam, 0.6f);
        cordTrigger.enabled = modo == Modo.Atacando && !noAr && !investindo;
    }

    public void AoTocarParte(ParteDoChefe parte, ControleDoJogador p)
    {
        if (Derrotado || p.Estado == EstadoDoJogador.Morto) return;
        if (parte.nomeDaParte == "fio")
        {
            if (p.DeuPancada && modo == Modo.Atacando) StartCoroutine(Travar());
            return;
        }
        if (parte.nomeDaParte == "tomada")
        {
            bool forte = p.Estado == EstadoDoJogador.PancadaNoChao || ((p.Estado == EstadoDoJogador.Mach || p.Estado == EstadoDoJogador.CorridaNaParede) && p.NivelMach >= 1);
            if (modo == Modo.Guardando && forte) StartCoroutine(Desplugar());
            return;
        }
        // corpo
        bool atropelo = (p.Estado == EstadoDoJogador.Mach || p.Estado == EstadoDoJogador.Deslize) && p.NivelMach >= 2;
        bool pancada = p.Estado == EstadoDoJogador.PancadaNoChao && p.transform.position.y > transform.position.y + 2f;
        if (modo == Modo.Travado && (atropelo || pancada))
        {
            p.Quicar(10f);
            if (Acertar(1, "ATROPELADO!")) { modo = Modo.Atacando; StartCoroutine(Religar()); }
            return;
        }
        if (succao && p.transform.position.y > transform.position.y + 2.2f)
        {
            // caiu dentro do copo: batido e cuspido
            p.LevarDano(transform.position);
            p.Lancar(new Vector2(-DirecaoDoJogador * 6f, 18f), 0);
            if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("BATIDO!", new Color(1f, 0.5f, 0.6f), 1f);
            return;
        }
        if (modo != Modo.Travado && !ApanhouAgora) p.LevarDano(transform.position);
    }

    IEnumerator Travar()
    {
        if (ataque != null) { StopCoroutine(ataque); ataque = null; }
        succao = investindo = false;
        modo = Modo.Travado;
        transform.position = new Vector3(transform.position.x, chaoY);
        corpo.transform.localPosition = Vector3.zero;
        corpo.sprite = spriteDesligado;
        GerenciadorDeAudio.Tocar("plugue");
        CameraSegueJogador.Tremer(0.15f, 0.2f);
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("DESLIGOU! ATROPELA EM MACH 2!", new Color(1f, 0.85f, 0.3f), 1.6f);
        plugue.transform.position = casaDoPlugue + Vector3.left * 0.6f;
        tempoTravado = Vida <= 2 ? 2.4f : 3f;
        while (tempoTravado > 0 && modo == Modo.Travado)
        {
            tempoTravado -= Time.deltaTime;
            yield return null;
        }
        if (modo == Modo.Travado) { modo = Modo.Atacando; yield return Religar(); }
    }

    IEnumerator Religar()
    {
        yield return new WaitForSeconds(0.4f);
        plugue.transform.position = casaDoPlugue;
        GerenciadorDeAudio.Tocar("botao", 0.8f);
        Efeitos.Brilho(casaDoPlugue, new Color(1f, 0.9f, 0.4f));
        corpo.sprite = spriteBravo;
        yield return new WaitForSeconds(0.4f);
        corpo.sprite = spriteParado;
    }

    IEnumerator Guardar()
    {
        if (ataque != null) { StopCoroutine(ataque); ataque = null; }
        modo = Modo.Guardando;
        corpo.sprite = spriteBravo;
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("ELE ESTÁ PROTEGENDO O FIO! ARRANQUE DA TOMADA!", new Color(1f, 0.85f, 0.3f), 2.5f);
        yield return Saltar(tomada.position.x - 3f, 4f, 0.8f);
        while (modo == Modo.Guardando && !Derrotado)
        {
            yield return CanhaoDeFruta(4);
            yield return new WaitForSeconds(0.4f);
            yield return Succao(1.8f);
            yield return new WaitForSeconds(0.6f);
        }
    }

    IEnumerator Desplugar()
    {
        modo = Modo.Desligado;
        succao = false;
        GerenciadorDeAudio.Tocar("plugue", 0.8f);
        Efeitos.Brilho(casaDoPlugue, new Color(1f, 0.9f, 0.4f));
        corpo.sprite = spriteDesligado;
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("DESPLUGADO!", new Color(1f, 0.85f, 0.3f), 1.5f);
        // o plugue sai voando da tomada
        if (cordWall != null) cordWall.gameObject.SetActive(false);
        float metade = plugue.bounds.extents.y, deitado = plugue.bounds.extents.x;
        Vector3 pos = plugue.transform.position;
        Vector2 vel = new Vector2(-3f, 5f);
        int quiques = 0;
        while (quiques < 2)
        {
            vel.y -= 35f * Time.deltaTime;
            pos += (Vector3)vel * Time.deltaTime;
            plugue.transform.Rotate(0, 0, 400f * Time.deltaTime);
            if (pos.y - metade <= chaoY && vel.y < 0)
            {
                pos.y = chaoY + metade;
                vel = new Vector2(vel.x * 0.5f, -vel.y * 0.35f);
                quiques++;
                GerenciadorDeAudio.Tocar("batida", 1.4f, 0.4f);
            }
            plugue.transform.position = pos;
            yield return null;
        }
        plugue.transform.position = new Vector3(pos.x, chaoY + metade);
        plugue.transform.rotation = Quaternion.Euler(0, 0, 90);
        plugue.transform.position = new Vector3(pos.x, chaoY + deitado);
        // só agora o golpe final conta
        Acertar(1);
    }

    protected override IEnumerator SequenciaDeDerrota()
    {
        GerenciadorDeAudio.PararMusica();
        corpo.sprite = spriteDesligado;
        if (HUD.Instancia != null) HUD.Instancia.MostrarMensagem("DESPLUGADO!", new Color(1f, 0.85f, 0.3f), 2f);
        // morre devagar, como motor desligando
        for (float t = 0; t < 1.2f; t += Time.deltaTime)
        {
            corpo.transform.localPosition = new Vector3(Mathf.Sin(t * 60f) * 0.05f * (1.2f - t), 0);
            yield return null;
        }
        GerenciadorDeAudio.Tocar("chefe_morre");
        for (int i = 0; i < 6; i++)
        {
            Efeitos.Pedacos(transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(1f, 3f)), i % 2 == 0 ? new Color(1f, 0.3f, 0.35f) : new Color(1f, 0.9f, 0.4f), 8);
            yield return new WaitForSeconds(0.15f);
        }
        corpo.enabled = false;
        yield return Terminar();
    }
}
