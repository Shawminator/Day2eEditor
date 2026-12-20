namespace ExpansionPlugin
{
    partial class ExpansionMissionEventBaseControl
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
            ContaminatedAreaGB = new Day2eEditor.DarkGroupBox();
            RewardTB = new Day2eEditor.DarkTextBox();
            ObjectiveNUD = new Day2eEditor.DarkNumericUpDown();
            DifficultyNUD = new Day2eEditor.DarkNumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            darkLabel181 = new Label();
            darkLabel182 = new Label();
            darkLabel178 = new Label();
            MissionNameTB = new Day2eEditor.DarkTextBox();
            EnabledCB = new Day2eEditor.DarkCheckBox();
            WeightNUD = new Day2eEditor.DarkNumericUpDown();
            MissionMaxTimeNUD = new Day2eEditor.DarkNumericUpDown();
            ContaminatedAreaGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ObjectiveNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DifficultyNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)WeightNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MissionMaxTimeNUD).BeginInit();
            SuspendLayout();
            // 
            // ContaminatedAreaGB
            // 
            ContaminatedAreaGB.Controls.Add(RewardTB);
            ContaminatedAreaGB.Controls.Add(ObjectiveNUD);
            ContaminatedAreaGB.Controls.Add(DifficultyNUD);
            ContaminatedAreaGB.Controls.Add(label4);
            ContaminatedAreaGB.Controls.Add(label3);
            ContaminatedAreaGB.Controls.Add(label2);
            ContaminatedAreaGB.Controls.Add(label1);
            ContaminatedAreaGB.Controls.Add(darkLabel181);
            ContaminatedAreaGB.Controls.Add(darkLabel182);
            ContaminatedAreaGB.Controls.Add(darkLabel178);
            ContaminatedAreaGB.Controls.Add(MissionNameTB);
            ContaminatedAreaGB.Controls.Add(EnabledCB);
            ContaminatedAreaGB.Controls.Add(WeightNUD);
            ContaminatedAreaGB.Controls.Add(MissionMaxTimeNUD);
            ContaminatedAreaGB.Location = new Point(0, 0);
            ContaminatedAreaGB.Margin = new Padding(4, 3, 4, 3);
            ContaminatedAreaGB.Name = "ContaminatedAreaGB";
            ContaminatedAreaGB.Padding = new Padding(4, 3, 4, 3);
            ContaminatedAreaGB.Size = new Size(612, 252);
            ContaminatedAreaGB.TabIndex = 4;
            ContaminatedAreaGB.TabStop = false;
            ContaminatedAreaGB.Text = "Mission General";
            // 
            // RewardTB
            // 
            RewardTB.BackColor = Color.FromArgb(56, 56, 56);
            RewardTB.Enabled = false;
            RewardTB.ForeColor = Color.FromArgb(230, 230, 230);
            RewardTB.Location = new Point(184, 214);
            RewardTB.Margin = new Padding(4, 3, 4, 3);
            RewardTB.BorderStyle = BorderStyle.FixedSingle;
            RewardTB.Name = "RewardTB";
            RewardTB.Size = new Size(257, 23);
            RewardTB.TabIndex = 15;
            RewardTB.TextChanged += RewardTB_TextChanged;
            // 
            // ObjectiveNUD
            // 
            ObjectiveNUD.BackColor = Color.FromArgb(56, 56, 56);
            ObjectiveNUD.Enabled = false;
            ObjectiveNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectiveNUD.Location = new Point(184, 184);
            ObjectiveNUD.Margin = new Padding(4, 3, 4, 3);
            ObjectiveNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            ObjectiveNUD.BorderStyle = BorderStyle.None;
            ObjectiveNUD.TextAlign = HorizontalAlignment.Right;
            ObjectiveNUD.Name = "ObjectiveNUD";
            ObjectiveNUD.Size = new Size(151, 23);
            ObjectiveNUD.TabIndex = 14;
            ObjectiveNUD.Tag = "MissionMaxTime";
            ObjectiveNUD.ValueChanged += ObjectiveNUD_ValueChanged;
            // 
            // DifficultyNUD
            // 
            DifficultyNUD.BackColor = Color.FromArgb(56, 56, 56);
            DifficultyNUD.Enabled = false;
            DifficultyNUD.ForeColor = Color.FromArgb(230, 230, 230);
            DifficultyNUD.Location = new Point(184, 155);
            DifficultyNUD.Margin = new Padding(4, 3, 4, 3);
            DifficultyNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            DifficultyNUD.BorderStyle = BorderStyle.None;
            DifficultyNUD.TextAlign = HorizontalAlignment.Right;
            DifficultyNUD.Name = "DifficultyNUD";
            DifficultyNUD.Size = new Size(151, 23);
            DifficultyNUD.TabIndex = 13;
            DifficultyNUD.Tag = "MissionMaxTime";
            DifficultyNUD.ValueChanged += DifficultyNUD_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(230, 230, 230);
            label4.Location = new Point(15, 157);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 12;
            label4.Text = "Difficulty";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(15, 187);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 11;
            label3.Text = "Objective";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(15, 217);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 10;
            label2.Text = "Reward";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(15, 127);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 9;
            label1.Text = "Mission Name";
            // 
            // darkLabel181
            // 
            darkLabel181.AutoSize = true;
            darkLabel181.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel181.Location = new Point(15, 67);
            darkLabel181.Margin = new Padding(4, 0, 4, 0);
            darkLabel181.Name = "darkLabel181";
            darkLabel181.Size = new Size(45, 15);
            darkLabel181.TabIndex = 7;
            darkLabel181.Tag = "";
            darkLabel181.Text = "Weight";
            // 
            // darkLabel182
            // 
            darkLabel182.AutoSize = true;
            darkLabel182.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel182.Location = new Point(15, 97);
            darkLabel182.Margin = new Padding(4, 0, 4, 0);
            darkLabel182.Name = "darkLabel182";
            darkLabel182.Size = new Size(149, 15);
            darkLabel182.TabIndex = 5;
            darkLabel182.Text = "Mission Max Time (  Mins )";
            // 
            // darkLabel178
            // 
            darkLabel178.AutoSize = true;
            darkLabel178.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel178.Location = new Point(15, 37);
            darkLabel178.Margin = new Padding(4, 0, 4, 0);
            darkLabel178.Name = "darkLabel178";
            darkLabel178.Size = new Size(60, 15);
            darkLabel178.TabIndex = 2;
            darkLabel178.Text = "Is Enabled";
            // 
            // MissionNameTB
            // 
            MissionNameTB.BackColor = Color.FromArgb(56, 56, 56);
            MissionNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            MissionNameTB.Location = new Point(184, 124);
            MissionNameTB.Margin = new Padding(4, 3, 4, 3);
            MissionNameTB.BorderStyle = BorderStyle.FixedSingle;
            MissionNameTB.Name = "MissionNameTB";
            MissionNameTB.Size = new Size(416, 23);
            MissionNameTB.TabIndex = 3;
            MissionNameTB.TextChanged += MissionNameTB_TextChanged;
            // 
            // EnabledCB
            // 
            EnabledCB.AutoSize = true;
            EnabledCB.ForeColor = Color.FromArgb(230, 230, 230);
            EnabledCB.Location = new Point(185, 36);
            EnabledCB.Margin = new Padding(4, 3, 4, 3);
            EnabledCB.Name = "EnabledCB";
            EnabledCB.Size = new Size(15, 14);
            EnabledCB.TabIndex = 4;
            EnabledCB.Tag = "Enabled";
            EnabledCB.TextAlign = ContentAlignment.MiddleRight;
            EnabledCB.CheckedChanged += EnabledCB_CheckedChanged;
            // 
            // WeightNUD
            // 
            WeightNUD.BackColor = Color.FromArgb(56, 56, 56);
            WeightNUD.DecimalPlaces = 1;
            WeightNUD.ForeColor = Color.FromArgb(230, 230, 230);
            WeightNUD.Location = new Point(184, 59);
            WeightNUD.Margin = new Padding(4, 3, 4, 3);
            WeightNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            WeightNUD.BorderStyle = BorderStyle.None;
            WeightNUD.TextAlign = HorizontalAlignment.Right;
            WeightNUD.Name = "WeightNUD";
            WeightNUD.Size = new Size(118, 23);
            WeightNUD.TabIndex = 7;
            WeightNUD.Tag = "Weight";
            WeightNUD.ValueChanged += WeightNUD_ValueChanged;
            // 
            // MissionMaxTimeNUD
            // 
            MissionMaxTimeNUD.BackColor = Color.FromArgb(56, 56, 56);
            MissionMaxTimeNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MissionMaxTimeNUD.Location = new Point(184, 95);
            MissionMaxTimeNUD.Margin = new Padding(4, 3, 4, 3);
            MissionMaxTimeNUD.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            MissionMaxTimeNUD.BorderStyle = BorderStyle.None;
            MissionMaxTimeNUD.TextAlign = HorizontalAlignment.Right;
            MissionMaxTimeNUD.Name = "MissionMaxTimeNUD";
            MissionMaxTimeNUD.Size = new Size(118, 23);
            MissionMaxTimeNUD.TabIndex = 9;
            MissionMaxTimeNUD.Tag = "MissionMaxTime";
            MissionMaxTimeNUD.ValueChanged += MissionMaxTimeNUD_ValueChanged;
            // 
            // ExpansionMissionEventBaseControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(ContaminatedAreaGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionMissionEventBaseControl";
            Size = new Size(612, 252);
            ContaminatedAreaGB.ResumeLayout(false);
            ContaminatedAreaGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ObjectiveNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)DifficultyNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)WeightNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MissionMaxTimeNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox ContaminatedAreaGB;
        private Day2eEditor.DarkTextBox RewardTB;
        private Day2eEditor.DarkNumericUpDown ObjectiveNUD;
        private Day2eEditor.DarkNumericUpDown DifficultyNUD;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label darkLabel181;
        private Label darkLabel182;
        private Label darkLabel178;
        private Day2eEditor.DarkTextBox MissionNameTB;
        private Day2eEditor.DarkCheckBox EnabledCB;
        private Day2eEditor.DarkNumericUpDown WeightNUD;
        private Day2eEditor.DarkNumericUpDown MissionMaxTimeNUD;
    }
}
