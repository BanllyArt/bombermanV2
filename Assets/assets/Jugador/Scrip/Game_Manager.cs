using UnityEngine;

public class Game_Manager : MonoBehaviour
{
    public static Game_Manager Instancia { get; private set; }

    private bool partidaTerminada = false;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    public void ActualizarVida(int vidaActual, int vidaMaxima)
    {
        string corazones = "";

        for (int i = 0; i < vidaMaxima; i++)
        {
            corazones += i < vidaActual ? "-1" : "-0";
        }

        Debug.Log(
            $"[Game_Manager] Vida: {corazones} ({vidaActual}/{vidaMaxima})"
        );
    }

    public void JugadorMuerto()
    {
        if (partidaTerminada)
            return;

        partidaTerminada = true;

        Debug.Log("[Game_Manager] ¡GAME OVER!");
    }

    public void JugadorGano()
    {
        if (partidaTerminada)
            return;

        partidaTerminada = true;

        Debug.Log("[Game_Manager] ¡VICTORIA!");
    }

    public void ActualizarVidaEnemigo(
        GameObject enemigo,
        int vidaActual,
        int vidaMaxima)
    {
        Debug.Log(
            $"[Game_Manager] {enemigo.name} vida: {vidaActual}/{vidaMaxima}"
        );

        if (vidaActual <= 0)
        {
            EnemigoMuerto(enemigo);
        }
    }

    private void EnemigoMuerto(GameObject enemigo)
    {
        Debug.Log(
            $"[Game_Manager] Enemigo eliminado: {enemigo.name}"
        );

        Destroy(enemigo);
    }

    public bool PartidaTerminada()
    {
        return partidaTerminada;
    }
}