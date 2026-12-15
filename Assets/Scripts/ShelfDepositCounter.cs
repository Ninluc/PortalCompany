using TMPro;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class ShelfDepositCounter : MonoBehaviour
{
    [SerializeField, Min(1), Tooltip("Total item value required to open the target door.")]
    private int requiredValue = 10;
    [SerializeField, Min(0f), Tooltip("Items are deposited once their speed in the zone falls below this value.")]
    private float maximumDepositSpeed = 0.25f;
    [SerializeField, Tooltip("Assign the doorOpening component on this level's exit door.")]
    private doorOpening targetDoor;
    [SerializeField] private TextMeshPro counterDisplay;

    private int depositedValue;
    private bool warnedAboutMissingDoor;

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        RefreshCounter();
    }

    private void OnTriggerStay(Collider other)
    {
        var item = other.GetComponentInParent<ValuedItem>();
        if (item == null || !item.TryDeposit(maximumDepositSpeed))
        {
            return;
        }

        depositedValue += item.Value;
        RefreshCounter();

        if (depositedValue < requiredValue)
        {
            return;
        }

        if (targetDoor == null)
        {
            if (!warnedAboutMissingDoor)
            {
                Debug.LogWarning("Assign this shelf's target door before play; the value goal has been reached.", this);
                warnedAboutMissingDoor = true;
            }

            return;
        }

        targetDoor.SetDoorOpen(true);
    }

    private void OnValidate()
    {
        requiredValue = Mathf.Max(1, requiredValue);
        maximumDepositSpeed = Mathf.Max(0f, maximumDepositSpeed);

        var zone = GetComponent<BoxCollider>();
        if (zone != null)
        {
            zone.isTrigger = true;
        }

        RefreshCounter();
    }

    private void RefreshCounter()
    {
        if (counterDisplay == null)
        {
            return;
        }

        counterDisplay.text = $"VALUE {depositedValue} / {requiredValue}";
        counterDisplay.color = depositedValue >= requiredValue ? Color.green : Color.white;
    }
}
