using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class EnemySpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private List<GameObject> patrolPoints;
    [Tooltip("Server only, raised when the spawned enemy dies.")]
    [SerializeField] private UnityEvent onEnemiesDefeated;
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += OnSceneLoaded;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= OnSceneLoaded;
    }

    private void OnSceneLoaded(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (sceneName != gameObject.scene.name) return;
        
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        NetworkObject enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);

        //We register the listener of the event to when the enemy dies;
        enemy.GetComponent<EnemyAIBrain>().Health.Died += () => onEnemiesDefeated?.Invoke();

        var agent = enemy.GetComponent<BehaviorGraphAgent>();

        if(!agent.SetVariableValue("PatrolList", patrolPoints))
        {
            Debug.LogError("PatrolList not found on enemy graph", this);
        }

        enemy.Spawn(destroyWithScene: true);
    }
}
