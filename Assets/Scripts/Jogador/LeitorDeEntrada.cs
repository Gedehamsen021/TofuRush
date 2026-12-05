using UnityEngine;
using UnityEngine.InputSystem;

public class LeitorDeEntrada : MonoBehaviour
{
    public float tempoPuloGuardado = 0.12f;

    public float MoverX { get; private set; }
    public float MoverY { get; private set; }
    public bool PuloSegurado { get; private set; }
    public bool CorrerSegurado { get; private set; }
    public bool BaixoApertado => tempoBaixoGuardado > 0f;
    public bool CimaSegurado => MoverY > 0.5f;
    public bool BaixoSegurado => MoverY < -0.5f;
    public bool Ativado { get; set; } = true;

    float contadorPuloGuardado;
    float tempoBaixoGuardado;

    public bool PuloGuardado => contadorPuloGuardado > 0f;
    public void GastarPulo()
    {
        contadorPuloGuardado = 0f;
    }
    public void GastarBaixo()
    {
        tempoBaixoGuardado = 0f;
    }

    public static bool PausaApertada()
    {
        var k = Keyboard.current;
        var g = Gamepad.current;
        return (k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame)) ||
               (g != null && g.startButton.wasPressedThisFrame);
    }

    void Update()
    {
        contadorPuloGuardado -= Time.deltaTime;
        tempoBaixoGuardado -= Time.deltaTime;
        if (!Ativado)
        {
            MoverX = MoverY = 0; PuloSegurado = CorrerSegurado = false; tempoBaixoGuardado = 0;
            return;
        }

        var k = Keyboard.current;
        var g = Gamepad.current;
        float x = 0, y = 0;
        bool puloApertado = false, puloSegurado = false, corre = false;
        bool baixoAntes = BaixoSegurado;

        if (k != null)
        {
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1;
            if (k.wKey.isPressed || k.upArrowKey.isPressed) y += 1;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) y -= 1;
            puloApertado |= k.spaceKey.wasPressedThisFrame || k.kKey.wasPressedThisFrame || k.zKey.wasPressedThisFrame;
            puloSegurado |= k.spaceKey.isPressed || k.kKey.isPressed || k.zKey.isPressed;
            corre |= k.leftShiftKey.isPressed || k.rightShiftKey.isPressed || k.jKey.isPressed || k.xKey.isPressed;
        }
        if (g != null)
        {
            Vector2 analogico = g.leftStick.ReadValue() + g.dpad.ReadValue();
            if (Mathf.Abs(analogico.x) > 0.35f) x += Mathf.Sign(analogico.x);
            if (Mathf.Abs(analogico.y) > 0.5f) y += Mathf.Sign(analogico.y);
            puloApertado |= g.buttonSouth.wasPressedThisFrame;
            puloSegurado |= g.buttonSouth.isPressed;
            corre |= g.buttonWest.isPressed || g.rightTrigger.isPressed || g.rightShoulder.isPressed;
        }

        MoverX = Mathf.Clamp(x, -1, 1);
        MoverY = Mathf.Clamp(y, -1, 1);
        PuloSegurado = puloSegurado;
        CorrerSegurado = corre;
        if (BaixoSegurado && !baixoAntes) tempoBaixoGuardado = tempoPuloGuardado;
        if (puloApertado) contadorPuloGuardado = tempoPuloGuardado;
    }
}
