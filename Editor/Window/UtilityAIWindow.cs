using System;
using System.Collections.Generic;
using Extensions.Menus;
using UnityEditor;
using UnityEngine;

namespace UtilityAI.EditorTools
{
    /** <summary>The registered agents and why each chose what it did.</summary> */
    public sealed class UtilityAIWindow : EditorWindow
    {
        private const float SideBySideFrom = 520f;

        #region Private Fields

        private readonly WindowFeed _feed = new();
        private readonly List<Action> _pending = new();
        private RecordView _records;
        private IDecisionLogSource _selected;
        private string _search = string.Empty;
        private Vector2 _agentScroll;
        private Vector2 _recordScroll;

        #endregion

        #region Properties

        /** <summary>Candidate rows the last repaint drew.</summary> */
        public int DrawnRows { get; private set; }

        #endregion

        #region MonoBehaviour Callbacks

        private void OnEnable()
        {
            _records = new RecordView(Later);
            _feed.OnRead += HandleRead;
            _feed.Open();
        }

        private void OnDisable()
        {
            _feed.OnRead -= HandleRead;
            _feed.Close();
        }

        private void OnGUI()
        {
            if (Event.current.type == EventType.Layout) ApplyPending();

            var agent = Selected(out var name);
            Toolbar(agent, name);
            var notice = WindowMessage.For(_feed.Agents.Count, EditorApplication.isPlaying, _feed.Ended);
            if (notice.Length > 0) EditorGUILayout.HelpBox(notice, MessageType.Info);
            if (agent == null) return;

            var sideBySide = position.width >= SideBySideFrom;
            var listWidth = Mathf.Clamp(position.width * 0.28f, 140f, 240f);
            _records.Rows = 0;
            if (sideBySide)
            {
                EditorGUILayout.BeginHorizontal();
                AgentList(listWidth);
            }
            else AgentPopup(agent);

            Records(agent, name, sideBySide ? position.width - listWidth : position.width);
            if (sideBySide) EditorGUILayout.EndHorizontal();
            if (Event.current.type == EventType.Repaint) DrawnRows = _records.Rows;
        }

        #endregion

        #region Public API

        /** <summary>Opens the window.</summary> */
        [MenuItem(UtilityAIMenus.Root + "Decisions Window", priority = ToolMenus.Windows)]
        public static void Open() => GetWindow<UtilityAIWindow>("Utility AI").Show();

        /** <summary>Reads the agents now.</summary> */
        public void Refresh() => _feed.Read();

        /** <summary>Unfolds or folds every record of the selected agent.</summary> */
        public void SetAllOpen(bool open)
        {
            var agent = Selected(out _);
            for (var i = 0; agent != null && i < agent.Records.Count; i++) _records.SetOpen(agent.Records[i], open);
        }

        #endregion

        #region Event Handlers

        private void HandleRead()
        {
            _records.Forget();
            Repaint();
        }

        #endregion

        #region Helpers

        private void Later(Action change)
        {
            _pending.Add(change);
            Repaint();
        }

        private void ApplyPending()
        {
            for (var i = 0; i < _pending.Count; i++) _pending[i]();
            _pending.Clear();
        }

        private AgentSnapshot Selected(out string name)
        {
            var agents = _feed.Agents;
            var found = -1;
            for (var i = agents.Count - 1; i >= 0; i--)
            {
                if (!AgentNames.Matches(_feed.Names[i], _search)) continue;
                if (found < 0 || ReferenceEquals(agents[i].Source, _selected) || !ReferenceEquals(agents[found].Source, _selected))
                    found = i;
            }

            name = found < 0 ? string.Empty : _feed.Names[found];
            return found < 0 ? null : agents[found];
        }

        private void Toolbar(AgentSnapshot agent, string name)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            var search = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField, GUILayout.MinWidth(60f));
            if (search != _search) Later(() => _search = search);
            GUILayout.FlexibleSpace();
            var paused = GUILayout.Toggle(_feed.Paused, "Pause", EditorStyles.toolbarButton);
            if (paused != _feed.Paused) Later(() => _feed.Paused = paused);
            using (new EditorGUI.DisabledScope(agent == null || agent.Destroyed || agent.Target == null))
                if (GUILayout.Button("Ping", EditorStyles.toolbarButton))
                    EditorGUIUtility.PingObject(agent.Target);
            using (new EditorGUI.DisabledScope(agent == null))
                if (GUILayout.Button("Copy all", EditorStyles.toolbarButton))
                    EditorGUIUtility.systemCopyBuffer = RecordText.Of(name, agent.Records, agent.Description);
            EditorGUILayout.EndHorizontal();
        }

        private void AgentList(float width)
        {
            _agentScroll = EditorGUILayout.BeginScrollView(_agentScroll, GUILayout.Width(width));
            var chosen = Selected(out _);
            for (var i = 0; i < _feed.Agents.Count; i++)
            {
                if (!AgentNames.Matches(_feed.Names[i], _search)) continue;
                var source = _feed.Agents[i].Source;
                var selected = chosen != null && ReferenceEquals(chosen.Source, source);
                var content = new GUIContent(_feed.Names[i], _feed.Names[i]);
                if (GUILayout.Toggle(selected, content, EditorStyles.miniButton, GUILayout.Width(width - 16f))
                    && !selected)
                    Later(() => _selected = source);
            }

            EditorGUILayout.EndScrollView();
        }

        private void AgentPopup(AgentSnapshot agent)
        {
            var shown = new List<IDecisionLogSource>();
            var names = new List<string>();
            for (var i = 0; i < _feed.Agents.Count; i++)
            {
                if (!AgentNames.Matches(_feed.Names[i], _search)) continue;
                shown.Add(_feed.Agents[i].Source);
                names.Add(MenuText.Safe(_feed.Names[i]));
            }

            var held = shown.IndexOf(agent.Source);
            var picked = EditorGUILayout.Popup(held, names.ToArray());
            if (picked != held && picked >= 0) Later(() => _selected = shown[picked]);
        }

        private void Records(AgentSnapshot agent, string name, float width)
        {
            _recordScroll = EditorGUILayout.BeginScrollView(_recordScroll);
            GUILayout.Label(name, EditorStyles.boldLabel);
            if (!string.IsNullOrEmpty(agent.Description))
                GUILayout.Label(new GUIContent(agent.Description, agent.Description), EditorStyles.miniLabel);
            var notice = WindowMessage.For(agent);
            if (notice.Length > 0) EditorGUILayout.HelpBox(notice, MessageType.Info);
            var opened = RecordText.NewestDecision(agent.Records);
            for (var i = 0; i < agent.Records.Count; i++) _records.Draw(agent.Records[i], width - 16f, i == opened);
            EditorGUILayout.EndScrollView();
        }

        #endregion
    }
}
