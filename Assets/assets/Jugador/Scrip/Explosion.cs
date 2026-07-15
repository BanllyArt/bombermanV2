using UnityEngine;

public class ExplosionController : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float duracion = 0.5f;

    private void Start()
    {
        Destroy(gameObject, duracion);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Destruir ladrillos
        BloqueDestruible bloque = other.GetComponent<BloqueDestruible>();

        if (bloque != null)
        {
            bloque.Destruir();
        }

        // Dañar jugador
        Jugador_Controller jugador = other.GetComponent<Jugador_Controller>();

        if (jugador != null)
        {
            jugador.RecibirDanio(1);
        }

        // Dañar enemigo
        Enemigo_Controller enemigo = other.GetComponent<Enemigo_Controller>();

        if (enemigo != null)
        {
            enemigo.RecibirDanio(1);
        }
    }
}