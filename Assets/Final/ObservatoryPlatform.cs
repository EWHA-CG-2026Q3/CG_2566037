using System.Collections.Generic;
using UnityEngine;

namespace Astral
{
    [RequireComponent(typeof(MeshCollider))]
    public sealed class ObservatoryPlatform : ObservatorySurface
    {
        [Range(8,64)] public int segments = 12;
        [Min(6.1f)] public float radius = 6.55f;
        [Range(.2f,.65f)] public float thickness = .6f;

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

        void Strip(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            int k=uv.Count;
            Quad(a,b,c,d);
            for(int i=k;i<k+4;i++) uv[i]=new Vector2(points[i].x,points[i].z)*.5f;
        }

        protected override void Construct()
        {
            // World azimuth increases from +X towards +Z. Stair yaw is -4 degrees.
            const float exit=4, entry=360+exit-17*8, cut=5.08f;
            int n=Mathf.Clamp(segments,8,64);
            float step=360f/n;
            var angles=new SortedSet<float>{exit,entry};
            for(int i=0;i<n;i++) angles.Add(i*step);
            for(int i=1;i<17;i++) angles.Add(entry+8*i);
            var knots=new List<float>(angles);
            knots.Add(360);
            Vector3 Ray(float t)
            {
                float a=t%360*Mathf.Deg2Rad;
                return new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            }
            // Split existing polygon edges at the opening without rounding the tiers.
            Vector3 Ring(float t,float r,float y)
            {
                float delta=(t%step-step*.5f)*Mathf.Deg2Rad;
                return Ray(t)*(r*Mathf.Cos(step*.5f*Mathf.Deg2Rad)/Mathf.Cos(delta))+Vector3.up*y;
            }
            Vector3 down=Vector3.down*thickness;
            for(int i=0;i<knots.Count-1;i++)
            {
                float u=knots[i], v=knots[i+1];
                bool open=u>=entry || v<=exit;
                Vector3 left=Ray(u)*cut,right=Ray(v)*cut;
                for(int j=0;j<3;j++)
                {
                    float r=radius-.18f*j;
                    float low=thickness*(j-3)/3, high=thickness*(j-2)/3;
                    var a=Ring(u,r,low); var b=Ring(v,r,low);
                    var c=Ring(v,r,high); var d=Ring(u,r,high);
                    Quad(a,d,c,b);
                    if(j<2) Strip(d,Ring(u,r-.18f,high),Ring(v,r-.18f,high),c);
                    if(j==0) Strip(left+down,a,b,right+down);
                    if(j==2) Strip(left,right,c,d);
                }
                if(open) Quad(left+down,right+down,right,left);
                else
                {
                    Cap(right,left);
                    Cap(left+down,right+down);
                }
            }
            Vector3 start=Ray(entry)*cut, end=Ray(exit)*cut;
            Quad(Vector3.zero,down,start+down,start);
            Quad(Vector3.zero,end,end+down,down);

            // Low parapet along the drop only. Leave the final riser unobstructed.
            var along=Ray(entry);
            var inset=Vector3.Cross(Vector3.up,along);
            var lift=Vector3.up*.86f;
            var p=along*.65f+inset*.035f;
            var q=along*5.04f+inset*.035f;
            var back=inset*.14f;
            Quad(p,q,q+lift,p+lift);
            Quad(q+back,p+back,p+back+lift,q+back+lift);
            Quad(p+lift,q+lift,q+lift+back,p+lift+back);
            Quad(p+back,p,p+lift,p+lift+back);
            Quad(q,q+back,q+lift+back,q+lift);
        }
    }
}
