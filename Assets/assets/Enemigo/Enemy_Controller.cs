using UnityEngine;

public class Enemigo_Controller : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadPatrulla = 2f;
    [SerializeField] private float velocidadPersecucion = 3.5f;
    [SerializeField] private float rangoDeteccion = 5f;
    [SerializeField] private float distanciaDeteccionObstaculo = 0.7f;

    [Header("Vida")]
    [SerializeField] private int vidaMaxima = 1;
    private int vidaActual;

    [Header("Daño")]
    [SerializeField] private int danoAlJugador = 1;
    [SerializeField] private float tiempoEntreDanos = 1f;

    [Header("Capas")]
    [SerializeField] private LayerMask capasObstaculo;

    private Rigidbody2D rb;
    private Transform jugador;

    private float timerDano;
    private float timerCambioDir;

    private Vector2 direccionPatrulla;
    private Vector2 direccionActual;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        vidaActual = vidaMaxima;

        GameObject objJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objJugador != null)
            jugador = objJugador.transform;

        ElegirDireccionAleatoria();

        direccionActual = direccionPatrulla;

        if (Game_Manager.Instancia != null)
        {
            Game_Manager.Instancia.ActualizarVidaEnemigo(
                gameObject,
                vidaActual,
                vidaMaxima
            );
        }
    }

    private void Update()
    {
        if (jugador == null)
            return;

        timerDano -= Time.deltaTime;

        float distancia =
            Vector2.Distance(
                transform.position,
                jugador.position
            );

        if (distancia <= rangoDeteccion)
        {
            Perseguir();
        }
        else
        {
            Patrullar();
        }
    }

    private void Perseguir()
    {
        Vector2 diferencia =
            jugador.position - transform.position;

        Vector2 direccionAlJugador;

        if (Mathf.Abs(diferencia.x) >
            Mathf.Abs(diferencia.y))
        {
            direccionAlJugador =
                new Vector2(
                    Mathf.Sign(diferencia.x),
                    0f
                );
        }
        else
        {
            direccionAlJugador =
                new Vector2(
                    0f,
                    Mathf.Sign(diferencia.y)
                );
        }

        if (HayObstaculoEnDireccion(
            direccionAlJugador,
            distanciaDeteccionObstaculo))
        {
            ElegirDireccionAleatoria();
            direccionActual = direccionPatrulla;
        }
        else
        {
            direccionActual = direccionAlJugador;
        }

        rb.linearVelocity =
            direccionActual * velocidadPersecucion;
    }

    private void Patrullar()
    {
        timerCambioDir -= Time.deltaTime;

        if (timerCambioDir <= 0f ||
            HayObstaculoEnDireccion(
                direccionActual,
                distanciaDeteccionObstaculo))
        {
            ElegirDireccionAleatoria();

            direccionActual = direccionPatrulla;

            timerCambioDir =
                Random.Range(2f, 4f);
        }

        rb.linearVelocity =
            direccionActual * velocidadPatrulla;
    }

    private void ElegirDireccionAleatoria()
    {
        int direccion =
            Random.Range(0, 4);

        switch (direccion)
        {
            case 0:
                direccionPatrulla = Vector2.up;
                break;

            case 1:
                direccionPatrulla = Vector2.down;
                break;

            case 2:
                direccionPatrulla = Vector2.left;
                break;

            case 3:
                direccionPatrulla = Vector2.right;
                break;
        }
    }

    private bool HayObstaculoEnDireccion(
        Vector2 direccion,
        float distancia)
    {
        RaycastHit2D hit =
            Physics2D.Raycast(
                transform.position,
                direccion,
                distancia,
                capasObstaculo
            );

        return hit.collider != null;
    }

    private void InvertirDireccion()
    {
        ElegirDireccionAleatoria();

        direccionActual =
            direccionPatrulla;

        timerCambioDir =
            Random.Range(1f, 2f);
    }

    private void OnCollisionEnter2D(
        Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            DaniarJugador(
                collision.gameObject);
        }

        InvertirDireccion();
    }

    private void OnCollisionStay2D(
        Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            DaniarJugador(
                collision.gameObject);
        }
    }

    private void DaniarJugador(
        GameObject jugadorObj)
    {
        if (timerDano > 0f)
            return;

        Jugador_Controller jugadorCtrl =
            jugadorObj.GetComponent<Jugador_Controller>();

        if (jugadorCtrl != null)
        {
            jugadorCtrl.RecibirDanio(
                danoAlJugador);

            timerDano =
                tiempoEntreDanos;
        }
    }

    public void RecibirDanio(
        int cantidad = 1)
    {
        vidaActual -= cantidad;

        vidaActual = Mathf.Clamp(
            vidaActual,
            0,
            vidaMaxima
        );

        if (Game_Manager.Instancia != null)
        {
            Game_Manager.Instancia
                .ActualizarVidaEnemigo(
                    gameObject,
                    vidaActual,
                    vidaMaxima
                );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            rangoDeteccion
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            distanciaDeteccionObstaculo
        );
    }
}