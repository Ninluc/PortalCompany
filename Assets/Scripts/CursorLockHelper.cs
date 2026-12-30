using UnityEngine;
using UnityEngine.InputSystem;

public class CursorLockHelper : MonoBehaviour
{
    private void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;
        Cursor.lockState = Cursor.lockState == CursorLockMode.Locked 
            ? CursorLockMode.None 
            : CursorLockMode.Locked;
                
        Cursor.visible = Cursor.lockState != CursorLockMode.Locked;
    }
}