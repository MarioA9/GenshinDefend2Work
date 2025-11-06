using UnityEngine;
using Fusion;
using System.Collections;

public class EnemyNetwork : NetworkBehaviour
{
    [Header("Movimiento hacia la estatua")]
    public float speed = 2f;
    private Transform targetStatue;

    [Header("Daño a la estatua")]
    public float damageAmount = 5f;     // Daño por golpe
    public float attackInterval = 4f;    // Intervalo entre ataques (en segundos)

    private bool attacking = false;

    // Llamado cuando el enemigo es instanciado (spawneado por el host)
    public override void Spawned()
    {
        // Buscar la estatua por tag
        GameObject statueObj = GameObject.FindGameObjectWithTag("Estatua");
        if (statueObj != null)
            targetStatue = statueObj.transform;
    }

    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority) return; // solo el host controla movimiento y daño

        if (targetStatue == null) return;

        // Si no está atacando, se mueve hacia la estatua
        if (!attacking)
        {
            Vector2 dir = (targetStatue.position - transform.position).normalized;
            transform.position += (Vector3)dir * speed * Runner.DeltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si toca la estatua, empieza a atacarla
        if (other.CompareTag("Estatua") && HasStateAuthority)
        {
            StatueHealth statue = other.GetComponent<StatueHealth>();
            if (statue != null)
            {
                attacking = true;
                StartCoroutine(AttackStatue(statue));
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Si deja de tocar la estatua, detiene el ataque
        if (other.CompareTag("Estatua") && HasStateAuthority)
        {
            attacking = false;
            StopAllCoroutines();
        }
    }

    private IEnumerator AttackStatue(StatueHealth statue)
    {
        // Mientras esté atacando y la estatua exista
        while (attacking && statue != null)
        {
            // Aplicar daño una vez
            statue.TakeDamage(damageAmount);

            // Esperar 4 segundos antes del siguiente ataque
            yield return new WaitForSeconds(attackInterval);
        }
    }

    // Método llamado cuando el enemigo muere
    public void Die()
    {
        if (HasStateAuthority)
        {
            GameManager.Instance.ReportEnemyDead(); // Notifica al GameManager
            Runner.Despawn(Object); // Destruye el enemigo en red
        }
    }

    // Método llamado por otro script (por ejemplo, disparos del jugador)
    public void TakeDamage(float dmg)
    {
        Die(); // Simplificado — muere al recibir cualquier daño
    }
}
