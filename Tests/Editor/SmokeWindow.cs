using System;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools.Tests
{
    /** <summary>A window that runs one draw inside a real GUI pass.</summary> */
    public sealed class SmokeWindow : EditorWindow
    {
        #region Private Fields

        private Action _draw;

        #endregion

        #region Public API

        /** <summary>Opens a window, runs the draw on a layout pass and a repaint, then closes it.</summary> */
        public static void Run(Action draw)
        {
            var window = CreateInstance<SmokeWindow>();
            try
            {
                window.ShowUtility();
                window.position = new Rect(100f, 100f, 420f, 600f);
                window._draw = draw;
                window.SendEvent(new Event { type = EventType.Layout });
                window.SendEvent(new Event { type = EventType.Repaint });
            }
            finally
            {
                window.Close();
            }
        }

        #endregion

        #region Helpers

        private void OnGUI()
        {
            var type = Event.current.type;
            if (type == EventType.Layout || type == EventType.Repaint) _draw?.Invoke();
        }

        #endregion
    }
}
