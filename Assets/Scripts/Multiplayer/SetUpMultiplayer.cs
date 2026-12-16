using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.Events;

public class SetUpMultiplayer : MonoBehaviour
{
    [SerializeField] private TMP_InputField playerName;
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private int maxPlayers = 2;

    [Tooltip("Host only. Passes the join code")]
    [SerializeField] private UnityEvent<string> onSessionCreated;
    [SerializeField] private UnityEvent<string> onError;

    private IHostSession hostSession;
    private bool busy;

    public async void StartClient()
    {
        if(busy || string.IsNullOrWhiteSpace(playerName.text) || string.IsNullOrWhiteSpace(joinCodeInput.text)) return;

        busy = true;

        try
        {
            LocalPlayerProfile.Name = playerName.text;

            await EnsureSignedInAsync();
            await MultiplayerService.Instance.JoinSessionByCodeAsync(joinCodeInput.text);
        }
        catch(Exception e)
        {
            Debug.LogException(e); onError?.Invoke(e.Message);
        }
        finally
        {
            busy = false;
        }
    }
    public async void StartHost()
    {
        if (busy || string.IsNullOrWhiteSpace(playerName.text)) return;

        busy = true;

        try
        {
            LocalPlayerProfile.Name = playerName.text;
            await EnsureSignedInAsync();

            var options = new SessionOptions { MaxPlayers = maxPlayers, IsPrivate = true }.WithRelayNetwork();

            hostSession = await MultiplayerService.Instance.CreateSessionAsync(options);
            onSessionCreated?.Invoke(hostSession.Code);
        }
        catch (Exception e)
        {
            Debug.LogException(e); onError?.Invoke(e.Message);
        
        }
        finally
        {
            busy = false;
        }
    }

    private static async Task EnsureSignedInAsync()
    {
        if (UnityServices.State == ServicesInitializationState.Uninitialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        Debug.Log($"Signed in as {AuthenticationService.Instance.PlayerId}");
    }

    public async void LockSession()
    {
        if (hostSession == null) return;

        try
        {
            hostSession.IsLocked = true;
            await hostSession.SavePropertiesAsync();
        }
        catch(Exception e)
        {
            Debug.LogException(e);
        }
    }

    
}
