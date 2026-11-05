using CoreUI.Forms;
using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EconomyPlugin
{
    /// <summary>
    /// Template for a UI Control implementing IUIHandler
    /// TODO: Replace 'ClassType' with your actual data type
    /// </summary>
    public partial class cfggameplayUIDataControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private ITEM_UIData _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public cfggameplayUIDataControl()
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
            _data = data as ITEM_UIData ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            use3DMapCB.Checked = (bool)_data.use3DMap;
            hitDirectionOverrideEnabledCB.Checked = (bool)_data.HitIndicationData.hitDirectionOverrideEnabled;
            hitDirectionBehaviourCB.SelectedIndex = (int)_data.HitIndicationData.hitDirectionBehaviour;
            hitDirectionStyleCB.SelectedIndex = (int)_data.HitIndicationData.hitDirectionStyle;
            hitDirectionMaxDurationNUD.Value = (decimal)_data.HitIndicationData.hitDirectionMaxDuration;
            hitDirectionBreakPointRelativeNUD.Value = (decimal)_data.HitIndicationData.hitDirectionBreakPointRelative;
            hitDirectionScatterNUD.Value = (decimal)_data.HitIndicationData.hitDirectionScatter;
            hitIndicationPostProcessEnabledCB.Checked = (bool)_data.HitIndicationData.hitIndicationPostProcessEnabled;

            Color selectedColor = ColorTranslator.FromHtml(_data.HitIndicationData.hitDirectionIndicatorColorStr);
            m_Color.BackColor = selectedColor;

            _suppressEvents = false;
        }
        private void UpdateTreeNodeText()
        {
            if (_nodes?.Any() != true)
            {
                // TODO: Update _nodes.Last().Text based on _data
            }
        }
        private void use3DMapCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.use3DMap = use3DMapCB.Checked;
        }
        private void hitDirectionOverrideEnabledCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HitIndicationData.hitDirectionOverrideEnabled = hitDirectionOverrideEnabledCB.Checked;
        }
        private void hitDirectionBehaviourCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HitIndicationData.hitDirectionBehaviour = hitDirectionBehaviourCB.SelectedIndex;
        }
        private void hitDirectionStyleCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HitIndicationData.hitDirectionStyle = hitDirectionStyleCB.SelectedIndex;
        }
        private void hitDirectionMaxDurationNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HitIndicationData.hitDirectionMaxDuration = Math.Round(hitDirectionMaxDurationNUD.Value, 2);
        }
        private void hitDirectionBreakPointRelativeNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HitIndicationData.hitDirectionBreakPointRelative = Math.Round(hitDirectionBreakPointRelativeNUD.Value, 2);
        }
        private void hitDirectionScatterNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HitIndicationData.hitDirectionScatter = Math.Round(hitDirectionScatterNUD.Value, 2);
        }
        private void hitIndicationPostProcessEnabledCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HitIndicationData.hitIndicationPostProcessEnabled = hitIndicationPostProcessEnabledCB.Checked;
        }
        private void m_Color_Click(object sender, EventArgs e)
        {

            Color initialColor = ColorTranslator.FromHtml(_data.HitIndicationData.hitDirectionIndicatorColorStr);
            using (AdvancedColorPickerForm picker = new AdvancedColorPickerForm(initialColor))
            {
                picker.StartPosition = FormStartPosition.CenterParent;
                if (picker.ShowDialog() == DialogResult.OK)
                {
                    string colorHex = picker.SelectedColorHex;
                    _data.HitIndicationData.hitDirectionIndicatorColorStr = colorHex;
                    Color selectedColor = ColorTranslator.FromHtml(_data.HitIndicationData.hitDirectionIndicatorColorStr);
                    m_Color.BackColor = selectedColor;
                }
            }
        }
    }
}