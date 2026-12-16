using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyManager : NetworkBehaviour
{
    [SerializeField] private int current = 0;
    [SerializeField] private int requiredPlayers = 2;
    [SerializeField] private string sceneToLoad = "ArenaScene";

    [SerializeField] UnityEvent<int, int> onPlayerCountChanged;
    [SerializeField] UnityEvent onJoinedLobby;
    [Tooltip("Raised only on the host. Show the Start button.")]
    [SerializeField] private UnityEvent onIsHost;
    [Tooltip("Server only, raised just before the arena loads")]
    [SerializeField] private UnityEvent onGameStarting;



    private readonly NetworkVariable<int> playerCount = new(writePerm: NetworkVariableWritePermission.Server);


    public override void OnNetworkSpawn()
    {
        playerCount.OnValueChanged += OnPlayerCountChanged;
        onPlayerCountChanged?.Invoke(playerCount.Value, requiredPlayers);
        onJoinedLobby?.Invoke();

        if (!IsServer) return;

        //For server only;
        NetworkManager.OnClientConnectedCallback += RefreshPlayerCount;
        NetworkManager.OnClientDisconnectCallback += RefreshPlayerCount;
        RefreshPlayerCount(NetworkManager.LocalClientId);
        onIsHost?.Invoke();
    }

    public override void OnNetworkDespawn()
    {
        playerCount.OnValueChanged -= OnPlayerCountChanged;

        if (!IsServer) return;
        NetworkManager.OnClientConnectedCallback -= RefreshPlayerCount;
        NetworkManager.OnClientDisconnectCallback -= RefreshPlayerCount;
    }

    public void StartGame()
    {
        if(!IsServer || playerCount.Value < requiredPlayers) return;

        onGameStarting?.Invoke();
        var status = NetworkManager.SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);

        if(status != SceneEventProgressStatus.Started)
        {
            Debug.LogWarning("Failed to load "+sceneToLoad.ToString()+ this);
        }

        Debug.Log(status.ToString());
    }

    private void OnPlayerCountChanged(int previous, int current)
    {
        onPlayerCountChanged?.Invoke(current, requiredPlayers);
    }

    private void RefreshPlayerCount(ulong obj)
    {
        playerCount.Value = NetworkManager.ConnectedClientsIds.Count;
    }



}
