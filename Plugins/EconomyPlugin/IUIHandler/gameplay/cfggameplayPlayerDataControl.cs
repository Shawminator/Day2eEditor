using Day2eEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EconomyPlugin
{
    /// <summary>
    /// Template for a UI Control implementing IUIHandler
    /// TODO: Replace 'ClassType' with your actual data type
    /// </summary>
    public partial class cfggameplayPlayerDataControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private ITEM_PlayerData _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public cfggameplayPlayerDataControl()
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
            _data = data as ITEM_PlayerData ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            disablePersonalLightCB.Checked = (bool)_data.disablePersonalLight;
            sprintStaminaModifierErcNUD.Value = (decimal)_data.StaminaData.sprintStaminaModifierErc;
            sprintStaminaModifierCroNUD.Value = (decimal)_data.StaminaData.sprintStaminaModifierCro;
            staminaWeightLimitThresholdNUD.Value = (decimal)_data.StaminaData.staminaWeightLimitThreshold;
            staminaMaxNUD.Value = (decimal)_data.StaminaData.staminaMax;
            staminaKgToStaminaPercentPenaltyNUD.Value = (decimal)_data.StaminaData.staminaKgToStaminaPercentPenalty;
            staminaMinCapNUD.Value = (decimal)_data.StaminaData.staminaMinCap;
            sprintSwimmingStaminaModifierNUD.Value = (decimal)_data.StaminaData.sprintSwimmingStaminaModifier;
            sprintLadderStaminaModifierNUD.Value = (decimal)_data.StaminaData.sprintLadderStaminaModifier;
            meleeStaminaModifierNUD.Value = (decimal)_data.StaminaData.meleeStaminaModifier;
            obstacleTraversalStaminaModifierNUD.Value = (decimal)_data.StaminaData.obstacleTraversalStaminaModifier;
            holdBreathStaminaModifierNUD.Value = (decimal)_data.StaminaData.holdBreathStaminaModifier;

            shockRefillSpeedConsciousNUD.Value = (decimal)_data.ShockHandlingData.shockRefillSpeedConscious;
            shockRefillSpeedUnconsciousNUD.Value = (decimal)_data.ShockHandlingData.shockRefillSpeedUnconscious;
            allowRefillSpeedModifierCB.Checked = (bool)_data.ShockHandlingData.allowRefillSpeedModifier;

            timeToStrafeJogNUD.Value = (decimal)_data.MovementData.timeToStrafeJog;
            rotationSpeedJogNUD.Value = (decimal)_data.MovementData.rotationSpeedJog;
            timeToSprintNUD.Value = (decimal)_data.MovementData.timeToSprint;
            timeToStrafeSprintNUD.Value = (decimal)_data.MovementData.timeToStrafeSprint;
            rotationSpeedSprintNUD.Value = (decimal)_data.MovementData.rotationSpeedSprint;
            allowStaminaAffectInertiaCB.Checked = (bool)_data.MovementData.allowStaminaAffectInertia;

            staminaDepletionSpeedNUD.Value = (decimal)_data.DrowningData.staminaDepletionSpeed;
            healthDepletionSpeedNUD.Value = (decimal)_data.DrowningData.healthDepletionSpeed;
            shockDepletionSpeedNUD.Value = (decimal)_data.DrowningData.shockDepletionSpeed;

            staticModeCB.DataSource = Enum.GetValues<EWeaponObstructionMode>()
                .Select(x => new
                {
                    Value = x,
                    Text = GetDescription(x)
                })
                .ToList();

            staticModeCB.DisplayMember = "Text";
            staticModeCB.ValueMember = "Value";

            dynamicModeCB.DataSource = Enum.GetValues<EWeaponObstructionMode>()
                .Select(x => new
                {
                    Value = x,
                    Text = GetDescription(x)
                })
                .ToList();

            dynamicModeCB.DisplayMember = "Text";
            dynamicModeCB.ValueMember = "Value";

            staticModeCB.SelectedValue = _data.WeaponObstructionData.staticMode;
            dynamicModeCB.SelectedValue = _data.WeaponObstructionData.dynamicMode;

            _suppressEvents = false;
        }
        public static string GetDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());

            var attribute = field?
                .GetCustomAttributes(typeof(DescriptionAttribute), false)
                .Cast<DescriptionAttribute>()
                .FirstOrDefault();

            return attribute?.Description ?? value.ToString();
        }
        private void disablePersonalLightCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.disablePersonalLight = disablePersonalLightCB.Checked;
        }
        private void sprintStaminaModifierErcNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.sprintStaminaModifierErc = Math.Round(sprintStaminaModifierErcNUD.Value, 2);
        }
        private void sprintStaminaModifierCroNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.sprintStaminaModifierCro = Math.Round(sprintStaminaModifierCroNUD.Value, 2);
        }
        private void staminaWeightLimitThresholdNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.staminaWeightLimitThreshold = Math.Round(staminaWeightLimitThresholdNUD.Value, 2);
        }
        private void staminaMaxNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.staminaMax = Math.Round(staminaMaxNUD.Value, 2);
        }
        private void staminaKgToStaminaPercentPenaltyNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.staminaKgToStaminaPercentPenalty = Math.Round(staminaKgToStaminaPercentPenaltyNUD.Value, 2);
        }
        private void staminaMinCapNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.staminaMinCap = Math.Round(staminaMinCapNUD.Value, 2);
        }
        private void sprintSwimmingStaminaModifierNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.sprintSwimmingStaminaModifier = Math.Round(sprintSwimmingStaminaModifierNUD.Value, 2);
        }
        private void sprintLadderStaminaModifierNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.sprintLadderStaminaModifier = Math.Round(sprintLadderStaminaModifierNUD.Value, 2);
        }
        private void meleeStaminaModifierNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.meleeStaminaModifier = Math.Round(meleeStaminaModifierNUD.Value, 2);
        }
        private void obstacleTraversalStaminaModifierNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.obstacleTraversalStaminaModifier = Math.Round(obstacleTraversalStaminaModifierNUD.Value, 2);
        }
        private void holdBreathStaminaModifierNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.StaminaData.holdBreathStaminaModifier = Math.Round(holdBreathStaminaModifierNUD.Value, 2);
        }
        private void shockRefillSpeedConsciousNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.ShockHandlingData.shockRefillSpeedConscious = Math.Round(shockRefillSpeedConsciousNUD.Value, 2);
        }
        private void shockRefillSpeedUnconsciousNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.ShockHandlingData.shockRefillSpeedUnconscious = Math.Round(shockRefillSpeedUnconsciousNUD.Value, 2);
        }
        private void allowRefillSpeedModifierCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.ShockHandlingData.allowRefillSpeedModifier = allowRefillSpeedModifierCB.Checked;
        }
        private void staminaDepletionSpeedNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.DrowningData.staminaDepletionSpeed = Math.Round(staminaDepletionSpeedNUD.Value, 2);
        }
        private void healthDepletionSpeedNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.DrowningData.healthDepletionSpeed = Math.Round(healthDepletionSpeedNUD.Value, 2);
        }
        private void shockDepletionSpeedNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.DrowningData.shockDepletionSpeed = Math.Round(shockDepletionSpeedNUD.Value, 2);
        }
        private void timeToStrafeJogNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MovementData.timeToStrafeJog = Math.Round(timeToStrafeJogNUD.Value, 2);
        }
        private void rotationSpeedJogNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MovementData.rotationSpeedJog = Math.Round(rotationSpeedJogNUD.Value, 2);
        }
        private void timeToSprintNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MovementData.timeToSprint = Math.Round(timeToSprintNUD.Value, 2);
        }
        private void timeToStrafeSprintNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MovementData.timeToStrafeSprint = Math.Round(timeToStrafeSprintNUD.Value, 2);
        }
        private void rotationSpeedSprintNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MovementData.rotationSpeedSprint = Math.Round(rotationSpeedSprintNUD.Value, 2);
        }
        private void allowStaminaAffectInertiaCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.MovementData.allowStaminaAffectInertia = allowStaminaAffectInertiaCB.Checked;
        }
        private void staticModeCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.WeaponObstructionData.staticMode = (EWeaponObstructionMode)staticModeCB.SelectedValue;
        }
        private void dynamicModeCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.WeaponObstructionData.dynamicMode = (EWeaponObstructionMode)dynamicModeCB.SelectedValue;
        }
    }
}