using System.Collections.Generic;
using System.Linq;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.ProBuilder;

public static class S26Builder {
    const string Root = "Assets/S26";
    static Material Mat(string name, Color color) {
        string path = Root + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader = Shader.Find("Universal Render Pipeline/Lit"); if (!shader) throw new System.Exception("URP Lit shader not found");
        if (!m) { m = new Material(shader); AssetDatabase.CreateAsset(m,path); } else { m.shader = shader; }
        m.color=color; EditorUtility.SetDirty(m); return m;
    }
    static void Refresh(ProBuilderMesh m){m.ToMesh();m.Refresh();}
    static Face Cap(ProBuilderMesh m,bool top){return m.faces.OrderBy(f=>f.distinctIndexes.Average(i=>m.positions[i].y)*(top?-1:1)).First();}
    static int[] At(ProBuilderMesh m,float y){return Enumerable.Range(0,m.positions.Count).Where(i=>Mathf.Abs(m.positions[i].y-y)<.0001f).ToArray();}
    static void ScaleFace(ProBuilderMesh m,Face f,float x,float z){var p=m.positions.ToArray();var ids=f.distinctIndexes;var c=ids.Select(i=>p[i]).Aggregate(Vector3.zero,(a,b)=>a+b)/ids.Count;var original=ids.Select(i=>p[i]).ToArray(); for(int i=0;i<p.Length;i++){if(!original.Any(v=>(v-p[i]).sqrMagnitude<1e-10f))continue;var v=p[i]-c;p[i]=c+new Vector3(v.x*x,v.y,v.z*z);}m.positions=p;Refresh(m);}
    static void MoveFace(ProBuilderMesh m,Face f,float y){var p=m.positions.ToArray();var points=f.distinctIndexes.Select(i=>p[i]).ToArray();for(int i=0;i<p.Length;i++)if(points.Any(v=>(v-p[i]).sqrMagnitude<1e-10f))p[i]+=Vector3.up*y;m.positions=p;Refresh(m);}
    static Face Extrude(ProBuilderMesh m,Face f,float d){m.Extrude(new[]{f},ExtrudeMethod.IndividualFaces,d);Refresh(m);return f;}
    static ProBuilderMesh Cube(string name,float x,Material mat){var m=ShapeGenerator.GenerateCube(PivotLocation.Center,Vector3.one);m.name=name;m.transform.position=new Vector3(x,.5f,0);m.GetComponent<MeshRenderer>().sharedMaterial=mat;return m;}
    static void Collapse(ProBuilderMesh m,bool top){float y=top?m.positions.Max(v=>v.y):m.positions.Min(v=>v.y);m.MergeVertices(At(m,y),false);Refresh(m);}
    static void BevelRing(ProBuilderMesh m,float y,float radius){var edges=m.faces.SelectMany(f=>f.edges).Where(e=>{var a=m.positions[e.a];var b=m.positions[e.b];return Mathf.Abs(a.y-y)<.001f&&Mathf.Abs(b.y-y)<.001f&&Mathf.Abs(new Vector2(a.x,a.z).magnitude-radius)<.015f&&Mathf.Abs(new Vector2(b.x,b.z).magnitude-radius)<.015f;}).ToArray();var unique=new List<Edge>();foreach(var e in edges){if(!unique.Any(q=>(m.positions[q.a]==m.positions[e.a]&&m.positions[q.b]==m.positions[e.b])||(m.positions[q.a]==m.positions[e.b]&&m.positions[q.b]==m.positions[e.a])))unique.Add(e);}if(unique.Count==0)throw new System.Exception("Cup bevel ring not found");Bevel.BevelEdges(m,unique,.01f);Refresh(m);}
    static ProBuilderMesh Cylinder(){int n=16;var v=new List<Vector3>();var f=new List<Face>();for(int j=0;j<2;j++)for(int i=0;i<n;i++){float a=2*Mathf.PI*i/n;v.Add(new Vector3(.65f*Mathf.Cos(a),j*1.2f,.65f*Mathf.Sin(a)));}for(int i=0;i<n;i++){int k=(i+1)%n;f.Add(new Face(new[]{i,i+n,k+n,i,k+n,k}));}var b=new List<int>();var t=new List<int>();for(int i=1;i<n-1;i++){b.AddRange(new[]{0,i,i+1});t.AddRange(new[]{n,n+i+1,n+i});}f.Add(new Face(b));f.Add(new Face(t));// ProBuilder requires separate local vertex indices for each face.
        var vertices = new List<Vector3>(); var faces = new List<Face>();
        foreach (var face in f) {
            var map = new Dictionary<int,int>();
            foreach (int old in face.distinctIndexes) { map[old] = vertices.Count; vertices.Add(v[old]); }
            faces.Add(new Face(face.indexes.Select(i => map[i]).ToArray()));
        }
        return ProBuilderMesh.Create(vertices,faces);}
    [MenuItem("Tools/S26/Build Practice Scene")]
    public static void Build(){
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        string path=Root+"/S26_ProBuilder.unity";
        if(System.IO.File.Exists(path)&&!EditorUtility.DisplayDialog("S26","Replace existing S26 practice scene?","Replace","Cancel"))return;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var gold=Mat("Mat_Pyramid",new Color(.85f,.57f,.25f)); var blue=Mat("Mat_Diamond",new Color(.2f,.65f,.85f)); var wall=Mat("Mat_S26_Wall",new Color(.85f,.75f,.55f)); var roof=Mat("Mat_S26_Roof",new Color(.65f,.17f,.12f)); var cup=Mat("Mat_Cup",new Color(.25f,.65f,.48f));
        var pyramid=Cube("PB_Pyramid",-3.6f,gold);Collapse(pyramid,true);
        var diamond=Cube("PB_Diamond",-1.2f,blue);MoveFace(diamond,Cap(diamond,true),-.8f);Extrude(diamond,Cap(diamond,true),.5f);Collapse(diamond,true);Extrude(diamond,Cap(diamond,false),.8f);Collapse(diamond,false);diamond.transform.position+=Vector3.up*.8f;
        var house=Cube("PB_House",1.2f,wall);var roofCap=Extrude(house,Cap(house,true),.6f);ScaleFace(house,roofCap,.001f,1);house.WeldVertices(At(house,house.positions.Max(v=>v.y)),.05f);house.GetComponent<MeshRenderer>().sharedMaterials=new[]{wall,roof};foreach(var f in house.faces){var ids=f.indexes;var normal=Vector3.Cross(house.positions[ids[1]]-house.positions[ids[0]],house.positions[ids[2]]-house.positions[ids[0]]).normalized;f.submeshIndex=f.distinctIndexes.Any(i=>house.positions[i].y>.51f)&&Mathf.Abs(normal.y)>.1f?1:0;}Refresh(house);
        var mug=Cylinder();mug.name="PB_Cup";mug.transform.position=new Vector3(3.6f,.12f,0);mug.GetComponent<MeshRenderer>().sharedMaterial=cup;
        var inner=Extrude(mug,Cap(mug,true),.0002f);ScaleFace(mug,inner,.8f,.8f);Extrude(mug,inner,-.95f);
        var foot=Extrude(mug,Cap(mug,false),.0002f);ScaleFace(mug,foot,.7f,.7f);Extrude(mug,foot,.12f);
        BevelRing(mug,1.2f,.65f);BevelRing(mug,1.2002f,.52f);BevelRing(mug,-.1202f,.455f);
        var bottom=Cap(mug,false);var boundary=bottom.edges.Select(e=>mug.positions[e.a]).Distinct().ToArray();mug.DeleteFaces(new[]{bottom});Refresh(mug);
        // Fill the open boundary using ProBuilder's hole operation (see compatibility note).
        var loop=boundary.OrderBy(v=>Mathf.Atan2(v.z,v.x)).Select(v=>Enumerable.Range(0,mug.positions.Count).First(i=>(mug.positions[i]-v).sqrMagnitude<1e-8f)).ToArray();mug.CreatePolygon(loop,false);Refresh(mug);
        foreach(var f in mug.faces){var pts=f.distinctIndexes.Select(i=>mug.positions[i]).ToArray();float dy=pts.Max(v=>v.y)-pts.Min(v=>v.y);if(dy>.5f)f.smoothingGroup=pts.Average(v=>new Vector2(v.x,v.z).magnitude)>.58f?1:2;}Refresh(mug);
        var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);ground.name="Display Ground";ground.transform.localScale=new Vector3(1.3f,1,.6f);ground.transform.position=Vector3.down*.03f;ground.GetComponent<Renderer>().sharedMaterial=Mat("Mat_Ground",new Color(.22f,.25f,.29f));
        var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.transform.position=new Vector3(0,5,-10);camera.transform.LookAt(new Vector3(0,.75f,0));camera.orthographic=true;camera.orthographicSize=3.4f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.16f,.19f,.24f);
        var light=new GameObject("Directional Light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.4f;light.transform.rotation=Quaternion.Euler(45,-30,0);light.shadows=LightShadows.Soft;
        RenderSettings.ambientLight=new Color(.5f,.5f,.5f);EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();
    }
}
