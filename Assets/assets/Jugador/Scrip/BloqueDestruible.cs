using UnityEngine;

public class BloqueDestruible : MonoBehaviour
{
    [SerializeField] private float tiempoDestruccion = 0.5f;

    [Header("Power Ups")]
    [SerializeField] private GameObject[] powerUps;

    [SerializeField]
    [Range(0f, 1f)]
    private float probabilidadDrop = 0.25f;

    private Animator animator;
    private bool destruido = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Destruir()
    {
        if (destruido)
            return;

        destruido = true;

        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
            col.enabled = false;

        if (animator != null)
        {
            animator.SetTrigger("Destruir");
        }

        GenerarPowerUp();

        Destroy(gameObject, tiempoDestruccion);
    }

    private void GenerarPowerUp()
    {
        if (powerUps == null || powerUps.Length == 0)
            return;

        if (Random.value > probabilidadDrop)
            return;

        int indice =
            Random.Range(0, powerUps.Length);

        Instantiate(
            powerUps[indice],
            transform.position,
            Quaternion.identity
        );
    }
}