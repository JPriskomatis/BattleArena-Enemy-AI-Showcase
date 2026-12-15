using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cam;

    private void Start()
    {
        cam = Camera.main.transform;

        if(cam == null)
        {
            enabled = false;
        }
    }
    private void LateUpdate()
    {
        transform.forward = cam.forward;
    }
}

