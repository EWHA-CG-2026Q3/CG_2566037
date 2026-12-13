using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Astral
{
    [RequireComponent(typeof(ReflectionProbe))]
    public sealed class SummitReflection : MonoBehaviour
    {
        public ReflectionProbe[] ground;
        bool previous;
        void OnEnable()
        {
            previous=QualitySettings.realtimeReflectionProbes;
            QualitySettings.realtimeReflectionProbes=true;
            StartCoroutine(Capture());
        }

        IEnumerator Capture()
        {
            // Allow runtime stairs, star materials and plant meshes to settle.
            yield return null;
            yield return null;
            var probe=GetComponent<ReflectionProbe>();
            probe.mode=ReflectionProbeMode.Realtime;
            probe.refreshMode=ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode=ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
            // One capture per position, never render all probes in the same frame.
            int ticket=probe.RenderProbe();
            foreach(var local in ground)
            {
                if(!local) continue;
                for(int i=0;i<16 && ticket>=0 && !probe.IsFinishedRendering(ticket);i++)
                    yield return null;
                yield return null;
                probe=local;
                ticket=probe.RenderProbe();
            }
        }

        void OnDisable()
        {
            StopAllCoroutines();
            QualitySettings.realtimeReflectionProbes=previous;
        }
    }
}
