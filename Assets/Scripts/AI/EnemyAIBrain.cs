using BattleArena.Core;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAIBrain : NetworkBehaviour, IDamageable
{
    [Header("Enemy Stats")]
    [SerializeField] private int maxHealth = 100;
    private readonly NetworkVariable<int> netHealth = new(writePerm: NetworkVariableWritePermission.Server);

    [Header("Enemy Components")]
    [SerializeField] private Animator anim;
    private NetworkAnimator netAnim;

    [Header("AI Components")]
    private AIMovement aiMovement;

    public Health Health { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text stateLabel;

    private readonly NetworkVariable<AIStates> netStates = new(writePerm: NetworkVariableWritePermission.Server);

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
    }

    public void TakeDamage(int damage)
    {
        if (Health.IsDead) return;

        Health.TakeDamage(damage);
        if (!Health.IsDead) netAnim.SetTrigger("Hit");
    }

    private void OnDied()
    {
        // The agent will enter the Death state
        Debug.Log($"{name} died", this);
    }
}