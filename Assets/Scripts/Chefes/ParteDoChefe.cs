using UnityEngine;

public class ParteDoChefe : MonoBehaviour
{
    public string nomeDaParte = "corpo";
    public IParteDoChefeOuvinte dono;

    void Awake()
    {
        if (dono == null) dono = GetComponentInParent<IParteDoChefeOuvinte>();
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        var p = outro.GetComponent<ControleDoJogador>();
        if (p != null && dono != null) dono.AoTocarParte(this, p);
    }
}

public interface IParteDoChefeOuvinte
{
    void AoTocarParte(ParteDoChefe parte, ControleDoJogador jogador);
}
