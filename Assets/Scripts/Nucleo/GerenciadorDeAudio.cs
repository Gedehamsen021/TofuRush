using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GerenciadorDeAudio : MonoBehaviour
{
    static GerenciadorDeAudio instancia;

    [Header("Clipes (o nome do arquivo é o nome usado no código)")]
    [SerializeField] AudioClip[] sons;
    [SerializeField] AudioClip[] musicas;

    [Header("Fontes de áudio")]
    [SerializeField] AudioSource fonteMusica;
    [SerializeField] AudioSource fonteLoop;
    [SerializeField] AudioSource[] fontesEfeitos;

    readonly Dictionary<string, AudioClip> efeitos = new Dictionary<string, AudioClip>();
    readonly Dictionary<string, AudioClip> musica = new Dictionary<string, AudioClip>();
    readonly Dictionary<string, float> ultimoTocado = new Dictionary<string, float>();
    int proximo;
    string musicaAtual;

    static GerenciadorDeAudio I
    {
        get
        {
            if (instancia == null) instancia = FindAnyObjectByType<GerenciadorDeAudio>();
            return instancia;
        }
    }

    public static float VolumeMusica
    {
        get => PlayerPrefs.GetFloat("volume_musica", 0.6f);
        set { PlayerPrefs.SetFloat("volume_musica", value); if (I) I.fonteMusica.volume = value; }
    }
    public static float VolumeEfeitos
    {
        get => PlayerPrefs.GetFloat("volume_efeitos", 0.8f);
        set => PlayerPrefs.SetFloat("volume_efeitos", value);
    }

    void Awake()
    {
        if (instancia != null && instancia != this) { Destroy(gameObject); return; }
        instancia = this;
        DontDestroyOnLoad(gameObject);
        foreach (var c in sons) if (c) efeitos[c.name] = c;
        foreach (var c in musicas) if (c) musica[c.name] = c;
        fonteMusica.volume = VolumeMusica;
    }

    public static void Tocar(string nome, float tom = 1f, float volume = 1f)
    {
        var eu = I;
        if (eu != null) eu.TocarInterno(nome, tom, volume);
    }

    void TocarInterno(string nome, float tom, float volume)
    {
        // evita o mesmo som empilhado no mesmo frame
        if (ultimoTocado.TryGetValue(nome, out var t) && Time.unscaledTime - t < 0.03f) return;
        ultimoTocado[nome] = Time.unscaledTime;
        if (!efeitos.TryGetValue(nome, out var clipe) || clipe == null) return;
        var origemDoSprite = fontesEfeitos[proximo];
        proximo = (proximo + 1) % fontesEfeitos.Length;
        origemDoSprite.pitch = tom;
        origemDoSprite.volume = volume * VolumeEfeitos;
        origemDoSprite.clip = clipe;
        origemDoSprite.Play();
    }

    public static void TocarMusica(string nome)
    {
        var eu = I;
        if (eu == null) return;
        if (eu.musicaAtual == nome && eu.fonteMusica.isPlaying) return;
        eu.musicaAtual = nome;
        eu.musica.TryGetValue(nome, out var clipe);
        eu.fonteMusica.clip = clipe;
        eu.fonteMusica.volume = VolumeMusica;
        eu.fonteMusica.pitch = 1f;
        if (clipe != null) eu.fonteMusica.Play(); else eu.fonteMusica.Stop();
    }

    public static void DefinirTomDaMusica(float tom)
    {
        if (I) I.fonteMusica.pitch = tom;
    }

    public static void PararMusica()
    {
        var eu = I;
        if (eu == null) return;
        eu.fonteMusica.Stop();
        eu.musicaAtual = null;
    }

    // som contínuo (ex.: vento do Mach 3)
    public static void DefinirLoop(string nome, float volume = 0.5f)
    {
        var eu = I;
        if (eu == null) return;
        var loop = eu.fonteLoop;
        if (string.IsNullOrEmpty(nome)) { loop.Stop(); loop.clip = null; return; }
        eu.efeitos.TryGetValue(nome, out var clipe);
        if (loop.clip == clipe && loop.isPlaying) { loop.volume = volume * VolumeEfeitos; return; }
        loop.clip = clipe;
        loop.volume = volume * VolumeEfeitos;
        if (clipe) loop.Play();
    }
}
