using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>A consideration's factor plotted over readings, with the range's ends marked.</summary> */
    internal static class PreviewView
    {
        private const float PlotHeight = 80f;
        private const float AxisWidth = 14f;

        #region Public API

        /** <summary>Draws the plot and its axis.</summary> */
        public static void Draw(Painter painter, IRangedConsideration consideration)
        {
            var row = painter.Take(PlotHeight);
            var axis = painter.Line();
            var caption = painter.Line();
            if (!painter.Drawing || Event.current.type != EventType.Repaint) return;

            var samples = CurveSamples.Of(consideration);
            var plot = new Rect(row.x + AxisWidth, row.y, row.width - AxisWidth, row.height);
            EditorGUI.DrawRect(plot, new Color(0f, 0f, 0f, 0.2f));
            Marker(plot, samples.Across(consideration.Min));
            Marker(plot, samples.Across(consideration.Max));

            var points = new Vector3[samples.Factors.Length];
            for (var i = 0; i < points.Length; i++)
                points[i] = new Vector3(plot.x + plot.width * i / (points.Length - 1f),
                    plot.yMax - 2f - (plot.height - 4f) * samples.Factors[i]);
            var previous = Handles.color;
            Handles.color = EditorStyles.label.normal.textColor;
            Handles.DrawAAPolyLine(2f, points);
            Handles.color = previous;

            var line = EditorGUIUtility.singleLineHeight;
            GUI.Label(new Rect(row.x, row.y, AxisWidth, line), "1", EditorStyles.miniLabel);
            GUI.Label(new Rect(row.x, row.yMax - line, AxisWidth, line), "0", EditorStyles.miniLabel);
            var half = plot.width / 2f;
            var left = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.UpperLeft };
            var right = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.UpperRight };
            GUI.Label(new Rect(plot.x, axis.y, half, line), Number(samples.From), left);
            GUI.Label(new Rect(plot.x + half, axis.y, half, line), Number(samples.To), right);
            var centred = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.UpperCenter };
            ClippedFoldout.Text(new Rect(plot.x, caption.y, plot.width, line),
                $"{consideration.Unit}, range {Number(consideration.Min)} to {Number(consideration.Max)}",
                basis: centred);
        }

        #endregion

        #region Helpers

        private static void Marker(Rect plot, float across)
        {
            if (!CurveSamples.ShowsMarker(across)) return;
            EditorGUI.DrawRect(new Rect(plot.x + (plot.width - 1f) * across, plot.y, 1f, plot.height),
                new Color(1f, 0.6f, 0.1f, 0.8f));
        }

        private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);

        #endregion
    }
}
