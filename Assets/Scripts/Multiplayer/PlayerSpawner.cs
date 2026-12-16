using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PlayerSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [Tooltip("Server only, fired when all players die.")]
    [SerializeField] private UnityEvent onAllPlayersDefeated;

    private readonly HashSet<ulong> playerIDs = new();
    public override void OnNetworkSpawn()
    {
        if(!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += SpawnPlayers;
        NetworkManager.OnClientDisconnectCallback += HandlePlayerDisconnect;
    }

    private void HandlePlayerDisconnect(ulong disconnectedClientID)
    {
        HandlePlayerDefeat(disconnectedClientID);
    }

    private void SpawnPlayers(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (sceneName != gameObject.scene.name) return;
        
        playerIDs.Clear();

        for (int i = 0; i < clientsCompleted.Count; i++)
        {
            Transform spawnPoint = spawnPoints[i % spawnPoints.Length];

            NetworkObject player = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);

            //Each player that spawns in registers a listener for when they die to invoke the unityEvent;

            var currentPlayerID = clientsCompleted[i];
            player.GetComponent<PlayerHealth>().Health.Died += () => HandlePlayerDefeat(currentPlayerID);
            player.SpawnAsPlayerObject(currentPlayerID, destroyWithScene: true);

            playerIDs.Add(currentPlayerID);
        }   
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= SpawnPlayers;
        NetworkManager.OnClientDisconnectCallback -= HandlePlayerDisconnect;

    }

    private void HandlePlayerDefeat(ulong playerID)
    {
        playerIDs.Remove(playerID);

        if(playerIDs.Count == 0)
        {
            onAllPlayersDefeated?.Invoke();
        }
    }
}
