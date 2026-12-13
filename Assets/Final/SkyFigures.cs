using UnityEngine;
using UnityEngine.Rendering;

namespace Astral
{
    // Tangent-plane coordinates derived from D3-Celestial (see IMPLEMENTATION.md).
    public sealed class SkyFigures : MonoBehaviour
    {
        public Material star;
        public Mesh sphere;
        Material stroke;
        static readonly Vector3[] points = {
            new Vector3(-25.4250f,17.8949f,-5.5687f),
            new Vector3(-26.5454f,21.1201f,-1.3876f),
            new Vector3(-26.7964f,18.4331f,-0.4508f),
            new Vector3(-25.8773f,16.2408f,-3.8807f),
            new Vector3(-24.6878f,17.4371f,-8.3202f),
            new Vector3(-24.0931f,17.2618f,-10.5395f),
            new Vector3(-23.4317f,14.8799f,-13.0078f),
            new Vector3(-7.3708f,25.0110f,-25.7667f),
            new Vector3(-9.8790f,20.9290f,-24.3186f),
            new Vector3(-13.1408f,21.2626f,-22.4354f),
            new Vector3(-15.1994f,16.9890f,-21.2469f),
            new Vector3(-18.6292f,20.2604f,-19.2667f),
            new Vector3(10.5172f,22.1504f,-24.0991f),
            new Vector3(9.0942f,24.5000f,-24.4804f),
            new Vector3(10.0359f,24.4584f,-24.2281f),
            new Vector3(10.9687f,21.9176f,-23.9781f),
            new Vector3(10.0657f,19.9016f,-24.2201f),
            new Vector3(9.3377f,18.9052f,-24.4152f),
            new Vector3(6.1878f,18.4164f,-25.2592f),
            new Vector3(3.0434f,20.1120f,-26.1017f),
            new Vector3(3.3774f,16.4064f,-26.0122f),
            new Vector3(2.9274f,16.7316f,-26.1328f),
            new Vector3(2.6224f,18.1245f,-26.2145f),
            new Vector3(2.4899f,18.7225f,-26.2500f),
            new Vector3(2.5876f,19.5717f,-26.2238f),
            new Vector3(3.2336f,21.5803f,-26.0507f),
            new Vector3(4.0920f,22.3908f,-25.8207f),
            new Vector3(4.6161f,22.4692f,-25.6803f),
            new Vector3(5.0771f,12.1098f,-25.5568f),
            new Vector3(6.1180f,14.5949f,-25.2779f),
            new Vector3(6.9161f,15.5072f,-25.0640f),
            new Vector3(7.2332f,19.9918f,-24.9790f),
            new Vector3(7.8420f,14.7982f,-24.8159f),
            new Vector3(8.5495f,11.5000f,-24.6264f),
            new Vector3(7.3615f,15.1165f,-24.9447f),
            new Vector3(25.3479f,16.0352f,-8.0961f),
            new Vector3(23.8198f,17.5067f,-10.7428f),
            new Vector3(22.4962f,20.5450f,-13.0354f),
            new Vector3(20.7635f,23.0995f,-16.0366f),
            new Vector3(20.2967f,26.5573f,-16.8450f),
            new Vector3(19.8811f,27.5000f,-17.5649f),
            new Vector3(23.3100f,23.2319f,-11.6258f),
            new Vector3(21.1806f,17.8947f,-15.3140f),
            new Vector3(19.6854f,14.5000f,-17.9039f),
            new Vector3(26.2458f,14.8026f,2.5056f),
            new Vector3(26.2601f,16.9626f,2.4521f),
            new Vector3(25.9015f,18.3153f,3.7906f),
            new Vector3(24.4246f,18.7442f,9.3023f),
            new Vector3(23.4317f,16.3867f,13.0078f),
            new Vector3(24.3878f,16.4494f,9.4398f),
            new Vector3(25.9810f,19.9357f,3.4941f),
            new Vector3(26.5959f,21.1974f,1.1992f),
            new Vector3(26.7964f,20.2402f,0.4508f),
            new Vector3(18.4393f,23.9195f,19.3763f),
            new Vector3(18.4278f,25.8788f,19.3829f),
            new Vector3(17.9564f,27.5000f,19.6551f),
            new Vector3(16.0349f,24.4740f,20.7645f),
            new Vector3(15.1178f,24.0635f,21.2940f),
            new Vector3(14.3880f,23.0937f,21.7153f),
            new Vector3(12.8595f,19.6889f,22.5978f),
            new Vector3(12.7023f,17.5691f,22.6886f),
            new Vector3(12.4762f,15.1453f,22.8191f),
            new Vector3(10.9217f,14.5914f,23.7166f),
            new Vector3(8.6909f,14.5000f,25.0045f),
            new Vector3(7.5607f,15.9501f,25.6570f),
            new Vector3(7.9435f,16.6348f,25.4361f),
            new Vector3(8.6544f,17.8281f,25.0256f),
            new Vector3(-0.4508f,26.2704f,26.7964f),
            new Vector3(-1.5845f,26.1865f,26.4926f),
            new Vector3(-4.6063f,27.7081f,25.6829f),
            new Vector3(-8.3534f,30.9375f,24.6789f),
            new Vector3(-11.3977f,32.0912f,23.8632f),
            new Vector3(-13.0078f,29.7395f,23.4317f),
            new Vector3(-11.7914f,28.9327f,23.7577f),
            new Vector3(-9.7256f,25.6920f,24.3112f),
            new Vector3(-7.4357f,24.7486f,24.9248f),
            new Vector3(-3.5354f,22.1671f,25.9699f),
            new Vector3(-4.6138f,19.9088f,25.6809f),
            new Vector3(-9.5121f,22.2106f,24.3684f),
            new Vector3(-25.7667f,23.9269f,7.3708f),
            new Vector3(-22.8701f,21.6875f,12.3878f),
            new Vector3(-22.5103f,21.4105f,13.0111f),
            new Vector3(-22.0664f,21.3032f,13.7798f),
            new Vector3(-22.2215f,22.1013f,13.5112f),
            new Vector3(-22.4985f,22.7865f,13.0315f),
            new Vector3(-25.0524f,26.8811f,8.6080f),
            new Vector3(-21.0971f,20.0137f,15.4588f),
            new Vector3(-19.3899f,18.9960f,18.4157f),
            new Vector3(-21.2084f,17.3152f,15.2659f),
            new Vector3(-19.2667f,18.7181f,18.6292f),
            new Vector3(-19.8470f,15.1189f,17.6239f),
        };
        static readonly int[] edges = {
            0,1,1,2,2,3,3,0,0,4,4,5,5,6, // UMa
            7,8,8,9,9,10,10,11, // Cas
            12,13,13,14,14,15,15,16,16,17,17,18,18,19,20,21,21,22,22,23,23,24,24,19,19,25,25,26,26,27,28,29,29,30,30,18,18,31,31,17,17,32,32,33,32,34,34,30, // Ori
            35,36,36,37,37,38,38,39,39,40,41,37,37,42,42,43, // Cyg
            44,45,45,46,46,47,47,48,48,49,49,44,46,50,50,51,51,52, // Leo
            53,54,54,55,54,56,56,57,57,58,58,59,59,60,60,61,61,62,62,63,63,64,64,65,65,66, // Sco
            67,68,68,69,69,70,70,71,71,72,72,73,73,74,74,75,75,76,76,77,74,78, // Gem
            79,80,80,81,81,82,82,83,83,84,84,85,82,86,86,87,87,88,87,89,89,90, // Tau
        };

        void Start()
        {
            foreach(var p in points)
            {
                var go=new GameObject("GlowingStar");
                go.transform.SetParent(transform,false);
                go.transform.localPosition=p;
                go.transform.localScale=Vector3.one*.285f;
                go.AddComponent<MeshFilter>().sharedMesh=sphere;
                var renderer=go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=star;
                renderer.shadowCastingMode=ShadowCastingMode.Off;
            }
            stroke=new Material(Shader.Find("Hidden/Internal-Colored")) {hideFlags=HideFlags.DontSave};
            stroke.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);
            stroke.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
            stroke.SetInt("_Cull",(int)CullMode.Off);
            stroke.SetInt("_ZWrite",0);
        }

        void OnRenderObject()
        {
            if(!stroke || !stroke.SetPass(0)) return;
            GL.PushMatrix();
            GL.MultMatrix(transform.localToWorldMatrix);
            GL.Begin(GL.LINES);
            GL.Color(new Color(.56f,.81f,1,.92f));
            foreach(int index in edges) GL.Vertex(points[index]);
            GL.End();
            GL.PopMatrix();
        }

        void OnDestroy() { if(stroke) Destroy(stroke); }
    }
}
