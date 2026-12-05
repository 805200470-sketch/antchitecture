#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine;

namespace AntGarden
{
    /// <summary>
    /// Windows only (12-03, the exhibition PC left running for days): keeps the display on and the machine awake while
    /// the game runs, so the screen does not go dark between visitors. It is the process's own request
    /// (SetThreadExecutionState on the main thread), not a power setting: Windows drops it when the game quits.
    /// </summary>
    static class KeepAwake
    {
        const uint Continuous = 0x80000000, SystemRequired = 0x00000001, DisplayRequired = 0x00000002;

        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint flags);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            uint was = SetThreadExecutionState(Continuous | SystemRequired | DisplayRequired);
            Debug.Log($"[AntGarden] keep awake: display and system on while the game runs ({(was != 0 ? "ok" : "refused")})");
        }
    }
}
#endif
