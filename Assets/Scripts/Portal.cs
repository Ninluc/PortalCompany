using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal linkedPortal;
    public Vector3 exitDirection;
    
    // Délai pour éviter que le joueur ne repasse instantanément dans l'autre portail
    private float lastTeleportTime = -10f; 
    private float cooldown = 1f;

    private void OnTriggerEnter(Collider other)
    {
        // 1. On ne téléporte que si c'est un corps physique (CharacterController)
        if (other.GetComponent<CharacterController>() == null) return;
        
        // 2. On respecte le cooldown
        if (Time.time - lastTeleportTime < cooldown) return;

        if (linkedPortal == null) return;

        Teleport(other.transform.root);
        
        // 3. On lance le timer
        lastTeleportTime = Time.time;
    }

    private void Teleport(Transform rig)
    {
        Vector3 dir = linkedPortal.exitDirection;
        if (dir.sqrMagnitude == 0) return;

        Vector3 targetPos = linkedPortal.transform.position;

        if (dir.y > 0.5f) targetPos += Vector3.down * 1.5f;
        else if (dir.y < -0.5f) targetPos += Vector3.up * 1.5f;
        else targetPos += dir * 1.5f;
 
        rig.position = targetPos;
    }
}