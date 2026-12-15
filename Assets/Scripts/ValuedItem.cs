using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody), typeof(XRGrabInteractable))]
public sealed class ValuedItem : MonoBehaviour
{
    [SerializeField, Min(1), Tooltip("Value added to a shelf when this item is deposited.")]
    private int value = 1;

    private Rigidbody body;
    private XRGrabInteractable grabInteractable;
    private bool deposited;

    public int Value => value;
    public bool IsDeposited => deposited;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    public bool TryDeposit(float maximumSpeed)
    {
        if (deposited || grabInteractable.isSelected || body.isKinematic)
        {
            return false;
        }

        if (body.linearVelocity.sqrMagnitude > maximumSpeed * maximumSpeed)
        {
            return false;
        }

        deposited = true;
        grabInteractable.enabled = false;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        return true;
    }

    private void OnValidate()
    {
        value = Mathf.Max(1, value);
    }
}
