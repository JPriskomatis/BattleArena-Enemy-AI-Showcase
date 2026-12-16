using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TargetSet", menuName = "BattleArena/Target Set")]
public class TargetSet : ScriptableObject
{
    private readonly List<ITargetable> targets = new();
    public IReadOnlyList<ITargetable> Targets => targets;

    public void AddTargets(ITargetable target)
    {
        if(!targets.Contains(target)) targets.Add(target);
    }

    public void RemoveTargets(ITargetable target)
    {
        targets.Remove(target);
    }

    //since we have domain reload off, the assets needs to be clear every time at the start of each play session;
    private static readonly List<TargetSet> all = new();
    private void OnEnable()
    {
        targets.Clear();
        if (!all.Contains(this))
        {
            all.Add(this);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetAll()
    {
        foreach(var set in all)
        {
            set.targets.Clear();
        }
    }
}
