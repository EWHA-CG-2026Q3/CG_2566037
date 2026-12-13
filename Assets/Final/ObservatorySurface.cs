using System.Collections.Generic;
using UnityEngine;

namespace Astral
{
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public abstract class ObservatorySurface : MonoBehaviour
    {
        protected readonly List<Vector3> points = new();
        protected readonly List<Vector2> uv = new();
        protected readonly List<int> faces = new(), trim = new();
        Mesh preview;
        Mesh collisionMesh;

        protected virtual bool DoubleSidedCollision => false;
        volatile bool dirty;
        protected abstract void Construct();
        protected void OnValidate() => dirty = true;
        protected void OnEnable() => Rebuild();
        protected void Update() { if (dirty) Rebuild(); }

        protected void OnDisable()
        {
            if (collisionMesh)
            {
                if (Application.isPlaying)
                    Destroy(collisionMesh);
                else
                    DestroyImmediate(collisionMesh);
            }

            if (!preview) return;

            if (Application.isPlaying)
                Destroy(preview);
            else
                DestroyImmediate(preview);
        }

        public void Rebuild()
        {
            dirty = false;
            points.Clear(); uv.Clear(); faces.Clear(); trim.Clear();
            Construct();
            if (!preview) preview = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            var collider = GetComponent<MeshCollider>();
            if (collider) collider.sharedMesh = null;
            preview.Clear();
            preview.SetVertices(points);
            preview.SetUVs(0, uv);
            preview.subMeshCount = trim.Count == 0 ? 1 : 2;
            preview.SetTriangles(faces, 0);
            if (trim.Count > 0) preview.SetTriangles(trim, 1);
            preview.RecalculateNormals();
            preview.RecalculateTangents();
            preview.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = preview;

            if (collider)
            {
                if (DoubleSidedCollision)
                {
                    if (!collisionMesh)
                    {
                        collisionMesh = new Mesh
                        {
                            name = name + "_Collision",
                            hideFlags = HideFlags.DontSave
                        };
                    }

                    collisionMesh.Clear();

                    var vertices = new List<Vector3>(points);
                    var triangles = new List<int>(faces);

                    int offset = points.Count;

                    foreach (var p in points)
                        vertices.Add(p * 0.998f);

                    for (int i = 0; i < faces.Count; i += 3)
                    {
                        triangles.Add(faces[i] + offset);
                        triangles.Add(faces[i + 2] + offset);
                        triangles.Add(faces[i + 1] + offset);
                    }

                    collisionMesh.SetVertices(vertices);
                    collisionMesh.SetTriangles(triangles, 0);
                    collisionMesh.RecalculateBounds();

                    collider.sharedMesh = collisionMesh;
                }
                else
                {
                    collider.sharedMesh = preview;
                }
            }

        }

        protected void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool gold = false)
        {
            int k = points.Count;
            points.AddRange(new[]{a,b,c,d});
            float w = Vector3.Distance(a,b)/2, h = Vector3.Distance(b,c)/2;
            uv.AddRange(new[]{Vector2.zero,new Vector2(w,0),new Vector2(w,h),new Vector2(0,h)});
            (gold ? trim : faces).AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
        }
    }
}
