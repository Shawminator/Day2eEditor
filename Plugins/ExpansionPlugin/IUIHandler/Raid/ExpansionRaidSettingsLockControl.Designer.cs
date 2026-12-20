namespace ExpansionPlugin
{
    partial class ExpansionRaidSettingsLockControl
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
            groupBox26 = new Day2eEditor.DarkGroupBox();
            CanRaidLocksOnWallsCB = new Day2eEditor.DarkComboBox();
            darkLabel295 = new Label();
            CanRaidLocksOnTentsCB = new Day2eEditor.DarkCheckBox();
            CanRaidLocksOnFencesCB = new Day2eEditor.DarkCheckBox();
            darkLabel72 = new Label();
            LockRaidToolDamagePercentNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel74 = new Label();
            LockRaidToolCyclesNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel76 = new Label();
            LockOnTentRaidToolTimeSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel77 = new Label();
            LockOnFenceRaidToolTimeSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel78 = new Label();
            LockOnWallRaidToolTimeSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            label1 = new Label();
            label2 = new Label();
            groupBox26.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LockRaidToolDamagePercentNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LockRaidToolCyclesNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LockOnTentRaidToolTimeSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LockOnFenceRaidToolTimeSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LockOnWallRaidToolTimeSecondsNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox26
            // 
            groupBox26.Controls.Add(label2);
            groupBox26.Controls.Add(CanRaidLocksOnWallsCB);
            groupBox26.Controls.Add(label1);
            groupBox26.Controls.Add(darkLabel295);
            groupBox26.Controls.Add(CanRaidLocksOnTentsCB);
            groupBox26.Controls.Add(darkLabel72);
            groupBox26.Controls.Add(CanRaidLocksOnFencesCB);
            groupBox26.Controls.Add(LockRaidToolDamagePercentNUD);
            groupBox26.Controls.Add(darkLabel74);
            groupBox26.Controls.Add(LockRaidToolCyclesNUD);
            groupBox26.Controls.Add(darkLabel76);
            groupBox26.Controls.Add(LockOnTentRaidToolTimeSecondsNUD);
            groupBox26.Controls.Add(darkLabel77);
            groupBox26.Controls.Add(LockOnFenceRaidToolTimeSecondsNUD);
            groupBox26.Controls.Add(darkLabel78);
            groupBox26.Controls.Add(LockOnWallRaidToolTimeSecondsNUD);
            groupBox26.Location = new Point(0, 0);
            groupBox26.Margin = new Padding(4, 3, 4, 3);
            groupBox26.Name = "groupBox26";
            groupBox26.Padding = new Padding(4, 3, 4, 3);
            groupBox26.Size = new Size(531, 271);
            groupBox26.TabIndex = 14;
            groupBox26.TabStop = false;
            groupBox26.Text = "Locks";
            // 
            // CanRaidLocksOnWallsCB
            // 
            CanRaidLocksOnWallsCB.FormattingEnabled = true;
            CanRaidLocksOnWallsCB.Location = new Point(251, 22);
            CanRaidLocksOnWallsCB.Margin = new Padding(4, 3, 4, 3);
            CanRaidLocksOnWallsCB.BackColor = Color.FromArgb(56, 56, 56);
            CanRaidLocksOnWallsCB.ForeColor = Color.FromArgb(230, 230, 230);
            CanRaidLocksOnWallsCB.Name = "CanRaidLocksOnWallsCB";
            CanRaidLocksOnWallsCB.Size = new Size(269, 23);
            CanRaidLocksOnWallsCB.TabIndex = 1;
            CanRaidLocksOnWallsCB.SelectedIndexChanged += CanRaidLocksOnWallsCB_SelectedIndexChanged;
            // 
            // darkLabel295
            // 
            darkLabel295.AutoSize = true;
            darkLabel295.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel295.Location = new Point(14, 25);
            darkLabel295.Margin = new Padding(4, 0, 4, 0);
            darkLabel295.Name = "darkLabel295";
            darkLabel295.Size = new Size(137, 15);
            darkLabel295.TabIndex = 0;
            darkLabel295.Text = "Can Raid Locks On Walls";
            // 
            // CanRaidLocksOnTentsCB
            // 
            CanRaidLocksOnTentsCB.AutoSize = true;
            CanRaidLocksOnTentsCB.ForeColor = Color.FromArgb(230, 230, 230);
            CanRaidLocksOnTentsCB.Location = new Point(251, 56);
            CanRaidLocksOnTentsCB.Margin = new Padding(4, 3, 4, 3);
            CanRaidLocksOnTentsCB.Name = "CanRaidLocksOnTentsCB";
            CanRaidLocksOnTentsCB.Size = new Size(15, 14);
            CanRaidLocksOnTentsCB.TabIndex = 2;
            CanRaidLocksOnTentsCB.TextAlign = ContentAlignment.MiddleRight;
            CanRaidLocksOnTentsCB.CheckedChanged += CanRaidLocksOnTentsCB_CheckedChanged;
            // 
            // CanRaidLocksOnFencesCB
            // 
            CanRaidLocksOnFencesCB.AutoSize = true;
            CanRaidLocksOnFencesCB.ForeColor = Color.FromArgb(230, 230, 230);
            CanRaidLocksOnFencesCB.Location = new Point(251, 86);
            CanRaidLocksOnFencesCB.Margin = new Padding(4, 3, 4, 3);
            CanRaidLocksOnFencesCB.Name = "CanRaidLocksOnFencesCB";
            CanRaidLocksOnFencesCB.Size = new Size(15, 14);
            CanRaidLocksOnFencesCB.TabIndex = 3;
            CanRaidLocksOnFencesCB.TextAlign = ContentAlignment.MiddleRight;
            CanRaidLocksOnFencesCB.CheckedChanged += CanRaidLocksOnFencesCB_CheckedChanged;
            // 
            // darkLabel72
            // 
            darkLabel72.AutoSize = true;
            darkLabel72.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel72.Location = new Point(14, 235);
            darkLabel72.Margin = new Padding(4, 0, 4, 0);
            darkLabel72.Name = "darkLabel72";
            darkLabel72.Size = new Size(173, 15);
            darkLabel72.TabIndex = 16;
            darkLabel72.Text = "Lock Raid Tool Damage Percent";
            // 
            // LockRaidToolDamagePercentNUD
            // 
            LockRaidToolDamagePercentNUD.BackColor = Color.FromArgb(56, 56, 56);
            LockRaidToolDamagePercentNUD.DecimalPlaces = 1;
            LockRaidToolDamagePercentNUD.ForeColor = Color.FromArgb(230, 230, 230);
            LockRaidToolDamagePercentNUD.Location = new Point(251, 233);
            LockRaidToolDamagePercentNUD.Margin = new Padding(4, 3, 4, 3);
            LockRaidToolDamagePercentNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            LockRaidToolDamagePercentNUD.BorderStyle = BorderStyle.FixedSingle;
            LockRaidToolDamagePercentNUD.Name = "LockRaidToolDamagePercentNUD";
            LockRaidToolDamagePercentNUD.Size = new Size(83, 23);
            LockRaidToolDamagePercentNUD.TabIndex = 17;
            LockRaidToolDamagePercentNUD.TextAlign = HorizontalAlignment.Center;
            LockRaidToolDamagePercentNUD.ValueChanged += LockRaidToolDamagePercentNUD_ValueChanged;
            // 
            // darkLabel74
            // 
            darkLabel74.AutoSize = true;
            darkLabel74.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel74.Location = new Point(14, 205);
            darkLabel74.Margin = new Padding(4, 0, 4, 0);
            darkLabel74.Name = "darkLabel74";
            darkLabel74.Size = new Size(123, 15);
            darkLabel74.TabIndex = 14;
            darkLabel74.Text = "Lock  Raid Tool Cycles";
            // 
            // LockRaidToolCyclesNUD
            // 
            LockRaidToolCyclesNUD.BackColor = Color.FromArgb(56, 56, 56);
            LockRaidToolCyclesNUD.ForeColor = Color.FromArgb(230, 230, 230);
            LockRaidToolCyclesNUD.Location = new Point(251, 203);
            LockRaidToolCyclesNUD.Margin = new Padding(4, 3, 4, 3);
            LockRaidToolCyclesNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            LockRaidToolCyclesNUD.BorderStyle = BorderStyle.FixedSingle;
            LockRaidToolCyclesNUD.Name = "LockRaidToolCyclesNUD";
            LockRaidToolCyclesNUD.Size = new Size(83, 23);
            LockRaidToolCyclesNUD.TabIndex = 15;
            LockRaidToolCyclesNUD.TextAlign = HorizontalAlignment.Center;
            LockRaidToolCyclesNUD.ValueChanged += LockRaidToolCyclesNUD_ValueChanged;
            // 
            // darkLabel76
            // 
            darkLabel76.AutoSize = true;
            darkLabel76.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel76.Location = new Point(14, 175);
            darkLabel76.Margin = new Padding(4, 0, 4, 0);
            darkLabel76.Name = "darkLabel76";
            darkLabel76.Size = new Size(203, 15);
            darkLabel76.TabIndex = 12;
            darkLabel76.Text = "Lock On Tent Raid Tool Time Seconds";
            // 
            // LockOnTentRaidToolTimeSecondsNUD
            // 
            LockOnTentRaidToolTimeSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            LockOnTentRaidToolTimeSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            LockOnTentRaidToolTimeSecondsNUD.Location = new Point(251, 173);
            LockOnTentRaidToolTimeSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            LockOnTentRaidToolTimeSecondsNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            LockOnTentRaidToolTimeSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            LockOnTentRaidToolTimeSecondsNUD.Name = "LockOnTentRaidToolTimeSecondsNUD";
            LockOnTentRaidToolTimeSecondsNUD.Size = new Size(83, 23);
            LockOnTentRaidToolTimeSecondsNUD.TabIndex = 13;
            LockOnTentRaidToolTimeSecondsNUD.TextAlign = HorizontalAlignment.Center;
            LockOnTentRaidToolTimeSecondsNUD.ValueChanged += LockOnTentRaidToolTimeSecondsNUD_ValueChanged;
            // 
            // darkLabel77
            // 
            darkLabel77.AutoSize = true;
            darkLabel77.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel77.Location = new Point(14, 145);
            darkLabel77.Margin = new Padding(4, 0, 4, 0);
            darkLabel77.Name = "darkLabel77";
            darkLabel77.Size = new Size(212, 15);
            darkLabel77.TabIndex = 10;
            darkLabel77.Text = "Lock On Fence Raid Tool Time Seconds";
            // 
            // LockOnFenceRaidToolTimeSecondsNUD
            // 
            LockOnFenceRaidToolTimeSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            LockOnFenceRaidToolTimeSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            LockOnFenceRaidToolTimeSecondsNUD.Location = new Point(251, 143);
            LockOnFenceRaidToolTimeSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            LockOnFenceRaidToolTimeSecondsNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            LockOnFenceRaidToolTimeSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            LockOnFenceRaidToolTimeSecondsNUD.Name = "LockOnFenceRaidToolTimeSecondsNUD";
            LockOnFenceRaidToolTimeSecondsNUD.Size = new Size(83, 23);
            LockOnFenceRaidToolTimeSecondsNUD.TabIndex = 11;
            LockOnFenceRaidToolTimeSecondsNUD.TextAlign = HorizontalAlignment.Center;
            LockOnFenceRaidToolTimeSecondsNUD.ValueChanged += LockOnFenceRaidToolTimeSecondsNUD_ValueChanged;
            // 
            // darkLabel78
            // 
            darkLabel78.AutoSize = true;
            darkLabel78.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel78.Location = new Point(14, 115);
            darkLabel78.Margin = new Padding(4, 0, 4, 0);
            darkLabel78.Name = "darkLabel78";
            darkLabel78.Size = new Size(204, 15);
            darkLabel78.TabIndex = 8;
            darkLabel78.Text = "Lock On Wall Raid Tool Time Seconds";
            // 
            // LockOnWallRaidToolTimeSecondsNUD
            // 
            LockOnWallRaidToolTimeSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            LockOnWallRaidToolTimeSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            LockOnWallRaidToolTimeSecondsNUD.Location = new Point(251, 113);
            LockOnWallRaidToolTimeSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            LockOnWallRaidToolTimeSecondsNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            LockOnWallRaidToolTimeSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            LockOnWallRaidToolTimeSecondsNUD.Name = "LockOnWallRaidToolTimeSecondsNUD";
            LockOnWallRaidToolTimeSecondsNUD.Size = new Size(83, 23);
            LockOnWallRaidToolTimeSecondsNUD.TabIndex = 9;
            LockOnWallRaidToolTimeSecondsNUD.TextAlign = HorizontalAlignment.Center;
            LockOnWallRaidToolTimeSecondsNUD.ValueChanged += LockOnWallRaidToolTimeSecondsNUD_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(14, 85);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(145, 15);
            label1.TabIndex = 18;
            label1.Text = "Can Raid Locks On Fences";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(14, 55);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(136, 15);
            label2.TabIndex = 19;
            label2.Text = "Can Raid Locks On Tents";
            // 
            // ExpansionRaidSettingsLockControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox26);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionRaidSettingsLockControl";
            Size = new Size(531, 271);
            groupBox26.ResumeLayout(false);
            groupBox26.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)LockRaidToolDamagePercentNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)LockRaidToolCyclesNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)LockOnTentRaidToolTimeSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)LockOnFenceRaidToolTimeSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)LockOnWallRaidToolTimeSecondsNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox26;
        private Label label2;
        private Day2eEditor.DarkComboBox CanRaidLocksOnWallsCB;
        private Label label1;
        private Label darkLabel295;
        private Day2eEditor.DarkCheckBox CanRaidLocksOnTentsCB;
        private Label darkLabel72;
        private Day2eEditor.DarkCheckBox CanRaidLocksOnFencesCB;
        private Day2eEditor.DarkNumericUpDown LockRaidToolDamagePercentNUD;
        private Label darkLabel74;
        private Day2eEditor.DarkNumericUpDown LockRaidToolCyclesNUD;
        private Label darkLabel76;
        private Day2eEditor.DarkNumericUpDown LockOnTentRaidToolTimeSecondsNUD;
        private Label darkLabel77;
        private Day2eEditor.DarkNumericUpDown LockOnFenceRaidToolTimeSecondsNUD;
        private Label darkLabel78;
        private Day2eEditor.DarkNumericUpDown LockOnWallRaidToolTimeSecondsNUD;
    }
}
