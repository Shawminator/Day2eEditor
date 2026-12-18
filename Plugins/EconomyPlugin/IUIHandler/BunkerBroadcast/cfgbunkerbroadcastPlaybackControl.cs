using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EconomyPlugin
{
    /// <summary>
    /// cfgbunkerbroadcast.json - playbackSettings (the morse code timing)
    /// </summary>
    public partial class cfgbunkerbroadcastPlaybackControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private BunkerBroadcastPlaybackSettings _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public cfgbunkerbroadcastPlaybackControl()
        {
            InitializeComponent();
        }

        public Control GetControl() => this;

        public void LoadFromData(Type parentType, object data, List<TreeNode> selectedNodes)
        {
            _parentType = parentType;
            _data = data as BunkerBroadcastPlaybackSettings ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            var d = BunkerBroadcastPlaybackSettings.CreateDefault();
            dotDurationNUD.Value = _data.dotDuration ?? d.dotDuration!.Value;
            dashDurationNUD.Value = _data.dashDuration ?? d.dashDuration!.Value;
            symbolGapDurationNUD.Value = _data.symbolGapDuration ?? d.symbolGapDuration!.Value;
            wordGapDurationNUD.Value = _data.wordGapDuration ?? d.wordGapDuration!.Value;
            pauseBetweenBunkersNUD.Value = _data.pauseBetweenBunkers ?? d.pauseBetweenBunkers!.Value;
            messageRepetitionsNUD.Value = _data.messageRepetitions ?? 0;
            bunkerRepetitionsNUD.Value = _data.bunkerRepetitions ?? 0;

            _suppressEvents = false;
        }
        private void dotDurationNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.dotDuration = dotDurationNUD.Value;
        }
        private void dashDurationNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.dashDuration = dashDurationNUD.Value;
        }
        private void symbolGapDurationNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.symbolGapDuration = symbolGapDurationNUD.Value;
        }
        private void wordGapDurationNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.wordGapDuration = wordGapDurationNUD.Value;
        }
        private void pauseBetweenBunkersNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.pauseBetweenBunkers = pauseBetweenBunkersNUD.Value;
        }
        private void messageRepetitionsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.messageRepetitions = (int)messageRepetitionsNUD.Value;
        }
        private void bunkerRepetitionsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.bunkerRepetitions = (int)bunkerRepetitionsNUD.Value;
        }
    }
}
