using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal linkedPortal;
    public Vector3 exitDirection;
    public float detectionRadius = 0.6f;

    private void Update()
    {
        if (linkedPortal == null) return;
        Camera cam = Camera.main;
        if (cam == null) return;

        if (Vector3.Distance(cam.transform.position, transform.position) < detectionRadius)
        {
            Teleport(cam.transform.root);
        }
    }

    private void Teleport(Transform rig)
    {
        Vector3 dir = linkedPortal.exitDirection;

        if (dir.sqrMagnitude == 0) return;

        Vector3 targetPos = linkedPortal.transform.position;

        if (dir.y > 0.5f)
        {
            targetPos += Vector3.down * 1.5f;
        }
        else if (dir.y < -0.5f)
        {
            targetPos += Vector3.up * 1.5f;
        }
        else
        {
            targetPos += dir * 1.5f;
        }

        rig.position = targetPos;
    }
}