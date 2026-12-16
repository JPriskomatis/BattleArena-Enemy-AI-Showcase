using UnityEngine;

public class DetectPlayer : MonoBehaviour
{
    [Header("Detection settings")]
    [SerializeField] private float detectionRadius = 10f;
    [SerializeField] private LayerMask detectionMask;
    [SerializeField] private bool showDebugVisuals = true;
    [SerializeField] private TargetSet targetSet;

    public GameObject DetectedTarget
    {
        get;
        set;
    }

    public GameObject UpdateDetector()
    {
        ITargetable nearest = null;
        float best = detectionRadius * detectionRadius;

        foreach (var target in targetSet.Targets)
        {
            if (!target.IsTargetable) continue;
            float d = (target.TargetTransform.position - transform.position).sqrMagnitude;
            if (d <= best) { best = d; nearest = target; }
        }

        DetectedTarget = nearest != null ? nearest.TargetTransform.gameObject : null;
        return DetectedTarget;
    }

    private void OnDrawGizmos()
    {
        if (!showDebugVisuals || !enabled) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }


}
