using UnityEngine;

public class PortalGun : MonoBehaviour
{
    public GameObject portalPrefab;
    public float maxDistance = 20f;
    public Material blueMaterial;
    public Material orangeMaterial;

    private GameObject bluePortal;
    private GameObject orangePortal;
    private bool nextIsBlue = true;

    public void Trigger()
    {
        var ray = new Ray(transform.position, transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance)) return;
        if (portalPrefab == null) return;

        var renderer = portalPrefab.GetComponent<MeshRenderer>();
        float offset = (renderer != null ? renderer.bounds.extents.z : 0f) + 0.01f;
        Vector3 spawnPos = hit.point + hit.normal * offset;

        if (nextIsBlue)
        {
            if (bluePortal != null) Destroy(bluePortal);
            bluePortal = CreatePortal(spawnPos, hit.normal, blueMaterial);
        }
        else
        {
            if (orangePortal != null) Destroy(orangePortal);
            orangePortal = CreatePortal(spawnPos, hit.normal, orangeMaterial);
        }

        LinkPortals();
        nextIsBlue = !nextIsBlue;
        Debug.DrawRay(hit.point, hit.normal * 2f, Color.red, 3f);
    }

    private GameObject CreatePortal(Vector3 position, Vector3 normal, Material material)
    {
        GameObject portal = Instantiate(portalPrefab, position, Quaternion.LookRotation(-normal));
        portal.GetComponent<MeshRenderer>().material = material;
        portal.GetComponent<Portal>().exitDirection = normal;
    
        return portal;
    }

    private void LinkPortals()
    {
        if (bluePortal == null || orangePortal == null) return;

        var pBlue = bluePortal.GetComponent<Portal>();
        var pOrange = orangePortal.GetComponent<Portal>();

        if (pBlue == null || pOrange == null) return;
        pBlue.linkedPortal = pOrange;
        pOrange.linkedPortal = pBlue;
        Debug.Log("Portails liés avec succès !");
    }
}