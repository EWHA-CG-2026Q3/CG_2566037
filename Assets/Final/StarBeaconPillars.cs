using UnityEngine;

namespace Astral
{
    // One mesh, two material slots and no additional lights or colliders.
    public sealed class StarBeaconPillars : ObservatorySurface
    {
        const float Tau = 2 * Mathf.PI;
        static Vector3 Radial(float t) => new Vector3(Mathf.Cos(t),0,Mathf.Sin(t));

        void Band(Vector3 center, float bottom, float top, float r0, float r1, bool lit)
        {
            for (int i=0;i<8;i++)
            {
                Vector3 a=Radial(i*Tau/8), b=Radial((i+1)*Tau/8);
                Vector3 low=center+Vector3.up*bottom, high=center+Vector3.up*top;
                Quad(low+a*r0,high+a*r1,high+b*r1,low+b*r0,lit);
            }
        }

        void Inlay(float start, float end, float inner, float outer, bool lit)
        {
            Vector3 a=Radial(start), b=Radial(end), lift=Vector3.up*.025f;
            Quad(lift+a*inner,lift+b*inner,lift+b*outer,lift+a*outer,lit);
        }

        protected override void Construct()
        {
            // Keep the sightline along X open. The outer moon reaches 15.65 m.
            for (int i=0;i<12;i++)
            {
                float angle=(i+.5f)*Tau/12;
                Vector3 outwards=Radial(angle), c=outwards*22;
                Vector3 across=Vector3.Cross(Vector3.up,outwards);
                float h=i%3==1 ? 5.6f : 4.2f;
                Band(c,0,.19f,.58f,.49f,false);
                Band(c,.19f,.24f,.49f,.46f,true);
                Band(c,.24f,.65f,.46f,.32f,false);
                Band(c,.65f,h-.32f,.32f,.17f,false);
                Band(c,h-.32f,h-.23f,.17f,.25f,true);
                Band(c,h-.23f,h,.25f,.42f,false);
                Band(c,h,h+.06f,.42f,.02f,false);
                for(int k=0;k<3;k++)
                {
                    float y=.8f+k*(h-1.5f)/2;
                    float r=Mathf.Lerp(.32f,.17f,(y-.65f)/(h-.97f));
                    Band(c,y,y+.08f,r+.055f,r+.055f,false);
                    Band(c,y+.08f,y+.12f,r+.035f,r+.035f,true);
                }
                Vector3 crown=c+Vector3.up*(h+1.03f);
                Band(crown,-.77f,0,.008f,.33f,true);
                Band(crown,0,.77f,.33f,.008f,true);
                for(int j=0;j<40;j++)
                {
                    Vector3 Rim(int k) => across*Mathf.Cos(Tau*k/40)+Vector3.up*Mathf.Sin(Tau*k/40);
                    Vector3 a=Rim(j), b=Rim(j+1);
                    Quad(crown+a*.86f,crown+b*.86f,crown+b*.96f,crown+a*.96f);
                }
            }
            for(int i=0;i<4;i++)
            {
                Vector3 c=Radial(i*Tau/4)*22;
                Band(c,0,.16f,.95f,.85f,false);
                Band(c,.16f,.21f,.85f,.81f,true);
                Band(c,.21f,.53f,.81f,.28f,false);
                Band(c,.53f,.65f,.28f,.02f,true);
            }
            for (int i=0;i<240;i++)
            {
                float t=i*Tau/240, step=Tau/240;
                Inlay(t,t+step,20.28f,20.34f,false);
                Inlay(t,t+step,23.48f,23.56f,false);
                if(i%5!=0) Inlay(t,t+step,23.18f,23.21f,true);
                // Alternating gold chevrons, separated from both circular tracks.
                float a=i%2==0 ? 22.68f : 23.02f;
                float b=i%2==0 ? 23.02f : 22.68f;
                Vector3 lift=Vector3.up*.026f;
                Vector3 u=Radial(t), v=Radial(t+step);
                Quad(lift+u*a,lift+v*b,lift+v*(b+.045f),lift+u*(a+.045f));
                Inlay(t,t+step,21.27f,21.32f,false);
                if(i%20<8 || i%20>=12) Inlay(t,t+step,21.96f,22.005f,true);
                if(i%2==0) Inlay(t-.001f,t+.001f,i%10==0?20.84f:21.10f,21.26f,i%10==0);
            }
        }
    }
}
