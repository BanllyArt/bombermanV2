using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private TipoPowerUp tipo;
    [SerializeField] private int cantidad = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Jugador_Controller jugador =
            other.GetComponent<Jugador_Controller>();

        if (jugador == null)
            return;

        switch (tipo)
        {
            case TipoPowerUp.BombaExtra:
                jugador.AumentarBombas(cantidad);
                break;

            case TipoPowerUp.Velocidad:
                jugador.AumentarVelocidad(cantidad);
                break;

            case TipoPowerUp.Fuego:
                jugador.AumentarRangoExplosion(cantidad);
                break;
        }

        Destroy(gameObject);
    }
}