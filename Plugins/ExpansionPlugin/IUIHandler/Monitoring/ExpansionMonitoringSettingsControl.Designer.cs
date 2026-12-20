namespace ExpansionPlugin
{
    partial class ExpansionMonitoringSettingsControl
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
            groupBox62 = new Day2eEditor.DarkGroupBox();
            MonitoringSettingsEnabledCB = new Day2eEditor.DarkCheckBox();
            groupBox62.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox62
            // 
            groupBox62.Controls.Add(MonitoringSettingsEnabledCB);
            groupBox62.Location = new Point(0, 0);
            groupBox62.Margin = new Padding(4, 3, 4, 3);
            groupBox62.Name = "groupBox62";
            groupBox62.Padding = new Padding(4, 3, 4, 3);
            groupBox62.Size = new Size(144, 65);
            groupBox62.TabIndex = 9;
            groupBox62.TabStop = false;
            groupBox62.Text = "Monitoring Settings";
            // 
            // MonitoringSettingsEnabledCB
            // 
            MonitoringSettingsEnabledCB.AutoSize = true;
            MonitoringSettingsEnabledCB.ForeColor = Color.FromArgb(230, 230, 230);
            MonitoringSettingsEnabledCB.Location = new Point(26, 34);
            MonitoringSettingsEnabledCB.Margin = new Padding(4, 3, 4, 3);
            MonitoringSettingsEnabledCB.Name = "MonitoringSettingsEnabledCB";
            MonitoringSettingsEnabledCB.Size = new Size(68, 19);
            MonitoringSettingsEnabledCB.TabIndex = 0;
            MonitoringSettingsEnabledCB.Text = "Enabled";
            MonitoringSettingsEnabledCB.TextAlign = ContentAlignment.MiddleRight;
            MonitoringSettingsEnabledCB.CheckedChanged += MonitoringSettingsEnabledCB_CheckedChanged;
            // 
            // ExpansionMonitoringSettingsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox62);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionMonitoringSettingsControl";
            Size = new Size(144, 65);
            groupBox62.ResumeLayout(false);
            groupBox62.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox62;
        private Day2eEditor.DarkCheckBox MonitoringSettingsEnabledCB;
    }
}
