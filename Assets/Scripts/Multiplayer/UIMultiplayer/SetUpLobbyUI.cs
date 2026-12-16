using TMPro;
using UnityEngine;

public class SetUpLobbyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI lobbyPlayersTxt;
    public void LobbyPlayersUI(int currentPlayers, int maxPlayers)
    {
        lobbyPlayersTxt.text = ("Players Joined: "+ currentPlayers.ToString() + "/"+ maxPlayers);
    }
}
