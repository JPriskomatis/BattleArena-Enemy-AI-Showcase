using System;
using TMPro;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetTextAction", story: "Set enemy state to [CurrentState]", category: "Action", id: "d19696b5c1c6fe07dd77494afa6f3dcb")]
public partial class SetTextAction : Action
{
    [SerializeReference] public BlackboardVariable<AIStates> CurrentState;

    protected override Status OnStart()
    {
        if(!GameObject.TryGetComponent(out EnemyAIBrain brain))
        {
            Debug.LogError("No EnemyAIBrain on "+GameObject.name);
            return Status.Failure;
        }

        brain.SetState(CurrentState.Value);
        return Status.Success;
    }
}