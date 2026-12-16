using UnityEngine;

public class FakeTargetable : ITargetable
{
    public bool IsTargetable { get; set; } = true;
    public Transform TargetTransform => null;
}