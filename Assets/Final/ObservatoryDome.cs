using UnityEngine;

namespace Astral
{
    [RequireComponent(typeof(MeshCollider))]
    public sealed class ObservatoryDome : ObservatorySurface
    {
        protected override bool DoubleSidedCollision => true;
        [Min(1)] public float radius = 4.5f, height = 4;
        [Range(12,128)] public int columns = 48;
        [Range(4,64)] public int rows = 16;
        [Range(30,120)] public float opening = 60;

        Vector3 Surface(float u, float v)
        {
            float theta = (180 + opening/2 + (360-opening)*u)*Mathf.Deg2Rad;
            float phi = Mathf.PI*v/2;
            float r = radius*Mathf.Cos(phi);
            return new Vector3(r*Mathf.Cos(theta),height*Mathf.Sin(phi),r*Mathf.Sin(theta));
        }

        protected override void Construct()
        {
            int stride = columns+1;
            for (int j=0;j<rows;j++)
            for (int i=0;i<=columns;i++)
            {
                float u=(float)i/columns, v=(float)j/rows;
                points.Add(Surface(u,v));
                uv.Add(new Vector2(u,v));
                if (i==columns || j==rows-1) continue;
                int k=j*stride+i;
                faces.AddRange(new[]{k,k+stride,k+1,k+1,k+stride,k+stride+1});
            }
            int pole=points.Count;
            points.Add(Vector3.up*height);
            uv.Add(new Vector2(.5f,1));
            for (int i=0;i<columns;i++)
            {
                int k=(rows-1)*stride+i;
                faces.AddRange(new[]{k,pole,k+1});
            }
            // Raised brass meridians and two latitude bands, open to the west.
            for (int i=0;i<=8;i++)
            {
                float u=i/8f;
                Vector3 side=Vector3.Cross(Vector3.up,Surface(u,0)).normalized*.033f;
                for (int j=0;j<rows;j++)
                {
                    var a=Surface(u,(float)j/rows)*1.004f;
                    var b=Surface(u,(float)(j+1)/rows)*1.004f;
                    Quad(a-side,b-side,b+side,a+side,true);
                }
            }
            foreach (float v in new[]{0f,.5f})
            for (int i=0;i<columns;i++)
            {
                float u=(float)i/columns, w=(float)(i+1)/columns;
                Quad(Surface(u,v)*1.007f,Surface(u,v+.014f)*1.007f,
                     Surface(w,v+.014f)*1.007f,Surface(w,v)*1.007f,true);
            }
        }
    }
}
