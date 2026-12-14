using System;
using TMPro;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetTextAction", story: "Set [UIState] text to [CurrentState]", category: "Action", id: "d19696b5c1c6fe07dd77494afa6f3dcb")]
public partial class SetTextAction : Action
{
    [SerializeReference] public BlackboardVariable<AIStates> CurrentState;
    [SerializeReference] public BlackboardVariable<TMP_Text> UIState;

    protected override Status OnStart()
    {
        var brain = GameObject.GetComponent<EnemyAIBrain>();
        if(brain != null) brain.SetState(CurrentState.Value);

        if (UIState == null || UIState.Value == null) return Status.Failure;

        UIState.Value.text = $"Current State: {CurrentState.Value}";

        return Status.Success;
    }
}