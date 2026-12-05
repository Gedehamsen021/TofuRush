using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuDePausa : MonoBehaviour
{
    public static bool EstaPausado { get; private set; }
    static MenuDePausa instancia;

    [SerializeField] GameObject raiz;
    [SerializeField] Button primeiroBotao;
    [SerializeField] BotaoDoMenu botaoMusica;
    [SerializeField] BotaoDoMenu botaoEfeitos;

    void Awake()
    {
        instancia = this;
        raiz.SetActive(false);
    }

    void OnDestroy()
    {
        if (instancia == this) { EstaPausado = false; Time.timeScale = 1f; }
    }

    void Update()
    {
        var gf = GerenciadorDaFase.Instancia;
        if (LeitorDeEntrada.PausaApertada() && gf != null && !gf.Terminou)
        {
            if (EstaPausado) Continuar(); else Pausar();
        }
        if (!EstaPausado) return;

        botaoMusica.textoBase = $"MÚSICA {Mathf.RoundToInt(GerenciadorDeAudio.VolumeMusica * 10)}";
        botaoEfeitos.textoBase = $"EFEITOS {Mathf.RoundToInt(GerenciadorDeAudio.VolumeEfeitos * 10)}";

        var sel = UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;
        float h = 0;
        var k = Keyboard.current;
        if (k != null) { if (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame) h = -0.1f; if (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame) h = 0.1f; }
        var g = Gamepad.current;
        if (g != null) { if (g.dpad.left.wasPressedThisFrame) h = -0.1f; if (g.dpad.right.wasPressedThisFrame) h = 0.1f; }
        if (h != 0 && sel == botaoMusica.gameObject) MudarVolume(true, h, false);
        if (h != 0 && sel == botaoEfeitos.gameObject) MudarVolume(false, h, false);
    }

    // botões
    public void Continuar()
    {
        EstaPausado = false;
        Time.timeScale = 1f;
        raiz.SetActive(false);
    }

    public void ReiniciarFase()
    {
        Continuar();
        GerenciadorDoJogo.Instancia.ReiniciarFase();
    }

    public void TrocarVolumeMusica()
    {
        MudarVolume(true, 0.1f);
    }
    public void TrocarVolumeEfeitos()
    {
        MudarVolume(false, 0.1f);
    }

    public void IrProMenu()
    {
        Continuar();
        GerenciadorDoJogo.Instancia.IrProMenu();
    }

    void MudarVolume(bool musica, float delta, bool quebrarLinha = true)
    {
        float v = musica ? GerenciadorDeAudio.VolumeMusica : GerenciadorDeAudio.VolumeEfeitos;
        v = Mathf.Round((v + delta) * 10f) / 10f;
        if (v > 1.001f) v = quebrarLinha ? 0f : 1f;
        v = Mathf.Clamp01(v);
        if (musica) GerenciadorDeAudio.VolumeMusica = v; else { GerenciadorDeAudio.VolumeEfeitos = v; GerenciadorDeAudio.Tocar("pega_grao"); }
    }

    void Pausar()
    {
        EstaPausado = true;
        Time.timeScale = 0f;
        raiz.SetActive(true);
        GerenciadorDeAudio.Tocar("menu_seleciona");
        EstiloDaInterface.Selecionar(primeiroBotao);
    }
}
