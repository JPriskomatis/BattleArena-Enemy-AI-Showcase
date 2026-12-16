using Unity.Netcode;
using UnityEngine;

public class PlayerTarget : NetworkBehaviour, ITargetable
{
    private PlayerHealth health;
    public bool IsTargetable => !health.isDead;

    public Transform TargetTransform => transform;
    [SerializeField] private TargetSet targets;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            //Only the server's AI needs it;
            targets.AddTargets(this);
        }
    }

    public override void OnNetworkDespawn()
    {
        targets.RemoveTargets(this);
    }

    public override void OnDestroy()
    {
        targets?.RemoveTargets(this);
        base.OnDestroy();
    }
}
