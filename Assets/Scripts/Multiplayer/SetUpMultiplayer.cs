using TMPro;
using Unity.Netcode;
using UnityEngine;

public class SetUpMultiplayer : MonoBehaviour
{
    [SerializeField] private TMP_InputField playerName;

    public void StartClient()
    {
        if (playerName.text == "") return;

        LocalPlayerProfile.Name = playerName.text;
        NetworkManager.Singleton.StartClient();
    }
    public void StartHost()
    {
        if (playerName.text == "") return;

        LocalPlayerProfile.Name = playerName.text;
        NetworkManager.Singleton.StartHost();
    }

    public void StartServer()
    {

        NetworkManager.Singleton.StartServer();
    }
}
