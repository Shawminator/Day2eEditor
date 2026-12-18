using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// Dead Signal blowout
    /// </summary>
    public partial class CapareDeadSignalBlowoutControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private CapareDeadSignalBlowout _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareDeadSignalBlowoutControl()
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
            _data = data as CapareDeadSignalBlowout ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            SetNUD(BlackoutSecondsNUD, (decimal)_data.BlackoutSeconds);
            SetNUD(ReducedBlackoutSecondsNUD, (decimal)_data.ReducedBlackoutSeconds);
            SetNUD(GroundZeroRadiusNUD, (decimal)_data.GroundZeroRadius);
            SetNUD(ShockwaveRadiusNUD, (decimal)_data.ShockwaveRadius);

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

        private void BlackoutSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.BlackoutSeconds = (float)BlackoutSecondsNUD.Value;
            Changed();
        }
        private void ReducedBlackoutSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.ReducedBlackoutSeconds = (float)ReducedBlackoutSecondsNUD.Value;
            Changed();
        }
        private void GroundZeroRadiusNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.GroundZeroRadius = (float)GroundZeroRadiusNUD.Value;
            Changed();
        }
        private void ShockwaveRadiusNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.ShockwaveRadius = (float)ShockwaveRadiusNUD.Value;
            Changed();
        }
    }
}
