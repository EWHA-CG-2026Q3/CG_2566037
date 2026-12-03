
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ShieldImpact : MonoBehaviour
{
    private MaterialPropertyBlock impact;

    void Awake()
    {
        impact = new MaterialPropertyBlock();
    }

    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;
        var ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        if (!Physics.Raycast(ray, out var hit) || hit.collider.gameObject != gameObject) return;
        impact.SetVector("_ImpactPosition", hit.point);
        impact.SetFloat("_ImpactTime", Time.time);
        GetComponent<Renderer>().SetPropertyBlock(impact);
    }
}