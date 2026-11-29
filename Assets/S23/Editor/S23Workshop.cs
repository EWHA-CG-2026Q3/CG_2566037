using System.Collections.Generic;
using System.IO;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Splines;

public static class S23Workshop
{
    const string Folder = "Assets/S23/";
    const string ScenePath = Folder + "VinePavilion.unity";

    static T Save<T>(T value, string file) where T : Object
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(Folder + file);
        if (existing) { Object.DestroyImmediate(value); return existing; }
        AssetDatabase.CreateAsset(value, Folder + file);
        return value;
    }

    static Material Paint(string name, Color color, bool outline = false)
    {
        var mat = new Material(Shader.Find("S23/Toon Ink"));
        mat.SetColor("_Tint", color);
        if (!outline) mat.SetShaderPassEnabled("SRPDefaultUnlit", false);
        return Save(mat, name + ".mat");
    }

    static Mesh Patch(string name, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        const int n = 16;
        var vertices = new List<Vector3>(); var uv = new List<Vector2>();
        var colors = new List<Color>(); var indices = new List<int>();
        for (int y = 0; y <= n; y++)
        for (int x = 0; x <= n; x++)
        {
            float u = x / (float)n, v = y / (float)n;
            vertices.Add(Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(c,d,u),v));
            uv.Add(new Vector2(u,v));
            colors.Add(Color.Lerp(new Color(.72f,.83f,.69f), Color.white, (u+v)/2));
            if (x == n || y == n) continue;
            int i = y*(n+1)+x;
            indices.AddRange(new[]{i,i+n+1,i+1,i+1,i+n+1,i+n+2});
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(vertices); mesh.SetUVs(0,uv); mesh.SetColors(colors);
        mesh.SetTriangles(indices,0); mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
        return Save(mesh,name+".asset");
    }

    static GameObject Display(string name, Mesh mesh, Material mat)
    {
        var go = new GameObject(name);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    static Texture2D LeafTexture()
    {
        const int n = 128;
        var tex = new Texture2D(n,n);
        for (int y=0; y<n; y++)
        for (int x=0; x<n; x++)
        {
            float u=x/(n-1f), v=y/(n-1f);
            float mid=Mathf.Abs(u-v);
            float ribs=Mathf.Abs(Mathf.Repeat((u+v)*3-mid*2,1)-.5f);
            tex.SetPixel(x,y,mid<.018f || ribs<.035f ? new Color(.64f,.83f,.34f) :
                Color.Lerp(new Color(.12f,.37f,.18f),new Color(.32f,.64f,.22f),(u+v)/2));
        }
        tex.Apply();
        return Save(tex,"LeafVeins.asset");
    }

    static float Relief(float u, float v)
    {
        float distance=Mathf.Abs(u-v);
        float rib=Mathf.Abs(Mathf.Repeat((u+v)*3-distance*2,1)-.5f);
        return .7f*Mathf.Exp(-distance*distance*1800)+.3f*Mathf.Exp(-rib*rib*500);
    }

    static Material LeafMaterial()
    {
        const int size=128;
        var normal=new Texture2D(size,size,TextureFormat.RGBA32,false,true);
        var ao=new Texture2D(size,size,TextureFormat.RGBA32,false,true);
        float step=1f/(size-1);
        for(int y=0;y<size;y++)
        for(int x=0;x<size;x++)
        {
            float u=x*step,v=y*step;
            float dx=Relief(u+step,v)-Relief(u-step,v);
            float dy=Relief(u,v+step)-Relief(u,v-step);
            Vector3 n=new Vector3(-dx,-dy,1).normalized;
            normal.SetPixel(x,y,new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1));
            ao.SetPixel(x,y,Color.white*Mathf.Lerp(.79f,1,Relief(u,v)));
        }
        normal.Apply(); ao.Apply();
        var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetTexture("_BaseMap",LeafTexture());
        mat.SetTexture("_BumpMap",Save(normal,"LeafNormal.asset"));
        mat.SetTexture("_OcclusionMap",Save(ao,"LeafOcclusion.asset"));
        mat.EnableKeyword("_NORMALMAP"); mat.EnableKeyword("_OCCLUSIONMAP");
        mat.SetFloat("_Cull",0); mat.SetFloat("_Smoothness",.22f);
        return Save(mat,"Leaf.mat");
    }

    [MenuItem("S23/Open Vine Pavilion")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(ScenePath)) { EditorSceneManager.OpenScene(ScenePath); return; }
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/Pavilion/Prefabs/Pavilion.prefab");
        var pavilion=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Renderer roof=null;
        foreach (var r in pavilion.GetComponentsInChildren<Renderer>())
            if (r.name=="Pavilion_Roof") { roof=r; break; }
        if (!roof) throw new System.InvalidOperationException("Missing Pavilion_Roof");
        var bounds=roof.bounds; roof.gameObject.SetActive(false);
        PrefabUtility.RecordPrefabInstancePropertyModifications(roof.gameObject);
        float w=bounds.extents.x, d=bounds.extents.z, h=Mathf.Min(w,d);
        Vector3 center=bounds.center;
        var canopy=Patch("CanopyPatch",new Vector3(-1,.26f,-1),new Vector3(1,-.13f,-1),
            new Vector3(-1,-.13f,1),new Vector3(1,.26f,1));
        var cover=Display("Canopy",canopy,Paint("WovenSage",new Color(.84f,.79f,.48f)));
        cover.transform.position=center; cover.transform.localScale=new Vector3(w,h,d);
        var leaf=Patch("LeafPatch",Vector3.zero,new Vector3(.6f,.12f,-.27f),
            new Vector3(.37f,.06f,.26f),new Vector3(1,.23f,0));
        var foliage=LeafMaterial();
        var vine=new GameObject("Climbing Vine");
        var spline=vine.AddComponent<SplineContainer>();
        var stemMat=Paint("Stem",new Color(.29f,.48f,.17f));
        var path=spline.Spline;
        path.Clear();
        for (int i=0;i<=30;i++)
        {
            float t=i/30f, angle=t*Mathf.PI*5;
            var point=center+new Vector3(-w*.8f+Mathf.Cos(angle)*h*.12f,
                Mathf.Lerp(-h*1.15f,h*.06f,t),-d*.8f+Mathf.Sin(angle)*h*.12f);
            path.Add(new BezierKnot((float3)point),TangentMode.AutoSmooth);
            if(i%2!=0) continue;
            var blade=Display("Leaf "+i,leaf,foliage);
            blade.transform.SetParent(vine.transform); blade.transform.position=point;
            blade.transform.rotation=Quaternion.Euler(0,-angle*Mathf.Rad2Deg,15);
            blade.transform.localScale=Vector3.one*h*.24f;
        }
        var tube=vine.AddComponent<SplineExtrude>();
        tube.Container=spline; tube.Radius=h*.018f; tube.Sides=10; tube.Rebuild();
        vine.GetComponent<MeshRenderer>().sharedMaterial=stemMat;
        var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name="Vertex Color / Toon / Outline";
        sphere.transform.position=center+new Vector3(w*.45f,-h*.72f,-d*.85f);
        sphere.transform.localScale=Vector3.one*h*.4f;
        var filter=sphere.GetComponent<MeshFilter>();
        var colored=Object.Instantiate(filter.sharedMesh);
        var palette=new List<Color>();
        foreach(var p in colored.vertices) palette.Add(Color.Lerp(new Color(.18f,.4f,.53f),
            new Color(1,.58f,.22f),p.y+.5f));
        colored.SetColors(palette); filter.sharedMesh=Save(colored,"ColoredSphere.asset");
        sphere.GetComponent<Renderer>().sharedMaterial=Paint("ToonInkGradient",Color.white,true);
        var light=new GameObject("Sun").AddComponent<Light>(); light.type=LightType.Directional;
        light.transform.rotation=Quaternion.Euler(48,-32,0);
        var cam=new GameObject("Main Camera").AddComponent<Camera>(); cam.tag="MainCamera";
        var target=center-Vector3.up*h*.48f;
        cam.transform.position=target+new Vector3(2.5f,1.15f,-3.3f)*Mathf.Max(w,d);
        cam.transform.LookAt(target); cam.fieldOfView=42;
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=new Color(.72f,.82f,.82f);
        AssetDatabase.SaveAssets(); EditorSceneManager.SaveScene(scene,ScenePath);
        Selection.activeGameObject=cover;
    }

    [MenuItem("S23/Compare Three Materials")]
    static void Compare()
    {
        var sample=GameObject.Find("Vertex Color / Toon / Outline");
        if (!sample) { Debug.LogWarning("Open the S23 scene first."); return; }
        var renderer=sample.GetComponent<MeshRenderer>();
        Undo.RecordObject(renderer,"Toggle S23 material comparison");
        if (renderer.sharedMaterials.Length==1)
        {
            var materials=new List<Material>();
            foreach (string effect in new[]{"Toon","Outline","VertexColor"})
                materials.Add(Save(new Material(Shader.Find("S23/Comparison/"+effect)),effect+".mat"));
            renderer.sharedMaterials=materials.ToArray();
        }
        else renderer.sharedMaterials=new[]{AssetDatabase.LoadAssetAtPath<Material>(Folder+"ToonInkGradient.mat")};
        Selection.activeGameObject=sample;
    }

    [MenuItem("S23/Capture Game View")]
    static void Capture()
    {
        var path=EditorUtility.SaveFilePanel("Save Game View", "", "S23-Pavilion", "png");
        if (path.Length>0) ScreenCapture.CaptureScreenshot(path);
    }
}
