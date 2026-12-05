using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CenaIntro : MonoBehaviour
{
    [SerializeField] Text textoDaHistoria;
    [SerializeField] Text dica;
    [SerializeField] RectTransform prato;
    [SerializeField, TextArea(3, 6)] string[] paginas =
    {
        "Hoje à noite o Chef vai servir\no GRANDE BANQUETE.\n\nTodos os ingredientes estão prontos...",
        "...menos um.\n\nEsquecido atrás do pote de picles,\nno fundo da geladeira, está o TOFU.",
        "Mas a cozinha tem DONOS.\n\nEm cada canto mora um chefão\nque não deixa ninguém passar.",
        "Se não chegar ao PRATO antes do jantar,\nvai acabar no lixo!\n\nHora de correr. RÁPIDO.",
    };
    [SerializeField] float segundosPorLetra = 0.03f;

    bool avanco;

    void Start()
    {
        GerenciadorDeAudio.TocarMusica("menu");
        StartCoroutine(Correr());
    }

    void Update()
    {
        var k = Keyboard.current;
        var g = Gamepad.current;
        if ((k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.zKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame)) ||
            (g != null && (g.buttonSouth.wasPressedThisFrame || g.startButton.wasPressedThisFrame)))
            avanco = true;

        var c = dica.color; c.a = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f); dica.color = c;
        prato.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(Time.time * 3f));
    }

    IEnumerator Correr()
    {
        for (int p = 0; p < paginas.Length; p++)
        {
            avanco = false;
            string pagina = EstiloDaInterface.Arrumar(paginas[p]);
            for (int i = 0; i <= pagina.Length; i++)
            {
                textoDaHistoria.text = pagina.Substring(0, i);
                if (i < pagina.Length && pagina[i] != ' ' && pagina[i] != '\n' && i % 2 == 0) GerenciadorDeAudio.Tocar("menu_move", 1.4f, 0.25f);
                if (avanco) { textoDaHistoria.text = pagina; break; }
                yield return new WaitForSeconds(segundosPorLetra);
            }
            avanco = false;
            while (!avanco) yield return null;
            GerenciadorDeAudio.Tocar("menu_seleciona");
        }
        GerenciadorDoJogo.Instancia.NovoJogo();
    }
}
