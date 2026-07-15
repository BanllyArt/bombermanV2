using UnityEngine;

public class Bomba_Facil : MonoBehaviour
{
    [Header("Tiempo")]
    [SerializeField] private float T_explotar = 2.5f;

    [Header("Explosion")]
    [SerializeField] private GameObject Prefab_explosion;
    [SerializeField] private int Alcance = 1;
    [SerializeField] private float Tamano_celda = 1f;

    [Header("Colision")]
    [SerializeField] private float DistanciaSalida = 0.6f;

    private Collider2D ColliderSolido;
    private Jugador_Facil Dueno;
    private Transform TransformJugador;
    private Collider2D ColliderJugador;
    private bool ColisionRestaurada = false;

    private void Awake()
    {
        ColliderSolido = GetComponent<Collider2D>();
    }

    public void Inicializar(Jugador_Facil dueno, Collider2D colliderJugador)
    {
        Dueno = dueno;
        ColliderJugador = colliderJugador;
        TransformJugador = colliderJugador != null ? colliderJugador.transform : null;

        if (ColliderSolido != null && ColliderJugador != null)
        {
            Physics2D.IgnoreCollision(ColliderSolido, ColliderJugador, true);
        }
    }

    private void Start()
    {
        Invoke(nameof(Explotar), T_explotar);
    }

    private void Update()
    {
        if (ColisionRestaurada || TransformJugador == null) return;

        float distancia = Vector2.Distance(transform.position, TransformJugador.position);

        if (distancia >= DistanciaSalida)
        {
        
            Physics2D.IgnoreCollision(ColliderSolido, ColliderJugador, false);
            ColisionRestaurada = true;
        }
    }

    private void Explotar()
    {
        CrearExplosion(transform.position);

        Vector3[] direcciones = { Vector3.up, Vector3.down, Vector3.left, Vector3.right };

        foreach (Vector3 dir in direcciones)
        {
            for (int i = 1; i <= Alcance; i++)
            {
                Vector3 posExplosion = transform.position + dir * Tamano_celda * i;

                Collider2D pared = Physics2D.OverlapCircle(posExplosion, Tamano_celda * 0.4f, LayerMask.GetMask("Pared"));
                if (pared != null) break;

                CrearExplosion(posExplosion);

                Collider2D cubo = Physics2D.OverlapCircle(posExplosion, Tamano_celda * 0.4f, LayerMask.GetMask("Rompible"));
                if (cubo != null) break;
            }
        }

        if (Dueno != null)
        {
            Dueno.LiberarBomba_F();
        }

        Destroy(gameObject);
    }

    private void CrearExplosion(Vector3 posicion)
    {
        if (Prefab_explosion != null)
        {
            Instantiate(Prefab_explosion, posicion, Quaternion.identity);
        }
    }
}