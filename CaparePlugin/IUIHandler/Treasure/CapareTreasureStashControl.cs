using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// Treasure stash
    /// </summary>
    public partial class CapareTreasureStashControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private CapareTreasureStash _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareTreasureStashControl()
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
            _data = data as CapareTreasureStash ?? throw new InvalidCastException();
            _nodes = selectedNodes;
            _data.StashPosition ??= new CapareTreasureStashPosition();
            _data.StashPosition.Position ??= new Vec3(0f, 0f, 0f);
            _data.StashPosition.Rotation ??= new Vec3(0f, 0f, 0f);

            _suppressEvents = true;

            StashNameTB.Text = _data.StashName ?? "";
            DescriptionTB.Text = _data.Description ?? "";
            ContainerTypeTB.Text = _data.ContainerType ?? "";
            IsUndergroundCB.Checked = _data.IsUnderground;
            SetNUD(TriggerRadiusNUD, (decimal)_data.TriggerRadius);
            SetNUD(PositionXNUD, (decimal)_data.StashPosition.Position.X);
            SetNUD(PositionYNUD, (decimal)_data.StashPosition.Position.Y);
            SetNUD(PositionZNUD, (decimal)_data.StashPosition.Position.Z);
            SetNUD(RotationXNUD, (decimal)_data.StashPosition.Rotation.X);
            SetNUD(RotationYNUD, (decimal)_data.StashPosition.Rotation.Y);
            SetNUD(RotationZNUD, (decimal)_data.StashPosition.Rotation.Z);

            _suppressEvents = false;
        }

        #region Helper Methods
        private void Changed()
        {
            if (_nodes?.Any() == true)
                _nodes.Last().Text = _data.ToString();
            DataChanged?.Invoke();
        }
        private static void SetNUD(NumericUpDown nud, decimal value)
        {
            nud.Value = Math.Clamp(value, nud.Minimum, nud.Maximum);
        }

        #endregion

        private void StashNameTB_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StashName = StashNameTB.Text;
            Changed();
        }
        private void DescriptionTB_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.Description = DescriptionTB.Text;
            Changed();
        }
        private void ContainerTypeTB_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.ContainerType = ContainerTypeTB.Text;
            Changed();
        }
        private void IsUndergroundCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.IsUnderground = IsUndergroundCB.Checked;
            Changed();
        }
        private void TriggerRadiusNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.TriggerRadius = (float)TriggerRadiusNUD.Value;
            Changed();
        }
        private void PositionXNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StashPosition.Position.X = (float)PositionXNUD.Value;
            Changed();
        }
        private void PositionYNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StashPosition.Position.Y = (float)PositionYNUD.Value;
            Changed();
        }
        private void PositionZNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StashPosition.Position.Z = (float)PositionZNUD.Value;
            Changed();
        }
        private void RotationXNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StashPosition.Rotation.X = (float)RotationXNUD.Value;
            Changed();
        }
        private void RotationYNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StashPosition.Rotation.Y = (float)RotationYNUD.Value;
            Changed();
        }
        private void RotationZNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StashPosition.Rotation.Z = (float)RotationZNUD.Value;
            Changed();
        }
    }
}
