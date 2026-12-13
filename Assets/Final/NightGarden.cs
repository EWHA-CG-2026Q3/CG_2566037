using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace Astral
{
    // The original spawner remains on this object as the layout source.
    [DefaultExecutionOrder(300)]
    public sealed class NightGarden : MonoBehaviour
    {
        public Material garden, fire, starlight;
        public Transform constellation;
        public StarCandleSpawner layout;
        readonly List<Vector3> vertices=new();
        readonly List<Vector2> wind=new();
        readonly List<Color> colors=new();
        readonly List<int> solid=new(), flames=new();
        readonly List<Light> lights=new();
        Mesh mesh;
        const float Tau=2*Mathf.PI;
        static Vector3 Dir(float a) => new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
        void Vertex(Vector3 v,Color c,float weight,float phase)
        {
            vertices.Add(v); colors.Add(c); wind.Add(new Vector2(weight,phase));
        }

        void Band(Vector3 center,float y0,float y1,float r0,float r1,Color color,
                  int n,float phase,bool flame=false,bool wax=false)
        {
            var list=flame?flames:solid;
            int first=vertices.Count;
            for(int j=0;j<=n;j++)
            {
                float a=Tau*j/n;
                float shade=.76f+.24f*Mathf.Cos(a+phase);
                float drip=wax ? .125f*Mathf.Pow(.5f+.5f*Mathf.Cos(5*a+phase),8) : 0;
                for(int k=0;k<2;k++)
                {
                    float y=k==0 ? y0-drip : y1;
                    Vector3 pos=center+Vector3.up*y+Dir(a)*(k==0?r0:r1);
                    Vertex(pos,flame?color:new Color(color.r*shade,color.g*shade,color.b*shade,1),
                        flame?Mathf.Clamp01((y-.42f)/.34f):0,phase);
                }
                if(j==n) continue;
                int i=first+2*j;
                list.AddRange(new[]{i,i+1,i+2,i+2,i+1,i+3});
            }
        }

        void Candle(int i)
        {
            float a=Tau*i/layout.totalCandles, phase=i*2.39996f;
            Vector3 c=Dir(a)*layout.circleRadius;
            Color wax=new Color(.94f,.63f,.31f);
            Band(c,0,.035f,.18f,.15f,new Color(.58f,.31f,.09f),16,phase);
            Band(c,.035f,.39f,.117f,.106f,wax,16,phase);
            Band(c,.35f,.405f,.12f,.112f,new Color(1,.8f,.51f),40,phase,false,true);
            Band(c,.405f,.38f,.112f,.004f,wax,20,phase);
            Band(c,.38f,.46f,.013f,.008f,new Color(.035f,.017f,.01f),6,phase);
            Color tint=new Color(1,.39f,.055f,1);
            Band(c,.42f,.51f,.015f,.082f,tint,12,phase,true);
            Band(c,.51f,.60f,.082f,.057f,tint,12,phase,true);
            Band(c,.60f,.76f,.057f,.002f,tint,12,phase,true);
            if(i%9!=0 || lights.Count>=4) return;
            var lamp=new GameObject("Amber pool").AddComponent<Light>();
            lamp.transform.SetParent(transform,false);
            lamp.transform.localPosition=c+Vector3.up*.56f;
            lamp.color=new Color(1,.5f,.17f);
            lamp.range=2.7f;
            lamp.type=LightType.Point;
            lamp.shadows=LightShadows.None;
            lights.Add(lamp);
        }

        void Meadow()
        {
            var rng=new System.Random(2566037);
            float Next() => (float)rng.NextDouble();
            for(int i=0;i<1250;i++)
            {
                float angle=Tau*Next();
                // Leave the axial lanes and the entire 20.28-23.56 m dial clear.
                if(Mathf.Abs(Mathf.Sin(2*angle))<.13f) continue;
                Vector3 root=Dir(angle)*((i%3==0?24.2f:16.6f)+2.9f*Next());
                for(int j=0;j<7;j++)
                {
                    Vector3 side=Dir(Next()*Tau);
                    Vector3 basePoint=root+side*(.28f*Next());
                    float h=.13f+.26f*Next();
                    Vector3 tip=basePoint+Vector3.up*h+Vector3.Cross(side,Vector3.up)*.09f;
                    int k=vertices.Count;
                    Color dark=new Color(.015f,.048f,.04f);
                    Vertex(basePoint-side*.029f,dark,0,angle);
                    Vertex(basePoint+side*.029f,dark,0,angle);
                    Vertex(tip,new Color(.06f,.19f+.14f*Next(),.2f),1,angle);
                    solid.AddRange(new[]{k,k+1,k+2});
                    if(j!=0 || i%6!=0) continue;
                    for(int petal=0;petal<5;petal++)
                    {
                        float t=Tau*petal/5;
                        k=vertices.Count;
                        Vertex(tip,new Color(2,1.65f,.65f),1,angle);
                        Vertex(tip+Dir(t-.4f)*.065f+Vector3.up*.036f,new Color(.57f,1.6f,2.7f),1,angle);
                        Vertex(tip+Dir(t+.4f)*.065f+Vector3.up*.036f,new Color(.57f,1.6f,2.7f),1,angle);
                        solid.AddRange(new[]{k,k+1,k+2});
                    }
                }
            }
        }

        void Start()
        {
            // Keep GL line drawing and the existing star positions. Replace per-star lights.
            for(int i=0;i<constellation.childCount;i++)
            {
                var star=constellation.GetChild(i);
                if(star.name!="GlowingStar") continue;
                if(star.TryGetComponent<Light>(out var lamp)) lamp.enabled=false;
                if(star.TryGetComponent<Renderer>(out var rend)) rend.sharedMaterial=starlight;
            }
            for(int i=0;i<layout.totalCandles;i++) Candle(i);
            Meadow();
            mesh=new Mesh { name="Wax, meadow and flames", indexFormat=IndexFormat.UInt32 };
            mesh.SetVertices(vertices); mesh.SetUVs(0,wind); mesh.SetColors(colors);
            mesh.subMeshCount=2;
            mesh.SetTriangles(solid,0); mesh.SetTriangles(flames,1);
            mesh.RecalculateBounds();
            gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterials=new[]{garden,fire};
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            vertices.Clear(); wind.Clear(); colors.Clear(); solid.Clear(); flames.Clear();
        }

        void Update()
        {
            for(int i=0;i<lights.Count;i++)
                lights[i].intensity=1.25f+.36f*Mathf.PerlinNoise(i+.3f,Time.time*5);
        }

        void OnDestroy() { if(mesh) Destroy(mesh); }
    }
}
