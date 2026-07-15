using UnityEngine;

public class Enemigo_Facil : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float V_patrulla = 2f;
    [SerializeField] private float V_persecucion = 3.5f;
    [SerializeField] private float R_deteccion = 5f;
    [SerializeField] private float D_obstaculo = 0.7f;

    [Header("Vida")]
    [SerializeField] private int V_maxima = 1;
    private int V_actual;

    [Header("Daño")]
    [SerializeField] private int D_jugador = 1;
    [SerializeField] private float T_dano = 1f;

    [Header("Capas")]
    [SerializeField] private LayerMask L_obstaculo;

    private Rigidbody2D RB;
    private Transform Jugador;

    private float Timer_dano;
    private float Timer_direccion;

    private Vector2 Dir_patrulla;
    private Vector2 Dir_actual;

    private void Start()
    {
        RB = GetComponent<Rigidbody2D>();

        V_actual = V_maxima;

        GameObject Obj_jugador =
            GameObject.FindGameObjectWithTag("Player");

        if (Obj_jugador != null)
            Jugador = Obj_jugador.transform;

        ElegirDireccion_F();

        Dir_actual = Dir_patrulla;

        if (Game_Manager_Facil.Instancia != null)
        {
            Game_Manager_Facil.Instancia.ActualizarVidaEnemigo_F(
                gameObject,
                V_actual,
                V_maxima
            );
        }
    }

    private void Update()
    {
        if (Jugador == null)
            return;

        Timer_dano -= Time.deltaTime;

        float Distancia =
            Vector2.Distance(
                transform.position,
                Jugador.position
            );

        if (Distancia <= R_deteccion)
        {
            Perseguir_F();
        }
        else
        {
            Patrullar_F();
        }
    }

    private void Perseguir_F()
    {
        Vector2 Diferencia =
            Jugador.position - transform.position;

        Vector2 Dir_jugador;

        if (Mathf.Abs(Diferencia.x) >
            Mathf.Abs(Diferencia.y))
        {
            Dir_jugador =
                new Vector2(
                    Mathf.Sign(Diferencia.x),
                    0f
                );
        }
        else
        {
            Dir_jugador =
                new Vector2(
                    0f,
                    Mathf.Sign(Diferencia.y)
                );
        }

        if (HayObstaculo_F(
            Dir_jugador,
            D_obstaculo))
        {
            ElegirDireccion_F();

            Dir_actual = Dir_patrulla;
        }
        else
        {
            Dir_actual = Dir_jugador;
        }

        RB.linearVelocity =
            Dir_actual * V_persecucion;
    }

    private void Patrullar_F()
    {
        Timer_direccion -= Time.deltaTime;

        if (Timer_direccion <= 0f ||
            HayObstaculo_F(
                Dir_actual,
                D_obstaculo))
        {
            ElegirDireccion_F();

            Dir_actual = Dir_patrulla;

            Timer_direccion =
                Random.Range(2f, 4f);
        }

        RB.linearVelocity =
            Dir_actual * V_patrulla;
    }

    private void ElegirDireccion_F()
    {
        int Direccion =
            Random.Range(0, 4);

        switch (Direccion)
        {
            case 0:
                Dir_patrulla = Vector2.up;
                break;

            case 1:
                Dir_patrulla = Vector2.down;
                break;

            case 2:
                Dir_patrulla = Vector2.left;
                break;

            case 3:
                Dir_patrulla = Vector2.right;
                break;
        }
    }

    private bool HayObstaculo_F(
        Vector2 Direccion,
        float Distancia)
    {
        RaycastHit2D Hit =
            Physics2D.Raycast(
                transform.position,
                Direccion,
                Distancia,
                L_obstaculo
            );

        return Hit.collider != null;
    }

    private void InvertirDireccion_F()
    {
        ElegirDireccion_F();

        Dir_actual = Dir_patrulla;

        Timer_direccion =
            Random.Range(1f, 2f);
    }

    private void OnCollisionEnter2D(
        Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            DaniarJugador_F(
                collision.gameObject);
        }

        InvertirDireccion_F();
    }

    private void OnCollisionStay2D(
        Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            DaniarJugador_F(
                collision.gameObject);
        }
    }

    private void DaniarJugador_F(
        GameObject Obj_jugador)
    {
        if (Timer_dano > 0f)
            return;

        Jugador_Facil JugadorCtrl =
            Obj_jugador.GetComponent<Jugador_Facil>();

        if (JugadorCtrl != null)
        {
            JugadorCtrl.RecibirDanio_F(
                D_jugador
            );

            Timer_dano = T_dano;
        }
    }

    public void RecibirDanio_F(
        int Cantidad = 1)
    {
        V_actual -= Cantidad;

        V_actual = Mathf.Clamp(
            V_actual,
            0,
            V_maxima
        );

        if (Game_Manager_Facil.Instancia != null)
        {
            Game_Manager_Facil.Instancia.ActualizarVidaEnemigo_F(
                gameObject,
                V_actual,
                V_maxima
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            R_deteccion
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            D_obstaculo
        );
    }
}