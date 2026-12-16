using BattleArena.Core;
using Unity.Netcode;
using UnityEngine;

public class PlayerNoise : NetworkBehaviour
{
    [Header("Noise")]
    [SerializeField] private float runNoiseRadius = 8f;
    [SerializeField] private float noiseSpeedMargin = 0.1f;

    public float CurrentNoiseRadius { get; private set; }
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private float emitInterval = 0.2f;

    private float nextEmitTime;
    private readonly Collider[] hits = new Collider[16];

    public void UpdateNoise(float currentSpeed, float walkSpeed)
    {
        CurrentNoiseRadius = NoiseRules.NoiseRadius(currentSpeed, walkSpeed, noiseSpeedMargin, runNoiseRadius);

        if (CurrentNoiseRadius > 0f && Time.time >= nextEmitTime)
        {
            nextEmitTime = Time.time + emitInterval;
            EmitNoiseRpc(transform.position, CurrentNoiseRadius);
        }
    }

    /*
     * RPC send to server turns a method call into a network message;
     * Meaning that when the client calls the method, it doesnt run on the client;
     * Network Game Objects packs the arguments into a message and sends it to the server, who then runs the method
     * body on ITS copy of the same player object;
     * Since the host is the server, the call goes straight through no network trip;
     * Any client can call it, not only the owner;
     */
    [Rpc(SendTo.Server)]
    private void EmitNoiseRpc(Vector3 position, float radius)
    {
        int count = Physics.OverlapSphereNonAlloc(position, radius, hits, enemyMask);
        for (int i = 0; i < count; i++)
            hits[i].GetComponentInParent<HearingDetector>()?.OnNoiseHeard(position, radius);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, runNoiseRadius);
    }
}