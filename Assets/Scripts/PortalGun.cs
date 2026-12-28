using UnityEngine;

public class PortalGun : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("Le prefab du portail à instancier")]
    public GameObject portalPrefab;
    
    [Tooltip("Distance maximale de tir")]
    public float maxDistance = 20f;

    public void Trigger()
    {
        Debug.Log("Shoot triggered");
        
        var ray = new Ray(transform.position, transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance)) return;
        if (portalPrefab == null) return;
        Debug.Log("Ray has encountered a " + hit.collider.name + " with " + hit.collider.gameObject.name);
        var renderer = portalPrefab.GetComponent<MeshRenderer>();
        
        float thickness = renderer != null ? renderer.bounds.extents.z : 0f;
        float offset = thickness + 0.01f;

        Vector3 spawnPos = hit.point + hit.normal * offset;
        Instantiate(portalPrefab, spawnPos, Quaternion.LookRotation(-hit.normal));
    }
}