namespace ExpansionPlugin
{
    partial class BaseBuildingCraftDismantleControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox4 = new Day2eEditor.DarkGroupBox();
            darkLabel157 = new Label();
            DismantleFlagModeComboBox = new Day2eEditor.DarkComboBox();
            CanCraftVanillaBasebuildingCB = new Day2eEditor.DarkCheckBox();
            CanCraftExpansionBasebuildingCB = new Day2eEditor.DarkCheckBox();
            CanCraftTerritoryFlagKitCB = new Day2eEditor.DarkCheckBox();
            DestroyFlagOnDismantleCB = new Day2eEditor.DarkCheckBox();
            GetTerritoryFlagKitAfterBuildCB = new Day2eEditor.DarkCheckBox();
            DismantleAnywhereCB = new Day2eEditor.DarkCheckBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(darkLabel157);
            groupBox4.Controls.Add(DismantleFlagModeComboBox);
            groupBox4.Controls.Add(CanCraftVanillaBasebuildingCB);
            groupBox4.Controls.Add(CanCraftExpansionBasebuildingCB);
            groupBox4.Controls.Add(CanCraftTerritoryFlagKitCB);
            groupBox4.Controls.Add(DestroyFlagOnDismantleCB);
            groupBox4.Controls.Add(GetTerritoryFlagKitAfterBuildCB);
            groupBox4.Controls.Add(DismantleAnywhereCB);
            groupBox4.Location = new Point(0, 0);
            groupBox4.Margin = new Padding(4, 3, 4, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(4, 3, 4, 3);
            groupBox4.Size = new Size(329, 250);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Text = "Craft / Dismantle";
            // 
            // darkLabel157
            // 
            darkLabel157.AutoSize = true;
            darkLabel157.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel157.Location = new Point(16, 129);
            darkLabel157.Margin = new Padding(4, 0, 4, 0);
            darkLabel157.Name = "darkLabel157";
            darkLabel157.Size = new Size(119, 15);
            darkLabel157.TabIndex = 20;
            darkLabel157.Text = "Dismantle Flag Mode";
            // 
            // DismantleFlagModeComboBox
            // 
            DismantleFlagModeComboBox.BackColor = Color.FromArgb(56, 56, 56);
            DismantleFlagModeComboBox.ForeColor = Color.FromArgb(230, 230, 230);
            DismantleFlagModeComboBox.FormattingEnabled = true;
            DismantleFlagModeComboBox.Location = new Point(18, 148);
            DismantleFlagModeComboBox.Margin = new Padding(4, 3, 4, 3);
            DismantleFlagModeComboBox.Name = "DismantleFlagModeComboBox";
            DismantleFlagModeComboBox.Size = new Size(304, 23);
            DismantleFlagModeComboBox.TabIndex = 4;
            DismantleFlagModeComboBox.SelectedIndexChanged += DismantleFlagModeComboBox_SelectedIndexChanged;
            // 
            // CanCraftVanillaBasebuildingCB
            // 
            CanCraftVanillaBasebuildingCB.AutoSize = true;
            CanCraftVanillaBasebuildingCB.ForeColor = Color.FromArgb(230, 230, 230);
            CanCraftVanillaBasebuildingCB.Location = new Point(20, 27);
            CanCraftVanillaBasebuildingCB.Margin = new Padding(4, 3, 4, 3);
            CanCraftVanillaBasebuildingCB.Name = "CanCraftVanillaBasebuildingCB";
            CanCraftVanillaBasebuildingCB.Size = new Size(184, 19);
            CanCraftVanillaBasebuildingCB.TabIndex = 0;
            CanCraftVanillaBasebuildingCB.Text = "Can Craft Vanilla Basebuilding";
            CanCraftVanillaBasebuildingCB.TextAlign = ContentAlignment.MiddleRight;
            CanCraftVanillaBasebuildingCB.CheckedChanged += CanCraftVanillaBasebuildingCB_CheckedChanged;
            // 
            // CanCraftExpansionBasebuildingCB
            // 
            CanCraftExpansionBasebuildingCB.AutoSize = true;
            CanCraftExpansionBasebuildingCB.ForeColor = Color.FromArgb(230, 230, 230);
            CanCraftExpansionBasebuildingCB.Location = new Point(20, 53);
            CanCraftExpansionBasebuildingCB.Margin = new Padding(4, 3, 4, 3);
            CanCraftExpansionBasebuildingCB.Name = "CanCraftExpansionBasebuildingCB";
            CanCraftExpansionBasebuildingCB.Size = new Size(204, 19);
            CanCraftExpansionBasebuildingCB.TabIndex = 1;
            CanCraftExpansionBasebuildingCB.Text = "Can Craft Expansion Basebuilding";
            CanCraftExpansionBasebuildingCB.TextAlign = ContentAlignment.MiddleRight;
            CanCraftExpansionBasebuildingCB.CheckedChanged += CanCraftExpansionBasebuildingCB_CheckedChanged;
            // 
            // CanCraftTerritoryFlagKitCB
            // 
            CanCraftTerritoryFlagKitCB.AutoSize = true;
            CanCraftTerritoryFlagKitCB.ForeColor = Color.FromArgb(230, 230, 230);
            CanCraftTerritoryFlagKitCB.Location = new Point(20, 80);
            CanCraftTerritoryFlagKitCB.Margin = new Padding(4, 3, 4, 3);
            CanCraftTerritoryFlagKitCB.Name = "CanCraftTerritoryFlagKitCB";
            CanCraftTerritoryFlagKitCB.Size = new Size(164, 19);
            CanCraftTerritoryFlagKitCB.TabIndex = 2;
            CanCraftTerritoryFlagKitCB.Text = "Can Craft Territory Flag Kit";
            CanCraftTerritoryFlagKitCB.TextAlign = ContentAlignment.MiddleRight;
            CanCraftTerritoryFlagKitCB.CheckedChanged += CanCraftTerritoryFlagKitCB_CheckedChanged;
            // 
            // DestroyFlagOnDismantleCB
            // 
            DestroyFlagOnDismantleCB.AutoSize = true;
            DestroyFlagOnDismantleCB.ForeColor = Color.FromArgb(230, 230, 230);
            DestroyFlagOnDismantleCB.Location = new Point(20, 106);
            DestroyFlagOnDismantleCB.Margin = new Padding(4, 3, 4, 3);
            DestroyFlagOnDismantleCB.Name = "DestroyFlagOnDismantleCB";
            DestroyFlagOnDismantleCB.Size = new Size(166, 19);
            DestroyFlagOnDismantleCB.TabIndex = 3;
            DestroyFlagOnDismantleCB.Text = "Destroy Flag On Dismantle";
            DestroyFlagOnDismantleCB.TextAlign = ContentAlignment.MiddleRight;
            DestroyFlagOnDismantleCB.CheckedChanged += DestroyFlagOnDismantleCB_CheckedChanged;
            // 
            // GetTerritoryFlagKitAfterBuildCB
            // 
            GetTerritoryFlagKitAfterBuildCB.AutoSize = true;
            GetTerritoryFlagKitAfterBuildCB.ForeColor = Color.FromArgb(230, 230, 230);
            GetTerritoryFlagKitAfterBuildCB.Location = new Point(20, 217);
            GetTerritoryFlagKitAfterBuildCB.Margin = new Padding(4, 3, 4, 3);
            GetTerritoryFlagKitAfterBuildCB.Name = "GetTerritoryFlagKitAfterBuildCB";
            GetTerritoryFlagKitAfterBuildCB.Size = new Size(191, 19);
            GetTerritoryFlagKitAfterBuildCB.TabIndex = 6;
            GetTerritoryFlagKitAfterBuildCB.Text = "Get Territory Flag Kit After Build";
            GetTerritoryFlagKitAfterBuildCB.TextAlign = ContentAlignment.MiddleRight;
            GetTerritoryFlagKitAfterBuildCB.CheckedChanged += GetTerritoryFlagKitAfterBuildCB_CheckedChanged;
            // 
            // DismantleAnywhereCB
            // 
            DismantleAnywhereCB.AutoSize = true;
            DismantleAnywhereCB.ForeColor = Color.FromArgb(230, 230, 230);
            DismantleAnywhereCB.Location = new Point(20, 190);
            DismantleAnywhereCB.Margin = new Padding(4, 3, 4, 3);
            DismantleAnywhereCB.Name = "DismantleAnywhereCB";
            DismantleAnywhereCB.Size = new Size(135, 19);
            DismantleAnywhereCB.TabIndex = 5;
            DismantleAnywhereCB.Text = "Dismantle Anywhere";
            DismantleAnywhereCB.TextAlign = ContentAlignment.MiddleRight;
            DismantleAnywhereCB.CheckedChanged += DismantleAnywhereCB_CheckedChanged;
            // 
            // BaseBuildingCraftDismantleControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox4);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "BaseBuildingCraftDismantleControl";
            Size = new Size(329, 250);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox4;
        private Label darkLabel157;
        private Day2eEditor.DarkComboBox DismantleFlagModeComboBox;
        private Day2eEditor.DarkCheckBox CanCraftVanillaBasebuildingCB;
        private Day2eEditor.DarkCheckBox CanCraftExpansionBasebuildingCB;
        private Day2eEditor.DarkCheckBox CanCraftTerritoryFlagKitCB;
        private Day2eEditor.DarkCheckBox DestroyFlagOnDismantleCB;
        private Day2eEditor.DarkCheckBox GetTerritoryFlagKitAfterBuildCB;
        private Day2eEditor.DarkCheckBox DismantleAnywhereCB;
    }
}
