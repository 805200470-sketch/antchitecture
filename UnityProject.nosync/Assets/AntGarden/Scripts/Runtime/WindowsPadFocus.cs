#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;

namespace AntGarden
{
    /// <summary>
    /// Windows only (12-03, the exhibition PC): the pad keeps working when the game's window has lost focus. The launcher
    /// reopens the game after a crash, and the new window may come up behind another one; by default the Input System
    /// then drops the pad until someone clicks the window, which no visitor will do. runInBackground is already on.
    /// </summary>
    static class WindowsPadFocus
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Debug.Log("[AntGarden] pad: input kept when the window is not in front (Windows)");
        }
    }
}
#endif
