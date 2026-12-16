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
    public void EndMatch(bool outcome)
    {
        if (!IsServer || matchOver) return;

        matchOver = true;

        OutcomeRPC(outcome);

    }


    [Rpc(SendTo.Everyone)]
    private void OutcomeRPC(bool outcome)
    {
        if (outcome)
        {
            onVictory?.Invoke();
        }
        else
        {
            onDefeat?.Invoke();
        }
        StartCoroutine(ReturnAfterDelay());
    }

    private IEnumerator ReturnAfterDelay()
    {
        yield return new WaitForSeconds(resultSeconds);
        onReturnToMenu?.Invoke();
    }
}
