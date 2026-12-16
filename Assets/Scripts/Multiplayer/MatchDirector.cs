using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class MatchDirector : NetworkBehaviour
{
    [SerializeField] private float resultSeconds = 3f;
    [SerializeField] private UnityEvent onVictory;
    [SerializeField] private UnityEvent onReturnToMenu;

    public void EndMatchVictory()
    {
        if (!IsServer) return;

        VictoryRPC();
    }

    [Rpc(SendTo.Everyone)]
    private void VictoryRPC()
    {
        onVictory?.Invoke();
        StartCoroutine(ReturnAfterDelay());
    }

    private IEnumerator ReturnAfterDelay()
    {
        yield return new WaitForSeconds(resultSeconds);
        onReturnToMenu?.Invoke();
    }
}
