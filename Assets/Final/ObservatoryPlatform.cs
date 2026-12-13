using UnityEngine;

namespace Astral
{
    [RequireComponent(typeof(MeshCollider))]
    public sealed class ObservatoryPlatform : ObservatorySurface
    {
        [Range(8,64)] public int segments = 12;
        [Min(4.8f)] public float radius = 5.5f;
        [Min(.2f)] public float thickness = .6f;

        void Cap(Vector3 a, Vector3 b)
        {
            int k = points.Count;
            foreach (var p in new[]{new Vector3(0,a.y,0),a,b})
            {
                points.Add(p);
                uv.Add(new Vector2(p.x,p.z)*.5f);
            }
            faces.AddRange(new[]{k,k+1,k+2});
        }

        protected override void Construct()
        {
            int n = Mathf.Clamp(segments,8,64);
            Vector3 Ring(int i, float r, float y)
            {
                float t = Mathf.PI + 2*Mathf.PI*(i%n)/n;
                return new Vector3(r*Mathf.Cos(t), y, r*Mathf.Sin(t));
            }
            for (int i=0; i<n; i++)
            {
                for (int j=0; j<3; j++)
                {
                    float r = radius - .18f*j;
                    float low = thickness*(j-3)/3, high = thickness*(j-2)/3;
                    var a = Ring(i,r,low);
                    var b = Ring(i+1,r,low);
                    var c = Ring(i+1,r,high);
                    var d = Ring(i,r,high);
                    Quad(a,d,c,b);
                    if (j==0) Cap(a,b);
                    if (j==2) Cap(c,d);
                    else Quad(d,Ring(i,r-.18f,high),Ring(i+1,r-.18f,high),c);
                }
            }
        }
    }
}
