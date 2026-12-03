using UnityEngine;

public sealed class BuoyMotion : MonoBehaviour
{
    Vector3 origin;
    void Start() { origin = transform.position; }
    void Update() { transform.position = origin + new Vector3(1.3f*Mathf.Sin(Time.time), .15f*Mathf.Sin(2*Time.time), 0); }
}
