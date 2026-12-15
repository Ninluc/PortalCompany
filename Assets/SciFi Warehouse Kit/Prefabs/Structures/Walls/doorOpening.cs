using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class doorOpening : MonoBehaviour
{
    [Header("Door Settings")]
    public bool isOpen = false;
    public float openHeight = 4.45f; // How far up (in local Y units) the door rises
    public float moveSpeed = 3.0f;  // Units per second

    [Header("Audio Settings")]
    public AudioClip openStartClip;
    public AudioClip openFinishClip;
    public AudioClip closeStartClip;
    public AudioClip closeFinishClip;
    [Range(0f, 1f)] public float volume = 1.0f;

    private Transform doorTransform;
    private AudioSource audioSource;
    private Vector3 closedLocalPos;
    private Vector3 openLocalPos;

    private bool previousIsOpen;
    private bool isMoving = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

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
        previousIsOpen = isOpen;
    }

    void Update()
    {
        if (doorTransform == null) return;

        // Detect state change from Inspector, script, or event
        if (isOpen != previousIsOpen)
        {
            previousIsOpen = isOpen;
            isMoving = true;
            PlayClip(isOpen ? openStartClip : closeStartClip);
        }

        Vector3 targetPos = isOpen ? openLocalPos : closedLocalPos;
        doorTransform.localPosition = Vector3.MoveTowards(
            doorTransform.localPosition,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        // Detect arrival at target position
        if (isMoving && Vector3.Distance(doorTransform.localPosition, targetPos) <= 0.001f)
        {
            doorTransform.localPosition = targetPos;
            isMoving = false;
            PlayClip(isOpen ? openFinishClip : closeFinishClip);
        }
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
    }

    public void SetDoorOpen(bool open)
    {
        isOpen = open;
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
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