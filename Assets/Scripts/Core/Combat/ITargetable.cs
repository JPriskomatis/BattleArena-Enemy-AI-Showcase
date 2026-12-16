using UnityEngine;

public interface ITargetable
{
    bool IsTargetable { get; }
    Transform TargetTransform { get; }
}
