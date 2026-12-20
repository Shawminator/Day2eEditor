namespace ExpansionPlugin
{
    partial class ExpansionQuestSettingsAchievementsControl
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
            darkLabel2 = new Label();
            AchievementCompletedTitleTB = new Day2eEditor.DarkTextBox();
            darkLabel1 = new Label();
            AchievementCompletedTextTB = new Day2eEditor.DarkTextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(darkLabel2);
            groupBox1.Controls.Add(AchievementCompletedTitleTB);
            groupBox1.Controls.Add(darkLabel1);
            groupBox1.Controls.Add(AchievementCompletedTextTB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(483, 142);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Achievements";
            // 
            // darkLabel2
            // 
            darkLabel2.AutoSize = true;
            darkLabel2.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel2.Location = new Point(15, 37);
            darkLabel2.Margin = new Padding(4, 0, 4, 0);
            darkLabel2.Name = "darkLabel2";
            darkLabel2.Size = new Size(165, 15);
            darkLabel2.TabIndex = 184;
            darkLabel2.Text = "Achievement Completed Title";
            // 
            // AchievementCompletedTitleTB
            // 
            AchievementCompletedTitleTB.BackColor = Color.FromArgb(56, 56, 56);
            AchievementCompletedTitleTB.ForeColor = Color.FromArgb(230, 230, 230);
            AchievementCompletedTitleTB.Location = new Point(183, 34);
            AchievementCompletedTitleTB.Margin = new Padding(4, 3, 4, 3);
            AchievementCompletedTitleTB.BorderStyle = BorderStyle.FixedSingle;
            AchievementCompletedTitleTB.Name = "AchievementCompletedTitleTB";
            AchievementCompletedTitleTB.Size = new Size(285, 23);
            AchievementCompletedTitleTB.TabIndex = 183;
            AchievementCompletedTitleTB.TextChanged += AchievementCompletedTitleTB_TextChanged;
            // 
            // darkLabel1
            // 
            darkLabel1.AutoSize = true;
            darkLabel1.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel1.Location = new Point(15, 67);
            darkLabel1.Margin = new Padding(4, 0, 4, 0);
            darkLabel1.Name = "darkLabel1";
            darkLabel1.Size = new Size(163, 15);
            darkLabel1.TabIndex = 185;
            darkLabel1.Text = "Achievement Completed Text";
            // 
            // AchievementCompletedTextTB
            // 
            AchievementCompletedTextTB.BackColor = Color.FromArgb(56, 56, 56);
            AchievementCompletedTextTB.ForeColor = Color.FromArgb(230, 230, 230);
            AchievementCompletedTextTB.Location = new Point(183, 64);
            AchievementCompletedTextTB.Margin = new Padding(4, 3, 4, 3);
            AchievementCompletedTextTB.Multiline = true;
            AchievementCompletedTextTB.BorderStyle = BorderStyle.FixedSingle;
            AchievementCompletedTextTB.Name = "AchievementCompletedTextTB";
            AchievementCompletedTextTB.ScrollBars = ScrollBars.Vertical;
            AchievementCompletedTextTB.Size = new Size(285, 65);
            AchievementCompletedTextTB.TabIndex = 186;
            AchievementCompletedTextTB.TextChanged += AchievementCompletedTextTB_TextChanged;
            // 
            // ExpansionQuestSettingsAchievementsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestSettingsAchievementsControl";
            Size = new Size(483, 142);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label darkLabel2;
        private Day2eEditor.DarkTextBox AchievementCompletedTitleTB;
        private Label darkLabel1;
        private Day2eEditor.DarkTextBox AchievementCompletedTextTB;
    }
}
