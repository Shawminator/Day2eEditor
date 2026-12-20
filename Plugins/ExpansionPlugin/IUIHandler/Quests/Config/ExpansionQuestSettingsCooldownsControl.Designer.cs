namespace ExpansionPlugin
{
    partial class ExpansionQuestSettingsCooldownsControl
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
            QuestCooldownTitleTB = new Day2eEditor.DarkTextBox();
            darkLabel1 = new Label();
            QuestCooldownTextTB = new Day2eEditor.DarkTextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(darkLabel2);
            groupBox1.Controls.Add(QuestCooldownTitleTB);
            groupBox1.Controls.Add(darkLabel1);
            groupBox1.Controls.Add(QuestCooldownTextTB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(483, 142);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cooldowns";
            // 
            // darkLabel2
            // 
            darkLabel2.AutoSize = true;
            darkLabel2.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel2.Location = new Point(15, 37);
            darkLabel2.Margin = new Padding(4, 0, 4, 0);
            darkLabel2.Name = "darkLabel2";
            darkLabel2.Size = new Size(122, 15);
            darkLabel2.TabIndex = 184;
            darkLabel2.Text = "Quest Cooldown Title";
            // 
            // QuestCooldownTitleTB
            // 
            QuestCooldownTitleTB.BackColor = Color.FromArgb(56, 56, 56);
            QuestCooldownTitleTB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestCooldownTitleTB.Location = new Point(183, 34);
            QuestCooldownTitleTB.Margin = new Padding(4, 3, 4, 3);
            QuestCooldownTitleTB.BorderStyle = BorderStyle.FixedSingle;
            QuestCooldownTitleTB.Name = "QuestCooldownTitleTB";
            QuestCooldownTitleTB.Size = new Size(285, 23);
            QuestCooldownTitleTB.TabIndex = 183;
            QuestCooldownTitleTB.TextChanged += QuestCooldownTitleTB_TextChanged;
            // 
            // darkLabel1
            // 
            darkLabel1.AutoSize = true;
            darkLabel1.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel1.Location = new Point(15, 67);
            darkLabel1.Margin = new Padding(4, 0, 4, 0);
            darkLabel1.Name = "darkLabel1";
            darkLabel1.Size = new Size(120, 15);
            darkLabel1.TabIndex = 185;
            darkLabel1.Text = "Quest Cooldown Text";
            // 
            // QuestCooldownTextTB
            // 
            QuestCooldownTextTB.BackColor = Color.FromArgb(56, 56, 56);
            QuestCooldownTextTB.ForeColor = Color.FromArgb(230, 230, 230);
            QuestCooldownTextTB.Location = new Point(183, 64);
            QuestCooldownTextTB.Margin = new Padding(4, 3, 4, 3);
            QuestCooldownTextTB.Multiline = true;
            QuestCooldownTextTB.BorderStyle = BorderStyle.FixedSingle;
            QuestCooldownTextTB.Name = "QuestCooldownTextTB";
            QuestCooldownTextTB.ScrollBars = ScrollBars.Vertical;
            QuestCooldownTextTB.Size = new Size(285, 65);
            QuestCooldownTextTB.TabIndex = 186;
            QuestCooldownTextTB.TextChanged += QuestCooldownTextTB_TextChanged;
            // 
            // ExpansionQuestSettingsCooldownsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestSettingsCooldownsControl";
            Size = new Size(483, 142);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label darkLabel2;
        private Day2eEditor.DarkTextBox QuestCooldownTitleTB;
        private Label darkLabel1;
        private Day2eEditor.DarkTextBox QuestCooldownTextTB;
    }
}
