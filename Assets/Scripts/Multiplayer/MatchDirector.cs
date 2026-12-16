using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class MatchDirector : NetworkBehaviour
{
    [SerializeField] private float resultSeconds = 3f;
    [SerializeField] private UnityEvent onVictory;
    [SerializeField] private UnityEvent onDefeat;
    [SerializeField] private UnityEvent onReturnToMenu;
    private bool matchOver;
    public void EndMatchVictory()
    {
        if (!IsServer || matchOver) return;

        matchOver = true;
        VictoryRPC();
    }

    public void EndMatchDefeat()
    {
        if (!IsServer || matchOver) return;

        matchOver = true;
        DefeatRPC();
    }

    [Rpc(SendTo.Everyone)]
    private void DefeatRPC()
    {
        onDefeat?.Invoke();
        StartCoroutine(ReturnAfterDelay());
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
