
using UnityEngine;
using Unity.Netcode;

public class MovementPlayer : NetworkBehaviour
{
    [Header("Movimiento")]
    public float moveForce = 20f;
    public float maxSpeed = 50f;

    private Rigidbody rb;
    private Renderer render;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        render = GetComponent<Renderer>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsServer)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-5f, 5f),
                2f,
                Random.Range(-5f, 5f)
            );

            transform.position = randomPos;
        }
    }

    void FixedUpdate()
    {
        if (!IsOwner) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(h, 0, v);

        if (direction.sqrMagnitude > 0.01f)
        {
            MoveRequestRpc(direction);
        }
    }

    [Rpc(SendTo.Server)]
    private void MoveRequestRpc(Vector3 direction)
    {
        if (rb == null)
        {
            Debug.LogError("ERROR: Rigidbody es NULL");
            return;
        }

        rb.linearVelocity = new Vector3(
            direction.x * 5f,
            rb.linearVelocity.y,
            direction.z * 5f
        );
    }

    // Solicita al servidor un cambio de color aleatorio.
    [Rpc(SendTo.Server)]
    public void ChangeColorRandomRpc()
    {
        Color newColor = new Color(
            Random.value,
            Random.value,
            Random.value
        );

        ChangeColorClientRpc(
            newColor.r,
            newColor.g,
            newColor.b
        );
    }

    // El servidor comunica el nuevo color a todos los jugadores.
    [Rpc(SendTo.ClientsAndHost)]
    private void ChangeColorClientRpc(float r, float g, float b)
    {
        if (render != null)
        {
            render.material.color = new Color(r, g, b);
        }
    }
}
