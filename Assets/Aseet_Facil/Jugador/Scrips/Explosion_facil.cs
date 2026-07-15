using UnityEngine;

public class Explosion_Facil : MonoBehaviour
{
    [SerializeField] private float Duracion = 0.4f;
    [SerializeField] private int Danio = 1;

    private void Start()
    {
        Destroy(gameObject, Duracion);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        Ladrillo_Facil ladrillo = otro.GetComponent<Ladrillo_Facil>();
        if (ladrillo != null)
        {
            ladrillo.Romper();
        }

        Jugador_Facil jugador = otro.GetComponent<Jugador_Facil>();
        if (jugador != null)
        {
            jugador.RecibirDanio_F(Danio);
        }

        Enemigo_Facil enemigo = otro.GetComponent<Enemigo_Facil>();
        if (enemigo != null)
        {
            enemigo.RecibirDanio_F(Danio);
        }
    }
}