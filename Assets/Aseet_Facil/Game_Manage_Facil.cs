using UnityEngine;

public class Game_Manager_Facil : MonoBehaviour
{
    public static Game_Manager_Facil Instancia { get; private set; }

    private bool P_terminada = false;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    public void ActualizarVida_F(
        int V_actual,
        int V_maxima)
    {
        string Corazones = "";

        for (int i = 0; i < V_maxima; i++)
        {
            Corazones += i < V_actual ? "-1" : "-0";
        }

        Debug.Log(
            $"[Game_Manager_Facil] Vida: {Corazones} ({V_actual}/{V_maxima})"
        );
    }

    public void JugadorMuerto_F()
    {
        if (P_terminada)
            return;

        P_terminada = true;

        Debug.Log("[Game_Manager_Facil] ¡GAME OVER!");
    }

    public void JugadorGano_F()
    {
        if (P_terminada)
            return;

        P_terminada = true;

        Debug.Log("[Game_Manager_Facil] ¡VICTORIA!");
    }

    public void ActualizarVidaEnemigo_F(
        GameObject Enemigo,
        int V_actual,
        int V_maxima)
    {
        Debug.Log(
            $"[Game_Manager_Facil] {Enemigo.name} vida: {V_actual}/{V_maxima}"
        );

        if (V_actual <= 0)
        {
            EnemigoMuerto_F(Enemigo);
        }
    }

    private void EnemigoMuerto_F(GameObject Enemigo)
    {
        Debug.Log(
            $"[Game_Manager_Facil] Enemigo eliminado: {Enemigo.name}"
        );

        Destroy(Enemigo);
    }

    public bool PartidaTerminada_F()
    {
        return P_terminada;
    }
}