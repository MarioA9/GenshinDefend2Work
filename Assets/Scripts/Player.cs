using UnityEngine;
using Fusion;

public class Player : NetworkBehaviour
{
    [Header("Configuración de movimiento")]
    public float moveSpeed = 5f; // Velocidad del jugador

    private Rigidbody2D rb;
    private Vector2 moveInput;

    // Solo el jugador que controla el objeto podrá moverlo
    public override void Spawned()
    {
        rb = GetComponent<Rigidbody2D>();

     
    }

    // Este método envía la entrada del jugador al servidor
    public override void FixedUpdateNetwork()
    {
        // Solo procesar movimiento si tenemos autoridad de entrada
        if (GetInput(out NetworkInputData data))
        {
            moveInput = data.direction;
            Vector2 move = moveInput * moveSpeed * Runner.DeltaTime;
            rb.MovePosition(rb.position + move);
        }
    }
}
