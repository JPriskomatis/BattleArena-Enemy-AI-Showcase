using System;
using System.Linq;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MatchExit : MonoBehaviour
{
    [SerializeField] private string menuScene = "MainMenu";
    private bool exiting;

    private void Start()
    {
        NetworkManager.Singleton.OnClientStopped += OnNetworkStopped;
    }

    private void OnDestroy()
    {
        if(NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientStopped -= OnNetworkStopped;
        }
    }

    private void OnNetworkStopped(bool wasHost)
    {
        Exit();
    }

    public async void Exit()
    {
        if (exiting) return;

        exiting = true;

        foreach(var session in MultiplayerService.Instance.Sessions.Values.ToList())
        {
            try
            {
                await session.LeaveAsync();
            }
            catch(Exception e)
            {
                Debug.LogException(e);
            }
        }

        if (NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }

        SceneManager.LoadScene(menuScene);
    }
}
