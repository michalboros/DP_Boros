using System.Collections.Generic;
using UnityEngine;

public class KeyInteractivityManager : MonoBehaviour
{
    [Header("Assign all 3rd-layer key roots (GameObjects)")]
    public List<GameObject> keyObjects = new();

    private bool keysLocked = false;

   
    public void OnKeyHoverEnter()
    {
        if (keysLocked) return;
        keysLocked = true;

        foreach (var go in keyObjects)
        {
            if (!go) continue;
            foreach (var col in go.GetComponentsInChildren<Collider>(includeInactive: true))
                col.enabled = false;   
        }
    }

    
    public void ResetKeys()
    {
        keysLocked = false;

        foreach (var go in keyObjects)
        {
            if (!go) continue;
            foreach (var col in go.GetComponentsInChildren<Collider>(includeInactive: true))
                col.enabled = true;    
        }
    }
}
