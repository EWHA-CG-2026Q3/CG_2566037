using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public sealed class PuddleBrush : MonoBehaviour
{
    public DecalProjector stamp;
    Vector3 last;
    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.isPressed) return;
        var ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        if (!Physics.Raycast(ray, out var hit) || hit.collider.gameObject != gameObject) return;
        if (!pointer.press.wasPressedThisFrame && Vector3.Distance(hit.point, last) < .9f) return;
        var angle = pointer.press.wasPressedThisFrame ? 20 : Mathf.Atan2(hit.point.x-last.x, hit.point.z-last.z)*Mathf.Rad2Deg;
        Instantiate(stamp, hit.point + Vector3.up*.15f, Quaternion.Euler(90,angle,0));
        last = hit.point;
    }
}
