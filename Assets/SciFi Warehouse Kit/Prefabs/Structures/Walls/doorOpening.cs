using UnityEngine;

public class doorOpening : MonoBehaviour
{
    [Header("Door Settings")]
    public bool isOpen = false;
    public float openHeight = 4.45f; // How far up (in local Y units) the door rises
    public float moveSpeed = 3.0f;  // Units per second

    private Transform doorTransform;
    private Vector3 closedLocalPos;
    private Vector3 openLocalPos;

    void Start()
    {
        // Searches direct and nested children for the exact object name
        doorTransform = FindChildByName(transform, "LP_Bay_Door_snaps");

        if (doorTransform == null)
        {
            Debug.LogWarning($"[doorOpening] Child named 'LP_Bay_Door_snaps' was not found under '{name}'.", this);
            enabled = false;
            return;
        }

        closedLocalPos = doorTransform.localPosition;
        openLocalPos = closedLocalPos + Vector3.up * openHeight;
    }

    void Update()
    {
        if (doorTransform == null) return;

        Vector3 targetPos = isOpen ? openLocalPos : closedLocalPos;
        doorTransform.localPosition = Vector3.MoveTowards(
            doorTransform.localPosition,
            targetPos,
            moveSpeed * Time.deltaTime
        );
    }

    private Transform FindChildByName(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == targetName)
                return child;

            Transform found = FindChildByName(child, targetName);
            if (found != null)
                return found;
        }
        return null;
    }
}