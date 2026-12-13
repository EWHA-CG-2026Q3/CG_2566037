using UnityEngine;
using UnityEngine.InputSystem;

namespace Astral
{
    [RequireComponent(typeof(Camera))]
    public sealed class ObservatoryTour : MonoBehaviour
    {
        public SceneWalker2 walker;
        public bool Touring { get; private set; }
        public float Seconds { get; private set; }
        public bool Labels { get; private set; }
        Camera view;
        Vector3 freePosition;
        Quaternion freeRotation;
        bool walking;
        float freeFov;

        // S22: cubic Hermite interpolation with time-weighted Catmull-Rom tangents.
        // Eye keys are radius, elevation and unwrapped azimuth. Aim keys are world points.
        readonly struct Shot
        {
            public readonly float time, fov;
            public readonly Vector3 eye, aim;
            public Shot(float t,float r,float h,float az,float x,float y,float z,float lens)
            {
                time=t; eye=new Vector3(r,h,az); aim=new Vector3(x,y,z); fov=lens;
            }
        }

        static readonly Shot[] path = {
            new Shot( 0,18.2f,2.9f,-85, 0,2.6f,-22,39),
            new Shot( 1.6f,18.6f,2.5f,-90, 0,2.6f,-22,40),
            new Shot( 2.4f,18.1f,2.85f,-92, -1.2f,2.7f,-22,54),
            new Shot( 3.25f,17.45f,3.6f,-93, -6,3.6f,-21.25f,64),
            new Shot( 3.85f,17.6f,4.9f,-91, -6.8f,3.4f,-20.3f,70),
            new Shot( 4.45f,18,5.5f,-89, -5.8f,.3f,-16,70),
            new Shot( 5.1f,18.5f,6,-88, -3,.6f,-13,65),
            new Shot( 5.8f,19,5.5f,-88, -2,.3f,-12.6f,59),
            new Shot( 7,18.5f,4.9f,-88, 0,6,0,62),
            new Shot(10,18.7f,10,-68, 0,9,0,68),
            new Shot(12,19,16,-55, 0,16,-4,67),
            new Shot(14,19,21,-42, -22,28,-6,49),
            new Shot(17,17,22,-23, 1,19,0,54),
            new Shot(20,12,20,-9, 2,18.2f,0,58),
            new Shot(23,8,20,0, 0,20,0,64),
            new Shot(26,4.6f,19.9f,0, -.7f,19.6f,.7f,56),
            new Shot(30,3.25f,19.8f,-9, -.7f,19.6f,.7f,49),
            new Shot(35,2.9f,20.2f,-42, -.7f,19.6f,.7f,48),
            new Shot(40,3.6f,20.6f,-7, -.7f,19.6f,.7f,58),
            new Shot(44,7.8f,20.1f,0, 0,19,0,63),
            new Shot(48,13,22,15, 0,17,0,62),
            new Shot(53,19,24,53, 0,14,0,65),
            new Shot(57,25,25,89, 0,12,0,63),
            new Shot(60,29,24,106, 0,11,0,59)
        };

        static Vector3 Curve(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float u,float left,float right)
        {
            float v=1-u;
            return b*(1+2*u)*v*v+c*(1+2*v)*u*u+
                   (c-a)*(left*u*v*v)-(d-b)*(right*u*u*v);
        }

        void Sample()
        {
            int i=0;
            while(i<path.Length-2 && Seconds>path[i+1].time) i++;
            Shot a=path[Mathf.Max(0,i-1)], b=path[i], c=path[i+1], d=path[Mathf.Min(path.Length-1,i+2)];
            float dt=c.time-b.time, u=Mathf.Clamp01((Seconds-b.time)/dt);
            float left=dt/(c.time-a.time), right=dt/(d.time-b.time);
            Vector3 eye=Curve(a.eye,b.eye,c.eye,d.eye,u,left,right);
            Vector3 target=Curve(a.aim,b.aim,c.aim,d.aim,u,left,right);
            float angle=eye.z*Mathf.Deg2Rad;
            Vector3 pos=new Vector3(eye.x*Mathf.Cos(angle),eye.y,eye.x*Mathf.Sin(angle));
            transform.SetPositionAndRotation(pos,Quaternion.LookRotation(target-pos,Vector3.up));
            view.fieldOfView=Mathf.SmoothStep(b.fov,c.fov,u);
        }

        void Awake() => view=GetComponent<Camera>();

        void LateUpdate()
        {
            var keys=Keyboard.current;
            if(keys!=null && keys.lKey.wasPressedThisFrame) Labels=!Labels;
            if(keys!=null && keys.cKey.wasPressedThisFrame && walker)
            {
                if(Touring) { Restore(); return; }
                freePosition=transform.localPosition;
                freeRotation=transform.localRotation;
                freeFov=view.fieldOfView;
                walking=walker.enabled;
                walker.enabled=false;
                Touring=true;
                Seconds=0;
            }
            else if(Touring)
            {
                float before=Seconds;
                Seconds+=Time.deltaTime;
                if(before<30 && Seconds>=30) Labels=false;
            }
            if(!Touring) return;
            if(Seconds>=path[path.Length-1].time) Restore();
            else Sample();
        }

        void OnDisable() => Restore();

        void Restore()
        {
            if(!Touring) return;
            Touring=false;
            transform.SetLocalPositionAndRotation(freePosition,freeRotation);
            if(view) view.fieldOfView=freeFov;
            if(walker) walker.enabled=walking;
        }
    }
}
