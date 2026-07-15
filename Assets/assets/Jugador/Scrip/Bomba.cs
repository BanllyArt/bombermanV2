using UnityEngine;
using System.Collections;

public class Bomba : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private float tiempoExplosion = 2f;

    [Header("Explosión")]
    [SerializeField] private GameObject explosionPrefab;

    private int rangoExplosion = 2;

    private Collider2D colliderBomba;
    private Collider2D colliderJugador;

    private Jugador_Controller jugador;

    public void Inicializar(Jugador_Controller propietario)
    {
        jugador = propietario;
    }

    public void ConfigurarRango(int rango)
    {
        rangoExplosion = rango;
    }

    private void Start()
    {
        colliderBomba = GetComponent<Collider2D>();

        GameObject objJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objJugador != null)
        {
            colliderJugador =
                objJugador.GetComponent<Collider2D>();

            Physics2D.IgnoreCollision(
                colliderJugador,
                colliderBomba,
                true
            );
        }

        StartCoroutine(EsperarSalidaJugador());
        StartCoroutine(Explotar());
    }

    private IEnumerator EsperarSalidaJugador()
    {
        while (colliderJugador != null)
        {
            if (!colliderBomba.bounds.Intersects(
                colliderJugador.bounds))
            {
                Physics2D.IgnoreCollision(
                    colliderJugador,
                    colliderBomba,
                    false
                );

                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator Explotar()
    {
        yield return new WaitForSeconds(
            tiempoExplosion
        );

        CrearExplosion(transform.position);

        Expandir(Vector2.up);
        Expandir(Vector2.down);
        Expandir(Vector2.left);
        Expandir(Vector2.right);

        if (jugador != null)
        {
            jugador.LiberarBomba();
        }

        Destroy(gameObject);
    }

    private void Expandir(Vector2 direccion)
    {
        for (int i = 1; i <= rangoExplosion; i++)
        {
            Vector3 posicion =
                transform.position +
                (Vector3)(direccion * i);

            Collider2D objeto =
                Physics2D.OverlapBox(
                    posicion,
                    Vector2.one * 0.8f,
                    0f
                );

            if (objeto != null)
            {
                if (objeto.gameObject.layer ==
                    LayerMask.NameToLayer("Wall"))
                {
                    break;
                }

                if (objeto.gameObject.layer ==
                    LayerMask.NameToLayer("BreakableWall"))
                {
                    CrearExplosion(posicion);
                    break;
                }
            }

            CrearExplosion(posicion);
        }
    }

    private void CrearExplosion(Vector3 posicion)
    {
        Instantiate(
            explosionPrefab,
            posicion,
            Quaternion.identity
        );
    }
}