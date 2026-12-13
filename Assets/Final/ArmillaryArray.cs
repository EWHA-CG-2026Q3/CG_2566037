using UnityEngine;

namespace Astral
{
    [ExecuteAlways]
    public sealed class ArmillaryArray : MonoBehaviour
    {
        public Material gold, mirror;
        public Transform ReviewSphere { get; private set; }
        public Mesh sphere;
        Mesh torus;
        Transform group;
        readonly Transform[] rings=new Transform[12];

        static Mesh MakeRing()
        {
            const int major=64, minor=8;
            var vertices=new Vector3[major*minor];
            var triangles=new int[vertices.Length*6];
            for(int i=0;i<major;i++)
            for(int j=0;j<minor;j++)
            {
                float u=i*2*Mathf.PI/major, v=j*2*Mathf.PI/minor;
                float r=1+.035f*Mathf.Cos(v);
                int a=i*minor+j, b=((i+1)%major)*minor+j;
                int next=(j+1)%minor-j;
                vertices[a]=new Vector3(r*Mathf.Cos(u),r*Mathf.Sin(u),.035f*Mathf.Sin(v));
                int k=a*6;
                triangles[k]=a; triangles[k+1]=b; triangles[k+2]=b+next;
                triangles[k+3]=a; triangles[k+4]=b+next; triangles[k+5]=a+next;
            }
            var mesh=new Mesh {name="Armillary meridian", hideFlags=HideFlags.DontSave};
            mesh.vertices=vertices;
            mesh.triangles=triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        Transform Part(string label,Vector3 position,float scale,Mesh mesh,Material material)
        {
            var go=new GameObject(label){hideFlags=HideFlags.DontSave};
            go.transform.SetParent(group,false);
            go.transform.localPosition=position;
            go.transform.localScale=Vector3.one*scale;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            // Ignore Raycast is visible to Main Camera but excluded from local cubemaps.
            go.layer=2;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            if(material==mirror)
            {
                renderer.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Simple;
                renderer.probeAnchor=go.transform;
            }
            return go.transform;
        }

        void OnEnable()
        {
            if(group || !sphere || !gold || !mirror) return;
            group=new GameObject("Four armillaries"){hideFlags=HideFlags.DontSave}.transform;
            group.SetParent(transform,false);
            torus=MakeRing();
            for(int i=0;i<4;i++)
            {
                Vector3 c=Quaternion.Euler(0,i*90,0)*Vector3.right*22+Vector3.up*2.6f;
                var globe=Part("Silver Mirror "+i,c,1.86f,sphere,mirror);
                if(i==1) ReviewSphere=globe;
                for(int j=0;j<3;j++)
                    rings[3*i+j]=Part("Celestial ring",c,1.82f-.38f*j,torus,gold);
            }
            Pose(0);
        }

        void Pose(float t)
        {
            for(int i=0;i<rings.Length;i++)
            {
                int j=i%3;
                rings[i].localRotation=Quaternion.Euler(18+47*j,90*(i/3)+j*56+t*(j==1?-9:6+j),0);
            }
        }

        void Update() { if(group && Application.isPlaying) Pose(Time.time); }

        void OnDisable()
        {
            if(!group) return;
            group.gameObject.SetActive(false);
            if(Application.isPlaying) { Destroy(group.gameObject); Destroy(torus); }
            else { DestroyImmediate(group.gameObject); DestroyImmediate(torus); }
            group=null;
        }
    }
}
