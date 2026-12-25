using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

// Una petición comunica la intención; el servidor decide impacto, daño y empujón.
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterMotorCC), typeof(PlayerStats))]
public class Attack : NetworkBehaviour
{
    [Header("Attack")]
    [Tooltip("Radio del área de impacto autoritativa.")]
    [SerializeField, Min(0.1f)] private float attackRange = 1f;
    [SerializeField, Min(0f)] private float pushForce = 8f;
    [SerializeField, Min(0f)] private float cooldown = 0.5f;
    [Tooltip("Puntos de vida descontados por un empujón válido.")]
    [SerializeField, Range(1, 100)] private int damage = 10;
    private CharacterMotorCC motor;
    private double nextLocalAttack;
    private double nextServerAttack;

    private void Awake() => motor = GetComponent<CharacterMotorCC>();

    public override void OnNetworkSpawn()
    {
        nextLocalAttack = double.NegativeInfinity;
        nextServerAttack = double.NegativeInfinity;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed) RequestAttack();
    }

    // También se puede llamar desde el botón del Canvas.
    public void RequestAttack()
    {
        if (!IsSpawned || !IsOwner) return;
        double now = Time.unscaledTimeAsDouble;
        if (now < nextLocalAttack) return;
        nextLocalAttack = now + cooldown;
        AttackServerRpc();
    }

    [Rpc(SendTo.Server)]
    private void AttackServerRpc(RpcParams rpcParams = default)
    {
        if (!IsServer || !IsSpawned || motor == null) return;
        if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
        double now = NetworkManager.ServerTime.Time;
        if (now < nextServerAttack) return;
        nextServerAttack = now + cooldown;

        // No se confía en posiciones ni objetivos enviados por el cliente.
        Vector3 position = motor.transform.position;
        Vector3 center = position + motor.transform.forward;
        Collider[] hits = Physics.OverlapSphere(center, attackRange,
            Physics.AllLayers, QueryTriggerInteraction.Ignore);
        var affected = new HashSet<ulong>();
        foreach (Collider hit in hits)
        {
            CharacterMotorCC targetMotor = hit.GetComponentInParent<CharacterMotorCC>();
            if (targetMotor == null || targetMotor == motor) continue;
            PlayerStats target = targetMotor.GetComponent<PlayerStats>();
            if (target == null || !target.IsSpawned) continue;
            // Una cápsula puede tener CharacterController y CapsuleCollider.
            if (!affected.Add(target.NetworkObjectId)) continue;
            Vector3 direction = targetMotor.transform.position - position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) direction = motor.transform.forward;
            targetMotor.ApplyExternalForce(direction.normalized * pushForce);
            target.ServerSetHealth(target.Health - damage);
        }
    }
}
