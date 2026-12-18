using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// Dead Signal settings
    /// </summary>
    public partial class CapareDeadSignalGeneralControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private CapareDeadSignalData _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareDeadSignalGeneralControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Returns the UserControl instance
        /// </summary>
        public Control GetControl() => this;

        /// <summary>
        /// Loads data into the control and stores the selected tree nodes
        /// </summary>
        public void LoadFromData(Type parentType, object data, List<TreeNode> selectedNodes)
        {
            _parentType = parentType;
            _data = data as CapareDeadSignalData ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            ConfigVersionValueL.Text = _data.ConfigVersion.ToString();
            DebugLoggingCB.Checked = _data.DebugLogging;
            BroadcastEnabledCB.Checked = _data.BroadcastEnabled;
            BlowoutEnabledCB.Checked = _data.BlowoutEnabled;
            RunEventManagerCB.Checked = _data.RunEventManager;
            SetNUD(EventWeightNUD, (decimal)_data.EventWeight);
            SetNUD(EventCooldownSecondsNUD, (decimal)_data.EventCooldownSeconds);
            SetNUD(RestartIntervalHoursNUD, (decimal)_data.RestartIntervalHours);
            SetNUD(MinRealHoursBetweenEventsNUD, (decimal)_data.MinRealHoursBetweenEvents);
            SetNUD(InitPhaseSecondsNUD, (decimal)_data.InitPhaseSeconds);
            SetNUD(MidPhaseSecondsNUD, (decimal)_data.MidPhaseSeconds);
            SetNUD(QuestContainerRefillMinutesNUD, (decimal)_data.QuestContainerRefillMinutes);

            _suppressEvents = false;
        }

        #region Helper Methods
        private void Changed()
        {
            DataChanged?.Invoke();
        }
        private static void SetNUD(NumericUpDown nud, decimal value)
        {
            nud.Value = Math.Clamp(value, nud.Minimum, nud.Maximum);
        }

        #endregion

        private void DebugLoggingCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.DebugLogging = DebugLoggingCB.Checked;
            Changed();
        }
        private void BroadcastEnabledCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.BroadcastEnabled = BroadcastEnabledCB.Checked;
            Changed();
        }
        private void BlowoutEnabledCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.BlowoutEnabled = BlowoutEnabledCB.Checked;
            Changed();
        }
        private void RunEventManagerCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.RunEventManager = RunEventManagerCB.Checked;
            Changed();
        }
        private void EventWeightNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.EventWeight = (float)EventWeightNUD.Value;
            Changed();
        }
        private void EventCooldownSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.EventCooldownSeconds = (float)EventCooldownSecondsNUD.Value;
            Changed();
        }
        private void RestartIntervalHoursNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.RestartIntervalHours = (float)RestartIntervalHoursNUD.Value;
            Changed();
        }
        private void MinRealHoursBetweenEventsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MinRealHoursBetweenEvents = (float)MinRealHoursBetweenEventsNUD.Value;
            Changed();
        }
        private void InitPhaseSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.InitPhaseSeconds = (float)InitPhaseSecondsNUD.Value;
            Changed();
        }
        private void MidPhaseSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MidPhaseSeconds = (float)MidPhaseSecondsNUD.Value;
            Changed();
        }
        private void QuestContainerRefillMinutesNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.QuestContainerRefillMinutes = (float)QuestContainerRefillMinutesNUD.Value;
            Changed();
        }
    }
}
