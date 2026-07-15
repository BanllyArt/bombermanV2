using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Jugador_Controller : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 5f;

    [Header("Bombas")]
    [SerializeField] private GameObject bombaPrefab;
    [SerializeField] private Transform puntoBomba;
    [SerializeField] private int cantidadMaximaBombas = 1;

    [Header("Mejoras")]
    [SerializeField] private int rangoExplosion = 2;

    [Header("Vida")]
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private float tiempoInvencibilidad = 1f;

    private int vidaActual;
    private int bombasActivas = 0;
    private bool invencible = false;

    private Controller2d controles;
    private Rigidbody2D rb;
    private Vector2 inputMovimiento;

    private void Awake()
    {
        controles = new Controller2d();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        vidaActual = vidaMaxima;

        if (Game_Manager.Instancia != null)
        {
            Game_Manager.Instancia.ActualizarVida(
                vidaActual,
                vidaMaxima
            );
        }
    }

    private void OnEnable()
    {
        controles.Movimiento_J.Movimiento.performed += OnMover;
        controles.Movimiento_J.Movimiento.canceled += OnMover;

        controles.Movimiento_J.Bomba.performed += OnBomba;

        controles.Enable();
    }

    private void OnDisable()
    {
        controles.Movimiento_J.Movimiento.performed -= OnMover;
        controles.Movimiento_J.Movimiento.canceled -= OnMover;

        controles.Movimiento_J.Bomba.performed -= OnBomba;

        controles.Disable();
    }

    private void OnMover(InputAction.CallbackContext context)
    {
        inputMovimiento = context.ReadValue<Vector2>();

        // Evita diagonales estilo Bomberman
        if (Mathf.Abs(inputMovimiento.x) > Mathf.Abs(inputMovimiento.y))
            inputMovimiento.y = 0;
        else if (Mathf.Abs(inputMovimiento.y) > 0)
            inputMovimiento.x = 0;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = inputMovimiento.normalized * speed;
    }

    private void OnBomba(InputAction.CallbackContext context)
    {
        if (bombasActivas >= cantidadMaximaBombas)
            return;

        if (bombaPrefab == null)
            return;

        if (puntoBomba == null)
        {
            Debug.LogWarning("No se asignó PuntoBomba.");
            return;
        }

        Vector3 posicionBomba = puntoBomba.position;
        posicionBomba.z = 0f;

        GameObject nuevaBomba = Instantiate(
            bombaPrefab,
            posicionBomba,
            Quaternion.identity
        );

        Bomba bomba = nuevaBomba.GetComponent<Bomba>();

        if (bomba != null)
        {
            bomba.Inicializar(this);
            bomba.ConfigurarRango(rangoExplosion);
        }

        bombasActivas++;
    }

    public void LiberarBomba()
    {
        bombasActivas = Mathf.Max(0, bombasActivas - 1);
    }

    public void RecibirDanio(int cantidad)
    {
        if (invencible)
            return;

        vidaActual -= cantidad;

        if (Game_Manager.Instancia != null)
        {
            Game_Manager.Instancia.ActualizarVida(
                vidaActual,
                vidaMaxima
            );
        }

        if (vidaActual <= 0)
        {
            Morir();
            return;
        }

        StartCoroutine(InvencibilidadTemporal());
    }

    private IEnumerator InvencibilidadTemporal()
    {
        invencible = true;

        yield return new WaitForSeconds(
            tiempoInvencibilidad
        );

        invencible = false;
    }

    private void Morir()
    {
        if (Game_Manager.Instancia != null)
        {
            Game_Manager.Instancia.JugadorMuerto();
        }

        Destroy(gameObject);
    }

    // ==========================
    // POWER UPS
    // ==========================

    public void AumentarBombas(int cantidad = 1)
    {
        cantidadMaximaBombas += cantidad;

        Debug.Log(
            "Bombas máximas: " +
            cantidadMaximaBombas
        );
    }

    public void AumentarVelocidad(float cantidad = 1f)
    {
        speed += cantidad;

        Debug.Log(
            "Velocidad: " +
            speed
        );
    }

    public void AumentarRangoExplosion(int cantidad = 1)
    {
        rangoExplosion += cantidad;

        Debug.Log(
            "Rango explosión: " +
            rangoExplosion
        );
    }

    public int ObtenerRangoExplosion()
    {
        return rangoExplosion;
    }
}