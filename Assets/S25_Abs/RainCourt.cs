using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public sealed class RainCourt : MonoBehaviour
{
    Camera view;
    Collider floor;
    Transform traveler;
    Material water;
    Mesh stream;
    float phase;
    bool oldProbes;

    static Material Surface(Color color, float metal, float gloss)
    {
        var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Metallic", metal);
        material.SetFloat("_Smoothness", gloss);
        return material;
    }

    GameObject Shape(string label, PrimitiveType type, Vector3 position, Vector3 size, Material material)
    {
        var obj = GameObject.CreatePrimitive(type);
        obj.name = label;
        obj.transform.SetParent(transform, false);
        obj.transform.position = position;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    void Start()
    {
        oldProbes = QualitySettings.realtimeReflectionProbes;
        QualitySettings.realtimeReflectionProbes = true;
        view = new GameObject("Court camera").AddComponent<Camera>();
        view.transform.SetParent(transform);
        view.transform.position = new Vector3(0, 4.5f, -9);
        view.transform.LookAt(new Vector3(0, 0.8f, 1));
        view.fieldOfView = 49;
        var sun = new GameObject("Afternoon light").AddComponent<Light>();
        sun.transform.SetParent(transform);
        sun.type = LightType.Directional;
        sun.intensity = 2;
        sun.transform.rotation = Quaternion.Euler(45, -30, 0);
        var stone = Surface(new Color(.29f,.35f,.38f), 0, .2f);
        floor = Shape("Dry paving", PrimitiveType.Cube, new Vector3(0,-.15f,1),
            new Vector3(20,.3f,19), stone).GetComponent<Collider>();
        var copper = Surface(new Color(1,.19f,.025f), .2f, .55f);
        traveler = Shape("Moving orange capsule", PrimitiveType.Capsule, new Vector3(0,1.4f,2),
            new Vector3(1.35f,1.4f,1.35f), copper).transform;
        for (int i = -3; i <= 3; i++)
            Shape("Colonnade", PrimitiveType.Cylinder, new Vector3(i*2.4f,2,6), new Vector3(.55f,2,.55f), stone);
        Shape("Reflecting sphere", PrimitiveType.Sphere, new Vector3(0,1,0),
            Vector3.one*2, Surface(new Color(.9f,.92f,.96f), 1, 1)).layer = 2;
        water = Surface(new Color(.35f,.49f,.55f), .87f, .98f);
        stream = BuildStream();
        Stamp(new Vector3(-2,0,-1), -20);
    }

    static Mesh BuildStream()
    {
        const int sections = 64;
        var vertices = new Vector3[2*(sections+1)];
        var indices = new int[sections*6];
        for (int i=0; i<=sections; i++)
        {
            float t = (float)i/sections;
            float z = (t-.5f)*3.4f;
            float bend = .27f*Mathf.Sin(7*t);
            float width = Mathf.Sqrt(Mathf.Max(0, 4*t*(1-t))) *
                (.36f + .09f*Mathf.Sin(21*t) + .035f*Mathf.Cos(47*t));
            int j = i*2;
            vertices[j] = new Vector3(bend-width,0,z);
            vertices[j+1] = new Vector3(bend+width,0,z);
            if (i == sections) break;
            int k = i*6;
            indices[k]=j; indices[k+1]=j+2; indices[k+2]=j+1;
            indices[k+3]=j+1; indices[k+4]=j+2; indices[k+5]=j+3;
        }
        var mesh = new Mesh { name = "Meandering runoff", vertices = vertices, triangles = indices };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    void Stamp(Vector3 point, float angle)
    {
        var decal = new GameObject("Runoff mesh decal", typeof(MeshFilter), typeof(MeshRenderer));
        decal.transform.SetParent(transform);
        decal.transform.SetPositionAndRotation(point+Vector3.up*.008f, Quaternion.Euler(0,angle,0));
        decal.GetComponent<MeshFilter>().sharedMesh = stream;
        var renderer = decal.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = water;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    void Update()
    {
        var keys = Keyboard.current;
        float speed = keys != null && keys.leftArrowKey.isPressed ? -1.6f :
            keys != null && keys.rightArrowKey.isPressed ? 1.6f : .65f;
        phase += Time.deltaTime*speed;
        traveler.position = new Vector3(3.5f*Mathf.Sin(phase),1.4f,2.4f*Mathf.Cos(phase));
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame &&
            Physics.Raycast(view.ScreenPointToRay(mouse.position.ReadValue()), out var hit) && hit.collider == floor)
            Stamp(hit.point, (hit.point.x*27 + hit.point.z*19) % 180);
    }

    void OnDestroy() { QualitySettings.realtimeReflectionProbes = oldProbes; }
}
