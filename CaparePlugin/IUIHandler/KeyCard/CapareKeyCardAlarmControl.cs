using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// KeyCard door location - Alarm section
    /// </summary>
    public partial class CapareKeyCardAlarmControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private KeyCardLocations _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareKeyCardAlarmControl()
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
            _data = data as KeyCardLocations ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            UseAlarmCB.Checked = _data.UseAlarm;
            AlarmSoundTB.Text = _data.AlarmSound ?? "";
            AlarmMapwideCB.Checked = _data.AlarmMapwide;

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

        private void UseAlarmCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.UseAlarm = UseAlarmCB.Checked;
            Changed();
        }
        private void AlarmSoundTB_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.AlarmSound = AlarmSoundTB.Text;
            Changed();
        }
        private void AlarmMapwideCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.AlarmMapwide = AlarmMapwideCB.Checked;
            Changed();
        }
    }
}
