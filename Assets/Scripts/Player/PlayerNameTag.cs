using System.Text;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class PlayerNameTag : NetworkBehaviour
{
    [SerializeField] private UnityEvent<string> onNameChanged;

    private readonly NetworkVariable<FixedString32Bytes> playerName =
        new(writePerm: NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        playerName.OnValueChanged += OnNameChanged;
        onNameChanged?.Invoke(playerName.Value.ToString());

        //Only my own player sends my name;
        if (IsOwner) SubmitNameRpc(LocalPlayerProfile.Name);
    }

    public override void OnNetworkDespawn()
    {
        playerName.OnValueChanged -= OnNameChanged;
    }

    [Rpc(SendTo.Server)]
    private void SubmitNameRpc(string newName)
    {
        //Server-side guard: FixedString32Bytes throws if the text is too long;
        if (Encoding.UTF8.GetByteCount(newName) > FixedString32Bytes.UTF8MaxLengthInBytes) return;
        playerName.Value = new FixedString32Bytes(newName);
    }

    private void OnNameChanged(FixedString32Bytes previous, FixedString32Bytes current)
    {
        onNameChanged?.Invoke(current.ToString());
    }
}