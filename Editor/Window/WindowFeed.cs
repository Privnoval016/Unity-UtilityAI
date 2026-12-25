using System;
using System.Collections.Generic;
using UnityEditor;

namespace UtilityAI.EditorTools
{
    /** <summary>Keeps the window's snapshots current: throttled, stopped while paused and once Play ends.</summary> */
    internal sealed class WindowFeed
    {
        private const double Interval = 0.2;

        #region Private Fields

        private readonly List<DecisionLog> _watched = new();
        private bool _stale;
        private bool _paused;
        private double _readAt;

        #endregion

        #region Properties

        /** <summary>The agents as last read.</summary> */
        public IReadOnlyList<AgentSnapshot> Agents { get; private set; } = new List<AgentSnapshot>();

        /** <summary>The listed names, in the same order.</summary> */
        public IReadOnlyList<string> Names { get; private set; } = new List<string>();

        /** <summary>Whether Play has ended and the last records are being kept.</summary> */
        public bool Ended { get; private set; }

        /** <summary>Whether reading is stopped while the user reads.</summary> */
        public bool Paused
        {
            get => _paused;
            set
            {
                _paused = value;
                _stale |= !value;
            }
        }

        /** <summary>Raised after a new read.</summary> */
        public event Action OnRead = delegate { };

        #endregion

        #region Public API

        /** <summary>Starts listening and reads once.</summary> */
        public void Open()
        {
            DecisionLogRegistry.OnChanged += HandleChanged;
            EditorApplication.playModeStateChanged += HandlePlayMode;
            EditorApplication.update += HandleUpdate;
            Read();
        }

        /** <summary>Stops listening.</summary> */
        public void Close()
        {
            DecisionLogRegistry.OnChanged -= HandleChanged;
            EditorApplication.playModeStateChanged -= HandlePlayMode;
            EditorApplication.update -= HandleUpdate;
            Unwatch();
        }

        /** <summary>Reads now. Once Play has ended, an empty registry keeps what was read before.</summary> */
        public void Read()
        {
            _stale = false;
            _readAt = EditorApplication.timeSinceStartup;
            var sources = DecisionLogRegistry.Sources;
            if (Ended && sources.Count == 0) return;
            Ended = false;
            Agents = AgentCapture.Take(sources, Agents);
            Names = AgentNames.Of(Agents);
            Unwatch();
            foreach (var source in sources)
            {
                source.Log.OnRecorded += HandleChanged;
                _watched.Add(source.Log);
            }

            OnRead();
        }

        #endregion

        #region Event Handlers

        private void HandleChanged() => _stale = true;

        private void HandleUpdate()
        {
            if (!_stale || Paused || Ended || EditorApplication.timeSinceStartup - _readAt < Interval) return;
            Read();
        }

        private void HandlePlayMode(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingPlayMode)
            {
                if (!Paused) Read();
                Ended = Agents.Count > 0;
                Unwatch();
                OnRead();
            }
            else if (change == PlayModeStateChange.EnteredPlayMode)
            {
                Ended = false;
                _stale = true;
            }
        }

        #endregion

        #region Helpers

        private void Unwatch()
        {
            foreach (var log in _watched) log.OnRecorded -= HandleChanged;
            _watched.Clear();
        }

        #endregion
    }
}
