using System;
using System.Linq;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;

namespace Astral
{
    public sealed class TelescopeMount : MonoBehaviour
    {
        public Material brass, bronze, lens;
        void Awake() => EnsureBody();

        public bool EnsureBody()
        {
            if (GetComponentInChildren<ProBuilderMesh>(true)) return false;
            const int sides = 24;
            var body = ShapeGenerator.GenerateCylinder(PivotLocation.Center,sides,.076f,.23f,0);
            try
            {
                body.name = "PB_Telescope";
                body.transform.SetParent(transform,false);
                if (body.GetComponent<MeshCollider>() == null)
                {
                    body.gameObject.AddComponent<MeshCollider>();
                }
                body.GetComponent<MeshRenderer>().sharedMaterials = new[]{brass,bronze,lens};
                foreach (var f in body.faces) f.submeshIndex=1;
                var p = body.positions;
                float top = p.Max(v=>v.y);
                var cap = body.faces.Where(f=>f.distinctIndexes.All(i=>p[i].y>top-.001f)).ToArray();
                if (cap.Length!=sides) throw new InvalidOperationException("Cylinder cap selection failed");
                foreach (var f in cap) f.submeshIndex=2;
                Face saddle=null;
                void Section(float length,float radius,int material,bool support=false)
                {
                    var walls = body.Extrude(cap,ExtrudeMethod.FaceNormal,length);
                    if (walls==null || walls.Length!=sides)
                        throw new InvalidOperationException("Disconnected barrel extrusion");
                    top+=length;
                    var verts=body.positions.ToArray();
                    for (int i=0;i<verts.Length;i++)
                    {
                        var v=verts[i];
                        if (Mathf.Abs(v.y-top)>.0001f) continue;
                        var radial=new Vector3(v.x,0,v.z);
                        verts[i]=Vector3.up*top+(radial.sqrMagnitude<1e-8f ? Vector3.zero : radial.normalized*radius);
                    }
                    body.positions=verts;
                    foreach (var f in walls) f.submeshIndex=material;
                    if (support) saddle=walls.OrderByDescending(f=>f.distinctIndexes.Average(i=>verts[i].x)).First();
                    body.ToMesh(); body.Refresh();
                }
                Section(.045f,.115f,0);
                Section(.36f,.14f,0);
                Section(.035f,.17f,1);
                Section(.19f,.17f,0,true);
                Section(.035f,.15f,1);
                Section(.75f,.215f,0);
                Section(.055f,.245f,1);
                Section(.235f,.245f,0);
                Section(.026f,.206f,1);
                Section(-.038f,.20f,1);
                foreach (var f in cap) f.submeshIndex=2;

                // Rotate the barrel into mount space, then extend one underside face
                // into a continuous pedestal. All coincident corners move together.
                var a=body.positions.ToArray();
                Vector3 Center(Face face) => face.distinctIndexes.Aggregate(Vector3.zero,(s,i)=>s+a[i])/face.distinctIndexes.Count;
                var pivot=Center(saddle);
                var align=Quaternion.FromToRotation(new Vector3(pivot.x,0,pivot.z).normalized,Vector3.right);
                var tilt=Quaternion.Euler(0,0,-64)*align;
                for(int i=0;i<a.Length;i++) a[i]=tilt*(a[i]-pivot)+Vector3.up*1.23f;
                body.positions=a;
                body.ToMesh(); body.Refresh();
                void Foot(float y,float width,int material)
                {
                    var walls=body.Extrude(new[]{saddle},ExtrudeMethod.IndividualFaces,.09f);
                    a=body.positions.ToArray();
                    var center=Center(saddle);
                    var corners=saddle.distinctIndexes.Select(i=>a[i]).ToArray();
                    for(int i=0;i<a.Length;i++)
                    {
                        var q=a[i];
                        if (!corners.Any(c=>(q-c).sqrMagnitude<1e-10f)) continue;
                        a[i]=new Vector3(Mathf.Sign(q.x-center.x)*width,y,Mathf.Sign(q.z-center.z)*width);
                    }
                    body.positions=a;
                    foreach(var f in walls) f.submeshIndex=material;
                    body.ToMesh(); body.Refresh();
                }
                Foot(1.09f,.095f,1);
                Foot(1.04f,.105f,0);
                Foot(.17f,.13f,1);
                Foot(.065f,.36f,0);
                Foot(0,.36f,1);
                var collider = body.GetComponent<MeshCollider>();
                if (collider == null)
                {
                    collider = body.gameObject.AddComponent<MeshCollider>();
                }
                collider.sharedMesh=body.GetComponent<MeshFilter>().sharedMesh;
                return true;
            }
            catch
            {
                if (Application.isPlaying) Destroy(body.gameObject);
                else DestroyImmediate(body.gameObject);
                throw;
            }
        }
    }
}
