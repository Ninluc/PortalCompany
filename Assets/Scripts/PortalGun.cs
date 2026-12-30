using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(AudioSource), typeof(XRGrabInteractable))]
public class PortalGun : MonoBehaviour
{
    public GameObject portalPrefab;
    public float maxDistance = 20f;
    public Material blueMaterial;
    public Material orangeMaterial;

    [SerializeField] private Renderer portalGunGlass;
    [SerializeField] private AudioClip ambientLoop;
    [SerializeField] private AudioClip blueShot;
    [SerializeField] private AudioClip orangeShot;

    private GameObject bluePortal;
    private GameObject orangePortal;
    private bool nextIsBlue = true;
    private XRGrabInteractable grabInteractable;
    private AudioSource audioSource;
    private Material glassMaterial;
    private Color originalGlassColor;
    private Color originalEmissionColor;
    private bool hasBaseColor;
    private bool hasEmissionColor;
    private bool hadEmissionKeyword;
    private int glassBaseColorId;
    private int glassEmissionColorId;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int BaseColorFactorId = Shader.PropertyToID("baseColorFactor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int EmissiveFactorId = Shader.PropertyToID("emissiveFactor");

    private void Awake()
    {
        if (!Application.isPlaying) return;
        Initialize();
    }

    private void Initialize()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = 20f;

        if (portalGunGlass == null || glassMaterial != null) return;

        glassMaterial = portalGunGlass.material;
        glassBaseColorId = glassMaterial.HasProperty(BaseColorFactorId)
            ? BaseColorFactorId
            : glassMaterial.HasProperty(BaseColorId)
                ? BaseColorId
                : glassMaterial.HasProperty(ColorId) ? ColorId : 0;
        glassEmissionColorId = glassMaterial.HasProperty(EmissiveFactorId)
            ? EmissiveFactorId
            : glassMaterial.HasProperty(EmissionColorId) ? EmissionColorId : 0;
        hasBaseColor = glassBaseColorId != 0;
        hasEmissionColor = glassEmissionColorId != 0;
        if (hasBaseColor)
            originalGlassColor = glassMaterial.GetColor(glassBaseColorId);

        if (hasEmissionColor)
        {
            originalEmissionColor = glassMaterial.GetColor(glassEmissionColorId);
            hadEmissionKeyword = glassEmissionColorId == EmissionColorId
                && glassMaterial.IsKeywordEnabled("_EMISSION");
        }
    }

    private void OnEnable()
    {
        if (!Application.isPlaying) return;

        Initialize();

        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnReleased);
        }

        if (!Application.isPlaying) return;

        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = null;
        }

        SetGlassColor(false);
    }

    private void OnDestroy()
    {
        if (glassMaterial == null) return;

        if (Application.isPlaying)
            Destroy(glassMaterial);
        else
            DestroyImmediate(glassMaterial);
    }

    public void Trigger()
    {
        var ray = new Ray(transform.position, transform.forward);
        var hits = Physics.RaycastAll(ray, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

        RaycastHit hit = default;
        bool foundTarget = false;
        foreach (var candidate in hits)
        {
            Transform hitTransform = candidate.collider.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform))
                continue;

            hit = candidate;
            foundTarget = true;
            break;
        }

        if (!foundTarget || portalPrefab == null) return;

        var renderer = portalPrefab.GetComponent<MeshRenderer>();
        float offset = (renderer != null ? renderer.bounds.extents.z : 0f) + 0.01f;
        Vector3 spawnPos = hit.point + hit.normal * offset;

        if (nextIsBlue)
        {
            if (bluePortal != null) Destroy(bluePortal);
            bluePortal = CreatePortal(spawnPos, hit.normal, blueMaterial);
            if (blueShot != null) audioSource.PlayOneShot(blueShot);
        }
        else
        {
            if (orangePortal != null) Destroy(orangePortal);
            orangePortal = CreatePortal(spawnPos, hit.normal, orangeMaterial);
            if (orangeShot != null) audioSource.PlayOneShot(orangeShot);
        }

        LinkPortals();
        nextIsBlue = !nextIsBlue;
        SetGlassColor(true);
        Debug.DrawRay(hit.point, hit.normal * 2f, Color.red, 3f);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        SetGlassColor(true);
        if (ambientLoop == null) return;

        audioSource.clip = ambientLoop;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;
        SetGlassColor(false);
    }

    private void SetGlassColor(bool illuminated)
    {
        if (glassMaterial == null) return;

        Material portalMaterial = nextIsBlue ? blueMaterial : orangeMaterial;
        if (portalMaterial == null) return;

        int portalColorId = portalMaterial.HasProperty(BaseColorId) ? BaseColorId : ColorId;
        Color portalColor = portalMaterial.GetColor(portalColorId);

        if (hasBaseColor)
            glassMaterial.SetColor(glassBaseColorId, illuminated ? portalColor : originalGlassColor);

        if (!hasEmissionColor) return;

        if (glassEmissionColorId == EmissionColorId && illuminated)
            glassMaterial.EnableKeyword("_EMISSION");
        else if (glassEmissionColorId == EmissionColorId && !hadEmissionKeyword)
            glassMaterial.DisableKeyword("_EMISSION");

        glassMaterial.SetColor(glassEmissionColorId, illuminated ? portalColor * 2f : originalEmissionColor);
    }

    private GameObject CreatePortal(Vector3 position, Vector3 normal, Material material)
    {
        GameObject portal = Instantiate(portalPrefab, position, Quaternion.LookRotation(-normal));
        var portalRenderer = portal.GetComponent<MeshRenderer>();
        if (portalRenderer != null && material != null)
            portalRenderer.material = material;

        if (material != null)
        {
            var portalColor = material.HasProperty(BaseColorId)
                ? material.GetColor(BaseColorId)
                : material.color;
            foreach (var particles in portal.GetComponentsInChildren<ParticleSystem>())
            {
                var main = particles.main;
                main.startColor = portalColor;
            }
        }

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