namespace ExpansionPlugin
{
    partial class ExpansionQuestQuestRewardsControl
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
            groupBox1 = new Day2eEditor.DarkGroupBox();
            QuestRandomRewardAmountNUD = new Day2eEditor.DarkNumericUpDown();
            darkLabel155 = new Label();
            QuestRandomRewardCB = new Day2eEditor.DarkCheckBox();
            darkLabel154 = new Label();
            QuestNeedToSelectRewardCB = new Day2eEditor.DarkCheckBox();
            darkLabel38 = new Label();
            QuestRewardsForGroupOwnerOnlyCB = new Day2eEditor.DarkCheckBox();
            darkLabel39 = new Label();
            QuestRewardBehavorCB = new Day2eEditor.DarkComboBox();
            darkLabel56 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)QuestRandomRewardAmountNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(QuestRewardBehavorCB);
            groupBox1.Controls.Add(darkLabel56);
            groupBox1.Controls.Add(QuestRandomRewardAmountNUD);
            groupBox1.Controls.Add(darkLabel155);
            groupBox1.Controls.Add(QuestRandomRewardCB);
            groupBox1.Controls.Add(darkLabel154);
            groupBox1.Controls.Add(QuestNeedToSelectRewardCB);
            groupBox1.Controls.Add(darkLabel38);
            groupBox1.Controls.Add(QuestRewardsForGroupOwnerOnlyCB);
            groupBox1.Controls.Add(darkLabel39);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(516, 175);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Rewards";
            // 
            // QuestRandomRewardAmountNUD
            // 
            QuestRandomRewardAmountNUD.BackColor = Color.FromArgb(56, 56, 56);
            QuestRandomRewardAmountNUD.ForeColor = Color.FromArgb(230, 230, 230);
            QuestRandomRewardAmountNUD.Location = new Point(216, 113);
            QuestRandomRewardAmountNUD.Margin = new Padding(4, 3, 4, 3);
            QuestRandomRewardAmountNUD.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            QuestRandomRewardAmountNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            QuestRandomRewardAmountNUD.BorderStyle = BorderStyle.FixedSingle;
            QuestRandomRewardAmountNUD.Name = "QuestRandomRewardAmountNUD";
            QuestRandomRewardAmountNUD.Size = new Size(140, 23);
            QuestRandomRewardAmountNUD.TabIndex = 179;
            QuestRandomRewardAmountNUD.TextAlign = HorizontalAlignment.Center;
            QuestRandomRewardAmountNUD.Value = new decimal(new int[] { 1, 0, 0, int.MinValue });
            QuestRandomRewardAmountNUD.ValueChanged += QuestRandomRewardAmountNUD_ValueChanged;
            // 
            // darkLabel155
            // 
            darkLabel155.AutoSize = true;
            darkLabel155.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel155.Location = new Point(15, 115);
            darkLabel155.Margin = new Padding(4, 0, 4, 0);
            darkLabel155.Name = "darkLabel155";
            darkLabel155.Size = new Size(141, 15);
            darkLabel155.TabIndex = 178;
            darkLabel155.Text = "Random Reward Amount";
            // 
            // QuestRandomRewardCB
            // 
            QuestRandomRewardCB.AutoSize = true;
            QuestRandomRewardCB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestRandomRewardCB.Location = new Point(216, 86);
            QuestRandomRewardCB.Margin = new Padding(4, 3, 4, 3);
            QuestRandomRewardCB.Name = "QuestRandomRewardCB";
            QuestRandomRewardCB.Size = new Size(15, 14);
            QuestRandomRewardCB.TabIndex = 176;
            QuestRandomRewardCB.CheckedChanged += QuestRandomRewardCB_CheckedChanged;
            // 
            // darkLabel154
            // 
            darkLabel154.AutoSize = true;
            darkLabel154.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel154.Location = new Point(15, 85);
            darkLabel154.Margin = new Padding(4, 0, 4, 0);
            darkLabel154.Name = "darkLabel154";
            darkLabel154.Size = new Size(94, 15);
            darkLabel154.TabIndex = 177;
            darkLabel154.Text = "Random Reward";
            // 
            // QuestNeedToSelectRewardCB
            // 
            QuestNeedToSelectRewardCB.AutoSize = true;
            QuestNeedToSelectRewardCB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestNeedToSelectRewardCB.Location = new Point(216, 26);
            QuestNeedToSelectRewardCB.Margin = new Padding(4, 3, 4, 3);
            QuestNeedToSelectRewardCB.Name = "QuestNeedToSelectRewardCB";
            QuestNeedToSelectRewardCB.Size = new Size(15, 14);
            QuestNeedToSelectRewardCB.TabIndex = 172;
            QuestNeedToSelectRewardCB.CheckedChanged += QuestNeedToSelectRewardCB_CheckedChanged;
            // 
            // darkLabel38
            // 
            darkLabel38.AutoSize = true;
            darkLabel38.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel38.Location = new Point(15, 25);
            darkLabel38.Margin = new Padding(4, 0, 4, 0);
            darkLabel38.Name = "darkLabel38";
            darkLabel38.Size = new Size(127, 15);
            darkLabel38.TabIndex = 174;
            darkLabel38.Text = "Need To Select Reward";
            // 
            // QuestRewardsForGroupOwnerOnlyCB
            // 
            QuestRewardsForGroupOwnerOnlyCB.AutoSize = true;
            QuestRewardsForGroupOwnerOnlyCB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestRewardsForGroupOwnerOnlyCB.Location = new Point(216, 56);
            QuestRewardsForGroupOwnerOnlyCB.Margin = new Padding(4, 3, 4, 3);
            QuestRewardsForGroupOwnerOnlyCB.Name = "QuestRewardsForGroupOwnerOnlyCB";
            QuestRewardsForGroupOwnerOnlyCB.Size = new Size(15, 14);
            QuestRewardsForGroupOwnerOnlyCB.TabIndex = 173;
            QuestRewardsForGroupOwnerOnlyCB.CheckedChanged += QuestRewardsForGroupOwnerOnlyCB_CheckedChanged;
            // 
            // darkLabel39
            // 
            darkLabel39.AutoSize = true;
            darkLabel39.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel39.Location = new Point(15, 55);
            darkLabel39.Margin = new Padding(4, 0, 4, 0);
            darkLabel39.Name = "darkLabel39";
            darkLabel39.Size = new Size(173, 15);
            darkLabel39.TabIndex = 175;
            darkLabel39.Text = "Rewards For Group Owner Only";
            // 
            // QuestRewardBehavorCB
            // 
            QuestRewardBehavorCB.BackColor = Color.FromArgb(56, 56, 56);
            QuestRewardBehavorCB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestRewardBehavorCB.FormattingEnabled = true;
            QuestRewardBehavorCB.Location = new Point(216, 142);
            QuestRewardBehavorCB.Margin = new Padding(4, 3, 4, 3);
            QuestRewardBehavorCB.Name = "QuestRewardBehavorCB";
            QuestRewardBehavorCB.Size = new Size(289, 23);
            QuestRewardBehavorCB.TabIndex = 180;
            QuestRewardBehavorCB.SelectedIndexChanged += QuestRewardBehavorCB_SelectedIndexChanged;
            // 
            // darkLabel56
            // 
            darkLabel56.AutoSize = true;
            darkLabel56.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel56.Location = new Point(15, 145);
            darkLabel56.Margin = new Padding(4, 0, 4, 0);
            darkLabel56.Name = "darkLabel56";
            darkLabel56.Size = new Size(95, 15);
            darkLabel56.TabIndex = 181;
            darkLabel56.Text = "Reward Behavior";
            // 
            // ExpansionQuestQuestRewardsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestQuestRewardsControl";
            Size = new Size(516, 175);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)QuestRandomRewardAmountNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Day2eEditor.DarkCheckBox QuestNeedToSelectRewardCB;
        private Label darkLabel38;
        private Day2eEditor.DarkCheckBox QuestRewardsForGroupOwnerOnlyCB;
        private Label darkLabel39;
        private Day2eEditor.DarkCheckBox QuestRandomRewardCB;
        private Label darkLabel154;
        private Day2eEditor.DarkNumericUpDown QuestRandomRewardAmountNUD;
        private Label darkLabel155;
        private Day2eEditor.DarkComboBox QuestRewardBehavorCB;
        private Label darkLabel56;
    }
}
