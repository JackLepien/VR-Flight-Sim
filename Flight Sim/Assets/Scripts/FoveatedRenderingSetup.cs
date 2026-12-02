using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Turns on fixed foveated rendering (lower resolution at the edges of each lens, where it is
/// hard to notice) once the XR display is running. Requires the OpenXR "Foveated Rendering"
/// feature to be enabled for the build target. Has no effect where foveation is unsupported.
/// </summary>
static class FoveatedRenderingSetup
{
    // 0 = off, 1 = strongest. 0.5 is a good balance of savings and edge clarity on Quest.
    const float FoveationLevel = 0.5f;
    const int MaxFramesToWait = 300;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        var runner = new GameObject("Foveated Rendering Setup") { hideFlags = HideFlags.HideAndDontSave };
        Object.DontDestroyOnLoad(runner);
        runner.AddComponent<Runner>().StartCoroutine(Apply(runner));
    }

    static IEnumerator Apply(GameObject runner)
    {
        var displays = new List<XRDisplaySubsystem>();
        for (int frame = 0; frame < MaxFramesToWait; frame++)
        {
            SubsystemManager.GetSubsystems(displays);
            foreach (var display in displays)
            {
                if (!display.running)
                    continue;
                display.foveatedRenderingFlags = XRDisplaySubsystem.FoveatedRenderingFlags.GazeAllowed;
                display.foveatedRenderingLevel = FoveationLevel;
                Object.Destroy(runner);
                yield break;
            }
            yield return null;
        }
        Object.Destroy(runner);
    }

    sealed class Runner : MonoBehaviour { }
}
