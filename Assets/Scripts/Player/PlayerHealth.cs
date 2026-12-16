using System;
using BattleArena.Core;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : NetworkBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField, Min(1)] private int maxHealth = 100;

    [Header("Events")]
    [Tooltip("Raised on every machine when health changes")]
    [SerializeField] private UnityEvent<int, int> onHealthChanged;
    [SerializeField] private UnityEvent OnDied;

    //We use writePerm so that only the server can change the value, so that a client can't cheat and make it netHealth.value = 9999;
    //We use readonly so that the variable object can't be replaced, but the .Value can still be changed;
    private readonly NetworkVariable<int> netHealth = new(writePerm: NetworkVariableWritePermission.Server);

    public Health Health {  get; private set; }
    public bool isDead => netHealth.Value <= 0;

    [Header("Components")]
    private NetworkAnimator anim;
    private void Awake()
    {
        Health = new Health(maxHealth);
        anim = GetComponent<NetworkAnimator>();
    }

    public override void OnNetworkSpawn()
    {
        netHealth.OnValueChanged += OnNetHealthChanged;

        if (IsServer)
        {
            netHealth.Value = Health.Current;
            Health.Damaged += OnServerDamaged;
        }
        onHealthChanged?.Invoke(netHealth.Value, maxHealth);
    }

    public override void OnNetworkDespawn()
    {
        netHealth.OnValueChanged -= OnNetHealthChanged;
        Health.Damaged -= OnServerDamaged;
    }

    private void OnServerDamaged(int amount)
    {
        netHealth.Value = Health.Current;
    }

    private void OnNetHealthChanged(int previous, int current)
    {
        onHealthChanged?.Invoke(current, maxHealth);
        
        if (previous > 0 && current <= 0)
        {
            HandleDeath();
            
        }
    }

    private void HandleDeath()
    {
        OnDied?.Invoke();
        if (IsOwner)
        {
            anim.SetTrigger("Death");
        }
    }

    public void TakeDamage(int damage)
    {
        if (!IsServer || Health.IsDead) return;

        anim.SetTrigger("Hit");

        Health.TakeDamage(damage);

        
    }
}
