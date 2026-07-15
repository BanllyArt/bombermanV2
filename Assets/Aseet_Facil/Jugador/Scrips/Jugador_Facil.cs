using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador_Facil : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float M_velocidad = 5f;

    [Header("Bombas")]
    [SerializeField] private GameObject Prefab_bomba;
    [SerializeField] private Transform Punto_bomba;
    [SerializeField] private int CM_bombas = 1;
    [SerializeField] private float Tamano_celda = 1f;

    [Header("Vida")]
    [SerializeField] private int V_maxima = 3;
    [SerializeField] private float T_invencible = 1f;

    private int V_actual;
    private int B_activas = 0;
    private bool Es_invencible = false;

    private Controles_Facil Controles;
    private Rigidbody2D RB;
    private Collider2D ColliderJugador;
    private Vector2 Input_mov;

    private void Awake()
    {
        Controles = new Controles_Facil();
        RB = GetComponent<Rigidbody2D>();
        ColliderJugador = GetComponent<Collider2D>();
    }

    private void Start()
    {
        V_actual = V_maxima;

        if (Game_Manager_Facil.Instancia != null)
        {
            Game_Manager_Facil.Instancia.ActualizarVida_F(
                V_actual,
                V_maxima
            );
        }
    }

    private void OnEnable()
    {
        Controles.Control_facil.movimiento.performed += Movimiento;
        Controles.Control_facil.movimiento.canceled += Movimiento;

        Controles.Control_facil.bomba.performed += ColocarBomba;

        Controles.Enable();
    }

    private void OnDisable()
    {
        Controles.Control_facil.movimiento.performed -= Movimiento;
        Controles.Control_facil.movimiento.canceled -= Movimiento;

        Controles.Control_facil.bomba.performed -= ColocarBomba;

        Controles.Disable();
    }

    private void Movimiento(InputAction.CallbackContext context)
    {
        Input_mov = context.ReadValue<Vector2>();

        if (Mathf.Abs(Input_mov.x) > Mathf.Abs(Input_mov.y))
            Input_mov.y = 0;
        else if (Mathf.Abs(Input_mov.y) > 0)
            Input_mov.x = 0;
    }

    private void FixedUpdate()
    {
        RB.linearVelocity = Input_mov.normalized * M_velocidad;
    }

    private void ColocarBomba(InputAction.CallbackContext context)
    {
        if (B_activas >= CM_bombas)
            return;

        if (Prefab_bomba == null)
            return;

        Vector3 origenBomba = Punto_bomba != null ? Punto_bomba.position : transform.position;
        Vector3 posBomba = RedondearAGrilla(origenBomba);

        // Evita poner dos bombas en la misma celda
        Collider2D bombaExistente = Physics2D.OverlapCircle(posBomba, 0.1f, LayerMask.GetMask("Bomba"));
        if (bombaExistente != null)
            return;

        GameObject Nueva_bomba = Instantiate(
            Prefab_bomba,
            posBomba,
            Quaternion.identity
        );

        Bomba_Facil Bomba = Nueva_bomba.GetComponent<Bomba_Facil>();

        if (Bomba != null)
        {
            Bomba.Inicializar(this, ColliderJugador);
        }

        B_activas++;
    }

    private Vector3 RedondearAGrilla(Vector3 pos)
    {
        float x = Mathf.Round(pos.x / Tamano_celda) * Tamano_celda;
        float y = Mathf.Round(pos.y / Tamano_celda) * Tamano_celda;
        return new Vector3(x, y, pos.z);
    }

    public void LiberarBomba_F()
    {
        B_activas = Mathf.Max(0, B_activas - 1);
    }

    public void RecibirDanio_F(int Cantidad)
    {
        if (Es_invencible)
            return;

        V_actual -= Cantidad;

        if (Game_Manager_Facil.Instancia != null)
        {
            Game_Manager_Facil.Instancia.ActualizarVida_F(
                V_actual,
                V_maxima
            );
        }

        if (V_actual <= 0)
        {
            Morir_F();
            return;
        }

        StartCoroutine(Invencibilidad_F());
    }

    private IEnumerator Invencibilidad_F()
    {
        Es_invencible = true;

        yield return new WaitForSeconds(T_invencible);

        Es_invencible = false;
    }

    private void Morir_F()
    {
        if (Game_Manager_Facil.Instancia != null)
        {
            Game_Manager_Facil.Instancia.JugadorMuerto_F();
        }

        Destroy(gameObject);
    }
}