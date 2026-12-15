using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawner : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;

    public override void OnNetworkSpawn()
    {
        if(!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += SpawnPlayers;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= SpawnPlayers;
    }

    private void SpawnPlayers(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (sceneName != gameObject.scene.name) return;

        for(int i = 0; i < clientsCompleted.Count; i++)
        {
            Transform spawnPoint = spawnPoints[i % spawnPoints.Length];

            NetworkObject player = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);
            player.SpawnAsPlayerObject(clientsCompleted[i], destroyWithScene: true);
        }   
    }
}
