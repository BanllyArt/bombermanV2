using UnityEngine;

public class Victoria : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Jugador_Controller jugador =
            other.GetComponent<Jugador_Controller>();

        if (jugador == null)
            return;

        if (Game_Manager.Instancia != null)
        {
            Game_Manager.Instancia.JugadorGano();
        }
    }
}