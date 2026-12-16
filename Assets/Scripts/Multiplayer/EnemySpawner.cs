using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private List<GameObject> patrolPoints;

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

        var agent = enemy.GetComponent<BehaviorGraphAgent>();

        if(!agent.SetVariableValue("PatrolList", patrolPoints))
        {
            Debug.LogError("PatrolList not found on enemy graph", this);
        }

        enemy.Spawn(destroyWithScene: true);
    }
}
