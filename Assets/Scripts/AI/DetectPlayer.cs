using UnityEngine;

public class DetectPlayer : MonoBehaviour
{
    [Header("Detection settings")]
    [SerializeField] private float detectionRadius = 10f;
    [SerializeField] private LayerMask detectionMask;
    [SerializeField] private bool showDebugVisuals = true;

    public GameObject DetectedTarget
    {
        get;
        set;
    }

    public GameObject UpdateDetector()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius, detectionMask);

        GameObject nearest = null;
        float best = float.MaxValue;

        foreach (var collider in colliders)
        {
            float d = (collider.transform.position - transform.position).sqrMagnitude;
            if (d < best)
            {
                best = d;
                nearest = collider.transform.root.gameObject;
            }
        }
        DetectedTarget = nearest;

        return DetectedTarget;
    }

    private void OnDrawGizmos()
    {
        if (!showDebugVisuals || !enabled) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }


}
