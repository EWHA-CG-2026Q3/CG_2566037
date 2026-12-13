using UnityEngine;

namespace Astral
{
    // The component lives on each graded object. No second camera or UI input system.
    public sealed class ObservatoryLabel : MonoBehaviour
    {
        public ObservatoryTour tour;
        public string caption;
        public Vector3 offset;
        public float from, until;
        public int row;
        public enum Anchor { Object, Planet, Star, Camera, Mirror }
        public Anchor anchor;
        GUIStyle style;
        Camera view;
        SpiralSolarSystem system;
        ArmillaryArray instruments;
        static Font font;

        void Start()
        {
            if(!tour) return;
            view=tour.GetComponent<Camera>();
            if(anchor==Anchor.Mirror) instruments=GetComponent<ArmillaryArray>();
            if(anchor==Anchor.Planet) system=GetComponent<SpiralSolarSystem>();
        }

        bool Project(out Vector3 pixel)
        {
            pixel=default;
            if(anchor==Anchor.Camera)
            {
                pixel=new Vector3(Screen.width*.5f,Screen.height*.88f,1);
                return true;
            }
            float best=float.MaxValue;
            Vector3 chosen=default;
            void Consider(Vector3 p)
            {
                var v=view.WorldToViewportPoint(p);
                if(v.z<view.nearClipPlane || v.x<.02f || v.x>.98f || v.y<.02f || v.y>.98f) return;
                float score=(v.x-.5f)*(v.x-.5f)+(v.y-.5f)*(v.y-.5f)+.004f*v.z;
                if(anchor==Anchor.Planet && Physics.Linecast(view.transform.position,p,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) score+=1;
                if(score>=best) return;
                best=score;
                chosen=view.WorldToScreenPoint(p);
            }
            if(anchor==Anchor.Planet && system)
            {
                foreach(var planet in system.planets)
                    if(planet.obj) Consider(planet.obj.transform.position);
            }
            else if(anchor==Anchor.Star)
            {
                for(int i=0;i<transform.childCount;i++) Consider(transform.GetChild(i).position);
            }
            else if(anchor==Anchor.Mirror && instruments && instruments.ReviewSphere)
                Consider(instruments.ReviewSphere.position);
            else Consider(transform.TransformPoint(offset));
            pixel=chosen;
            return best<float.MaxValue;
        }

        void OnGUI()
        {
            if(Event.current.type!=EventType.Repaint || !tour || !tour.Labels || !view) return;
            bool review=tour.Touring && tour.Seconds<30;
            if(review && (tour.Seconds<from || tour.Seconds>=until)) return;
            if(!Project(out var p)) return;
            if(style==null)
            {
                style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter};
                if(!font) font=Font.CreateDynamicFontFromOSFont(
                    new[]{"Malgun Gothic","Apple SD Gothic Neo","Noto Sans CJK KR","Arial"},24);
                if(font) style.font=font;
                style.normal.textColor=Color.white;
            }
            style.fontSize=Mathf.Clamp(Mathf.RoundToInt(Screen.height*.022f),13,36);
            float h=style.fontSize*1.85f;
            var content=new GUIContent(caption);
            float w=Mathf.Min(Screen.width-16,style.CalcSize(content).x+32);
            float x=Mathf.Clamp(p.x-w/2,8,Screen.width-w-8);
            float y=review ? Screen.height-p.y-h-20 : 10+row*(h+4);
            if(review && anchor==Anchor.Mirror) y=Screen.height-h-32;
            y=Mathf.Clamp(y,8,Screen.height-h-8);
            Color saved=GUI.color;
            GUI.color=new Color(.025f,.045f,.12f,.92f);
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=new Color(.95f,.78f,.45f);
            GUI.DrawTexture(new Rect(x,y,3,h),Texture2D.whiteTexture);
            if(anchor!=Anchor.Mirror) GUI.DrawTexture(new Rect(p.x-3,Screen.height-p.y-3,6,6),Texture2D.whiteTexture);
            GUI.color=Color.white;
            GUI.Label(new Rect(x,y,w,h),content,style);
            GUI.color=saved;
        }
    }
}
