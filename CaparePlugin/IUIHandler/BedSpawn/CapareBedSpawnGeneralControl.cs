using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// Bed Spawn settings
    /// </summary>
    public partial class CapareBedSpawnGeneralControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private CapareBedSpawnData _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareBedSpawnGeneralControl()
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
            _data = data as CapareBedSpawnData ?? throw new InvalidCastException();
            _nodes = selectedNodes;
            _data.SpawnSelectHoldPosition ??= new Vec3(0f, 0f, 0f);

            _suppressEvents = true;

            SetNUD(NumberOfBedspawnAllowedNUD, (decimal)_data.NumberOfBedspawnAllowed);
            UseRandomBedWhenMultipleCB.Checked = _data.UseRandomBedWhenMultiple;
            SetNUD(SpawnHeightOffsetNUD, (decimal)_data.SpawnHeightOffset);
            SetNUD(BedLifetimeSecondsNUD, (decimal)_data.BedLifetimeSeconds);
            RefreshLifetimeOnUseCB.Checked = _data.RefreshLifetimeOnUse;
            UseExpansionFlagRespawnCB.Checked = _data.UseExpansionFlagRespawn;
            CanDestroyOtherBedsCB.Checked = _data.CanDestroyOtherBeds;
            SetNUD(DestroyTimeSecondsNUD, (decimal)_data.DestroyTimeSeconds);
            EnableSpawnSelectMenuCB.Checked = _data.EnableSpawnSelectMenu;
            SetNUD(SpawnSelectTimeoutSecondsNUD, (decimal)_data.SpawnSelectTimeoutSeconds);
            SetNUD(BedRespawnCooldownSecondsNUD, (decimal)_data.BedRespawnCooldownSeconds);
            HideCharacterWhileSelectingCB.Checked = _data.HideCharacterWhileSelecting;
            SetNUD(HoldXNUD, (decimal)_data.SpawnSelectHoldPosition.X);
            SetNUD(HoldYNUD, (decimal)_data.SpawnSelectHoldPosition.Y);
            SetNUD(HoldZNUD, (decimal)_data.SpawnSelectHoldPosition.Z);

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

        private void NumberOfBedspawnAllowedNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.NumberOfBedspawnAllowed = (int)NumberOfBedspawnAllowedNUD.Value;
            Changed();
        }
        private void UseRandomBedWhenMultipleCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.UseRandomBedWhenMultiple = UseRandomBedWhenMultipleCB.Checked;
            Changed();
        }
        private void SpawnHeightOffsetNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SpawnHeightOffset = (float)SpawnHeightOffsetNUD.Value;
            Changed();
        }
        private void BedLifetimeSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.BedLifetimeSeconds = (int)BedLifetimeSecondsNUD.Value;
            Changed();
        }
        private void RefreshLifetimeOnUseCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.RefreshLifetimeOnUse = RefreshLifetimeOnUseCB.Checked;
            Changed();
        }
        private void UseExpansionFlagRespawnCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.UseExpansionFlagRespawn = UseExpansionFlagRespawnCB.Checked;
            Changed();
        }
        private void CanDestroyOtherBedsCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.CanDestroyOtherBeds = CanDestroyOtherBedsCB.Checked;
            Changed();
        }
        private void DestroyTimeSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.DestroyTimeSeconds = (int)DestroyTimeSecondsNUD.Value;
            Changed();
        }
        private void EnableSpawnSelectMenuCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.EnableSpawnSelectMenu = EnableSpawnSelectMenuCB.Checked;
            Changed();
        }
        private void SpawnSelectTimeoutSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SpawnSelectTimeoutSeconds = (int)SpawnSelectTimeoutSecondsNUD.Value;
            Changed();
        }
        private void BedRespawnCooldownSecondsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.BedRespawnCooldownSeconds = (int)BedRespawnCooldownSecondsNUD.Value;
            Changed();
        }
        private void HideCharacterWhileSelectingCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.HideCharacterWhileSelecting = HideCharacterWhileSelectingCB.Checked;
            Changed();
        }
        private void HoldXNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SpawnSelectHoldPosition.X = (float)HoldXNUD.Value;
            Changed();
        }
        private void HoldYNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SpawnSelectHoldPosition.Y = (float)HoldYNUD.Value;
            Changed();
        }
        private void HoldZNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SpawnSelectHoldPosition.Z = (float)HoldZNUD.Value;
            Changed();
        }
    }
}
