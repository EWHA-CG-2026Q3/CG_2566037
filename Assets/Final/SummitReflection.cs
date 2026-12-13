using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Astral
{
    [RequireComponent(typeof(ReflectionProbe))]
    public sealed class SummitReflection : MonoBehaviour
    {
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
            probe.RenderProbe();
        }

        void OnDisable()
        {
            StopAllCoroutines();
            QualitySettings.realtimeReflectionProbes=previous;
        }
    }
}
