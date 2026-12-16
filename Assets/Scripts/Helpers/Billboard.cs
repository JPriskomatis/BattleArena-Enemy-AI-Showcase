using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cam;

    private void Start()
    {
        cam = Camera.main ? Camera.main.transform : null;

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

