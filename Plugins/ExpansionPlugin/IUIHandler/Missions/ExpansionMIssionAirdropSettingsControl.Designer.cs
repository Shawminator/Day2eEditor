namespace ExpansionPlugin
{
    partial class ExpansionMIssionAirdropSettingsControl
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
            AirdropMissionGB = new Day2eEditor.DarkGroupBox();
            MissionAirdropPlaneClassNameTB = new TextBox();
            darkLabel296 = new Label();
            MissionDropZoneSpeedNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel268 = new Label();
            MIssionDropZoneHeightNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel267 = new Label();
            MissionFallSpeedNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel12 = new Label();
            MissionInfectedCountNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel271 = new Label();
            MissionItemCountNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel270 = new Label();
            MIssionContainerCB = new Day2eEditor.DarkComboBox();
            MissionWeightl = new Label();
            MissionShowNotificationCB = new Day2eEditor.DarkCheckBox();
            MissionHeightNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel105 = new Label();
            darkLabel104 = new Label();
            MissionSpeedNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel102 = new Label();
            AirdropMissionGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MissionDropZoneSpeedNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MIssionDropZoneHeightNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionFallSpeedNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionInfectedCountNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionItemCountNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionHeightNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionSpeedNUD).BeginInit();
            SuspendLayout();
            // 
            // AirdropMissionGB
            // 
            AirdropMissionGB.Controls.Add(MissionAirdropPlaneClassNameTB);
            AirdropMissionGB.Controls.Add(darkLabel296);
            AirdropMissionGB.Controls.Add(MissionDropZoneSpeedNUD);
            AirdropMissionGB.Controls.Add(darkLabel268);
            AirdropMissionGB.Controls.Add(MIssionDropZoneHeightNUD);
            AirdropMissionGB.Controls.Add(darkLabel267);
            AirdropMissionGB.Controls.Add(MissionFallSpeedNUD);
            AirdropMissionGB.Controls.Add(darkLabel12);
            AirdropMissionGB.Controls.Add(MissionInfectedCountNUD);
            AirdropMissionGB.Controls.Add(darkLabel271);
            AirdropMissionGB.Controls.Add(MissionItemCountNUD);
            AirdropMissionGB.Controls.Add(darkLabel270);
            AirdropMissionGB.Controls.Add(MIssionContainerCB);
            AirdropMissionGB.Controls.Add(MissionWeightl);
            AirdropMissionGB.Controls.Add(MissionShowNotificationCB);
            AirdropMissionGB.Controls.Add(MissionHeightNUD);
            AirdropMissionGB.Controls.Add(darkLabel105);
            AirdropMissionGB.Controls.Add(darkLabel104);
            AirdropMissionGB.Controls.Add(MissionSpeedNUD);
            AirdropMissionGB.Controls.Add(darkLabel102);
            AirdropMissionGB.Location = new Point(0, 0);
            AirdropMissionGB.Margin = new Padding(4, 3, 4, 3);
            AirdropMissionGB.Name = "AirdropMissionGB";
            AirdropMissionGB.Padding = new Padding(4, 3, 4, 3);
            AirdropMissionGB.Size = new Size(537, 330);
            AirdropMissionGB.TabIndex = 3;
            AirdropMissionGB.TabStop = false;
            AirdropMissionGB.Text = "Airdrop Mission";
            // 
            // MissionAirdropPlaneClassNameTB
            // 
            MissionAirdropPlaneClassNameTB.BackColor = Color.FromArgb(56, 56, 56);
            MissionAirdropPlaneClassNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            MissionAirdropPlaneClassNameTB.Location = new Point(167, 295);
            MissionAirdropPlaneClassNameTB.Margin = new Padding(4, 3, 4, 3);
            MissionAirdropPlaneClassNameTB.BorderStyle = BorderStyle.FixedSingle;
            MissionAirdropPlaneClassNameTB.Name = "MissionAirdropPlaneClassNameTB";
            MissionAirdropPlaneClassNameTB.Size = new Size(361, 23);
            MissionAirdropPlaneClassNameTB.TabIndex = 30;
            MissionAirdropPlaneClassNameTB.TextChanged += MissionAirdropPlaneClassNameTB_TextChanged;
            // 
            // darkLabel296
            // 
            darkLabel296.AutoSize = true;
            darkLabel296.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel296.Location = new Point(16, 295);
            darkLabel296.Margin = new Padding(4, 0, 4, 0);
            darkLabel296.Name = "darkLabel296";
            darkLabel296.Size = new Size(144, 15);
            darkLabel296.TabIndex = 29;
            darkLabel296.Text = "Airdrop Plane Class Name";
            // 
            // MissionDropZoneSpeedNUD
            // 
            MissionDropZoneSpeedNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionDropZoneSpeedNUD.DecimalPlaces = 1;
            MissionDropZoneSpeedNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionDropZoneSpeedNUD.Location = new Point(167, 138);
            MissionDropZoneSpeedNUD.Margin = new Padding(4, 3, 4, 3);
            MissionDropZoneSpeedNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            MissionDropZoneSpeedNUD.BorderStyle = BorderStyle.FixedSingle;
            MissionDropZoneSpeedNUD.Name = "MissionDropZoneSpeedNUD";
            MissionDropZoneSpeedNUD.Size = new Size(140, 23);
            MissionDropZoneSpeedNUD.TabIndex = 28;
            MissionDropZoneSpeedNUD.Tag = "Speed";
            MissionDropZoneSpeedNUD.TextAlign = HorizontalAlignment.Center;
            MissionDropZoneSpeedNUD.ValueChanged += MissionDropZoneSpeedNUD_ValueChanged;
            // 
            // darkLabel268
            // 
            darkLabel268.AutoSize = true;
            darkLabel268.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel268.Location = new Point(15, 145);
            darkLabel268.Margin = new Padding(4, 0, 4, 0);
            darkLabel268.Name = "darkLabel268";
            darkLabel268.Size = new Size(98, 15);
            darkLabel268.TabIndex = 27;
            darkLabel268.Text = "Drop Zone Speed";
            // 
            // MIssionDropZoneHeightNUD
            // 
            MIssionDropZoneHeightNUD.BackColor = Color.FromArgb(56, 56, 56);
            MIssionDropZoneHeightNUD.DecimalPlaces = 1;
            MIssionDropZoneHeightNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MIssionDropZoneHeightNUD.Location = new Point(167, 78);
            MIssionDropZoneHeightNUD.Margin = new Padding(4, 3, 4, 3);
            MIssionDropZoneHeightNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            MIssionDropZoneHeightNUD.BorderStyle = BorderStyle.FixedSingle;
            MIssionDropZoneHeightNUD.Name = "MIssionDropZoneHeightNUD";
            MIssionDropZoneHeightNUD.Size = new Size(140, 23);
            MIssionDropZoneHeightNUD.TabIndex = 26;
            MIssionDropZoneHeightNUD.Tag = "Height";
            MIssionDropZoneHeightNUD.TextAlign = HorizontalAlignment.Center;
            MIssionDropZoneHeightNUD.ValueChanged += MIssionDropZoneHeightNUD_ValueChanged;
            // 
            // darkLabel267
            // 
            darkLabel267.AutoSize = true;
            darkLabel267.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel267.Location = new Point(15, 85);
            darkLabel267.Margin = new Padding(4, 0, 4, 0);
            darkLabel267.Name = "darkLabel267";
            darkLabel267.Size = new Size(102, 15);
            darkLabel267.TabIndex = 25;
            darkLabel267.Tag = "";
            darkLabel267.Text = "Drop Zone Height";
            // 
            // MissionFallSpeedNUD
            // 
            MissionFallSpeedNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionFallSpeedNUD.DecimalPlaces = 1;
            MissionFallSpeedNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionFallSpeedNUD.Location = new Point(167, 198);
            MissionFallSpeedNUD.Margin = new Padding(4, 3, 4, 3);
            MissionFallSpeedNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            MissionFallSpeedNUD.BorderStyle = BorderStyle.FixedSingle;
            MissionFallSpeedNUD.Name = "MissionFallSpeedNUD";
            MissionFallSpeedNUD.Size = new Size(140, 23);
            MissionFallSpeedNUD.TabIndex = 17;
            MissionFallSpeedNUD.Tag = "Speed";
            MissionFallSpeedNUD.TextAlign = HorizontalAlignment.Center;
            MissionFallSpeedNUD.ValueChanged += MissionFallSpeedNUD_ValueChanged;
            // 
            // darkLabel12
            // 
            darkLabel12.AutoSize = true;
            darkLabel12.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel12.Location = new Point(15, 205);
            darkLabel12.Margin = new Padding(4, 0, 4, 0);
            darkLabel12.Name = "darkLabel12";
            darkLabel12.Size = new Size(60, 15);
            darkLabel12.TabIndex = 16;
            darkLabel12.Text = "Fall Speed";
            // 
            // MissionInfectedCountNUD
            // 
            MissionInfectedCountNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionInfectedCountNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionInfectedCountNUD.Location = new Point(167, 258);
            MissionInfectedCountNUD.Margin = new Padding(4, 3, 4, 3);
            MissionInfectedCountNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            MissionInfectedCountNUD.BorderStyle = BorderStyle.FixedSingle;
            MissionInfectedCountNUD.Name = "MissionInfectedCountNUD";
            MissionInfectedCountNUD.Size = new Size(140, 23);
            MissionInfectedCountNUD.TabIndex = 22;
            MissionInfectedCountNUD.TextAlign = HorizontalAlignment.Center;
            MissionInfectedCountNUD.ValueChanged += MissionInfectedCountNUD_ValueChanged;
            // 
            // darkLabel271
            // 
            darkLabel271.AutoSize = true;
            darkLabel271.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel271.Location = new Point(16, 265);
            darkLabel271.Margin = new Padding(4, 0, 4, 0);
            darkLabel271.Name = "darkLabel271";
            darkLabel271.Size = new Size(86, 15);
            darkLabel271.TabIndex = 21;
            darkLabel271.Text = "Infected Count";
            // 
            // MissionItemCountNUD
            // 
            MissionItemCountNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionItemCountNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionItemCountNUD.Location = new Point(167, 228);
            MissionItemCountNUD.Margin = new Padding(4, 3, 4, 3);
            MissionItemCountNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            MissionItemCountNUD.BorderStyle = BorderStyle.FixedSingle;
            MissionItemCountNUD.Name = "MissionItemCountNUD";
            MissionItemCountNUD.Size = new Size(140, 23);
            MissionItemCountNUD.TabIndex = 20;
            MissionItemCountNUD.TextAlign = HorizontalAlignment.Center;
            MissionItemCountNUD.ValueChanged += MissionItemCountNUD_ValueChanged;
            // 
            // darkLabel270
            // 
            darkLabel270.AutoSize = true;
            darkLabel270.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel270.Location = new Point(15, 235);
            darkLabel270.Margin = new Padding(4, 0, 4, 0);
            darkLabel270.Name = "darkLabel270";
            darkLabel270.Size = new Size(67, 15);
            darkLabel270.TabIndex = 19;
            darkLabel270.Text = "Item Count";
            // 
            // MIssionContainerCB
            // 
            MIssionContainerCB.BackColor = Color.FromArgb(56, 56, 56);
            MIssionContainerCB.ForeColor = Color.FromArgb(230, 230, 230);
            MIssionContainerCB.FormattingEnabled = true;
            MIssionContainerCB.Items.AddRange(new object[] { "Random", "ExpansionAirdropContainer_Military", "ExpansionAirdropContainer_Basebuilding", "ExpansionAirdropContainer_Medical", "ExpansionAirdropContainer", "ExpansionAirdropContainer_Grey", "ExpansionAirdropContainer_Blue", "ExpansionAirdropContainer_Olive", "ExpansionAirdropContainer_Military_GreenCamo", "ExpansionAirdropContainer_Military_MarineCamo", "ExpansionAirdropContainer_Military_OliveCamo", "ExpansionAirdropContainer_Military_OliveCamo2", "ExpansionAirdropContainer_Military_WinterCamo" });
            MIssionContainerCB.Location = new Point(167, 167);
            MIssionContainerCB.Margin = new Padding(4, 3, 4, 3);
            MIssionContainerCB.Name = "MIssionContainerCB";
            MIssionContainerCB.Size = new Size(353, 23);
            MIssionContainerCB.TabIndex = 15;
            MIssionContainerCB.SelectedIndexChanged += MIssionContainerCB_SelectedIndexChanged;
            // 
            // MissionWeightl
            // 
            MissionWeightl.AutoSize = true;
            MissionWeightl.ForeColor = Color.FromArgb(230, 230, 230);
            MissionWeightl.Location = new Point(15, 25);
            MissionWeightl.Margin = new Padding(4, 0, 4, 0);
            MissionWeightl.Name = "MissionWeightl";
            MissionWeightl.Size = new Size(45, 15);
            MissionWeightl.TabIndex = 6;
            MissionWeightl.Tag = "";
            MissionWeightl.Text = "Weight";
            // 
            // MissionShowNotificationCB
            // 
            MissionShowNotificationCB.AutoSize = true;
            MissionShowNotificationCB.ForeColor = Color.FromArgb(230, 230, 230);
            MissionShowNotificationCB.Location = new Point(168, 21);
            MissionShowNotificationCB.Margin = new Padding(4, 3, 4, 3);
            MissionShowNotificationCB.Name = "MissionShowNotificationCB";
            MissionShowNotificationCB.Size = new Size(15, 14);
            MissionShowNotificationCB.TabIndex = 5;
            MissionShowNotificationCB.Tag = "ShowNotification";
            MissionShowNotificationCB.TextAlign = ContentAlignment.MiddleRight;
            MissionShowNotificationCB.CheckedChanged += MissionShowNotificationCB_CheckedChanged;
            // 
            // MissionHeightNUD
            // 
            MissionHeightNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionHeightNUD.DecimalPlaces = 1;
            MissionHeightNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionHeightNUD.Location = new Point(167, 48);
            MissionHeightNUD.Margin = new Padding(4, 3, 4, 3);
            MissionHeightNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            MissionHeightNUD.BorderStyle = BorderStyle.FixedSingle;
            MissionHeightNUD.Name = "MissionHeightNUD";
            MissionHeightNUD.Size = new Size(140, 23);
            MissionHeightNUD.TabIndex = 11;
            MissionHeightNUD.Tag = "Height";
            MissionHeightNUD.TextAlign = HorizontalAlignment.Center;
            MissionHeightNUD.ValueChanged += MissionHeightNUD_ValueChanged;
            // 
            // darkLabel105
            // 
            darkLabel105.AutoSize = true;
            darkLabel105.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel105.Location = new Point(15, 175);
            darkLabel105.Margin = new Padding(4, 0, 4, 0);
            darkLabel105.Name = "darkLabel105";
            darkLabel105.Size = new Size(59, 15);
            darkLabel105.TabIndex = 14;
            darkLabel105.Text = "Container";
            // 
            // darkLabel104
            // 
            darkLabel104.AutoSize = true;
            darkLabel104.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel104.Location = new Point(16, 55);
            darkLabel104.Margin = new Padding(4, 0, 4, 0);
            darkLabel104.Name = "darkLabel104";
            darkLabel104.Size = new Size(43, 15);
            darkLabel104.TabIndex = 10;
            darkLabel104.Tag = "";
            darkLabel104.Text = "Height";
            // 
            // MissionSpeedNUD
            // 
            MissionSpeedNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionSpeedNUD.DecimalPlaces = 1;
            MissionSpeedNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionSpeedNUD.Location = new Point(167, 108);
            MissionSpeedNUD.Margin = new Padding(4, 3, 4, 3);
            MissionSpeedNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            MissionSpeedNUD.BorderStyle = BorderStyle.FixedSingle;
            MissionSpeedNUD.Name = "MissionSpeedNUD";
            MissionSpeedNUD.Size = new Size(140, 23);
            MissionSpeedNUD.TabIndex = 13;
            MissionSpeedNUD.Tag = "Speed";
            MissionSpeedNUD.TextAlign = HorizontalAlignment.Center;
            MissionSpeedNUD.ValueChanged += MissionSpeedNUD_ValueChanged;
            // 
            // darkLabel102
            // 
            darkLabel102.AutoSize = true;
            darkLabel102.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel102.Location = new Point(15, 115);
            darkLabel102.Margin = new Padding(4, 0, 4, 0);
            darkLabel102.Name = "darkLabel102";
            darkLabel102.Size = new Size(39, 15);
            darkLabel102.TabIndex = 12;
            darkLabel102.Text = "Speed";
            // 
            // ExpansionMIssionAirdropSettingsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(AirdropMissionGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionMIssionAirdropSettingsControl";
            Size = new Size(537, 330);
            AirdropMissionGB.ResumeLayout(false);
            AirdropMissionGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MissionDropZoneSpeedNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MIssionDropZoneHeightNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionFallSpeedNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionInfectedCountNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionItemCountNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionHeightNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionSpeedNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox AirdropMissionGB;
        private TextBox MissionAirdropPlaneClassNameTB;
        private Label darkLabel296;
        private Day2eEditor.DarkNumericUpDown MissionDropZoneSpeedNUD;
        private Label darkLabel268;
        private Day2eEditor.DarkNumericUpDown MIssionDropZoneHeightNUD;
        private Label darkLabel267;
        private Day2eEditor.DarkNumericUpDown MissionFallSpeedNUD;
        private Label darkLabel12;
        private Day2eEditor.DarkNumericUpDown MissionInfectedCountNUD;
        private Label darkLabel271;
        private Day2eEditor.DarkNumericUpDown MissionItemCountNUD;
        private Label darkLabel270;
        private Day2eEditor.DarkComboBox MIssionContainerCB;
        private Label MissionWeightl;
        private Day2eEditor.DarkCheckBox MissionShowNotificationCB;
        private Day2eEditor.DarkNumericUpDown MissionHeightNUD;
        private Label darkLabel105;
        private Label darkLabel104;
        private Day2eEditor.DarkNumericUpDown MissionSpeedNUD;
        private Label darkLabel102;
    }
}
