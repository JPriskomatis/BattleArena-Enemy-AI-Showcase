using BattleArena.Core;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UI;

public class EnemyAIBrain : NetworkBehaviour, IDamageable
{
    [Header("Stats")]
    [Tooltip("Starting and maximum health. Server applies damage; clients only mirror it.")]
    [SerializeField, Min(1)] private int maxHealth = 100;

    [Header("Components")]
    [SerializeField] private Animator anim;

    [Header("UI")]
    [Tooltip("Shows the current AI state on every client.")]
    [SerializeField] private TMP_Text stateLabel;

    [Header("Events")]
    [Tooltip("Raised on every machine when health changes. Args: (current, max).")]
    [SerializeField] private UnityEvent<int, int> onHealthChanged;
    [Tooltip("Server only. Wire: BehaviorGraphAgent.End, NavMeshAgent.enabled=false, AttackAction.FinishAttack.")]
    [SerializeField] private UnityEvent onDied;

    // Network state: written by the server, read everywhere;
    private readonly NetworkVariable<int> netHealth =
        new(writePerm: NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<AIStates> netStates =
        new(writePerm: NetworkVariableWritePermission.Server);

    // Cached references;
    private NetworkAnimator netAnim;
    private AIMovement aiMovement;

    public Health Health { get; private set; }

    private void Awake()
    {
        anim = GetComponent<Animator>();
        netAnim = GetComponent<NetworkAnimator>();
        aiMovement = GetComponent<AIMovement>();

        Health = new Health(maxHealth);
        Health.Died += OnDied;
    }


    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        netHealth.OnValueChanged += OnNetHealthChanged;
        netStates.OnValueChanged += OnStateChanged;
        ShowState(netStates.Value);
        onHealthChanged?.Invoke(netHealth.Value, maxHealth);

        // Server runs the AI, so IsServer rather than IsOwner
        if (IsServer)
        {
            netHealth.Value = Health.Current;
            Health.Damaged += OnServerDamaged;
            return;
        }
        GetComponent<NavMeshAgent>().enabled = false;
        aiMovement.enabled = false;
        enabled = false;
    }

    public override void OnNetworkDespawn()
    {
        netHealth.OnValueChanged -= OnNetHealthChanged;
        netStates.OnValueChanged -= OnStateChanged;
        if (IsServer) Health.Damaged -= OnServerDamaged;
        base.OnNetworkDespawn();
    }

    public void SetState(AIStates state)
    {
        if (IsServer) netStates.Value = state;
    }
    private void OnServerDamaged(int amount) => netHealth.Value = Health.Current;
    private void OnStateChanged(AIStates previous, AIStates current) => ShowState(current);

    private void ShowState(AIStates state)
    {
        if(stateLabel != null) stateLabel.text = stateLabel.text = $"Current State: {state}";
    }

    private void OnNetHealthChanged(int previous, int current)
    {
        Debug.Log($"[{(IsServer ? "Server" : "Client")}] Enemy health: {previous} -> {current}", this);

        onHealthChanged?.Invoke(current, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (Health.IsDead) return;

        Health.TakeDamage(damage);
        if (!Health.IsDead) netAnim.SetTrigger("Hit");
    }

    private void OnDied()
    {
        SetState(AIStates.Death);
        netAnim.ResetTrigger("Attack");
        netAnim.SetTrigger("Death");

        onDied?.Invoke();
        // The agent will enter the Death state
        Debug.Log($"{name} died", this);
    }
}