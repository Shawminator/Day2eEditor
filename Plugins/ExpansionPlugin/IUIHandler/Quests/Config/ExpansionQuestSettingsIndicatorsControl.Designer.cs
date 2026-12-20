namespace ExpansionPlugin
{
    partial class ExpansionQuestSettingsIndicatorsControl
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
            groupBox65 = new Day2eEditor.DarkGroupBox();
            label2 = new Label();
            label1 = new Label();
            UseQuestNPCIndicatorsCB = new Day2eEditor.DarkCheckBox();
            CreateQuestNPCMarkersCB = new Day2eEditor.DarkCheckBox();
            groupBox65.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox65
            // 
            groupBox65.Controls.Add(label2);
            groupBox65.Controls.Add(label1);
            groupBox65.Controls.Add(UseQuestNPCIndicatorsCB);
            groupBox65.Controls.Add(CreateQuestNPCMarkersCB);
            groupBox65.Location = new Point(0, 0);
            groupBox65.Margin = new Padding(4, 3, 4, 3);
            groupBox65.Name = "groupBox65";
            groupBox65.Padding = new Padding(4, 3, 4, 3);
            groupBox65.Size = new Size(213, 98);
            groupBox65.TabIndex = 18;
            groupBox65.TabStop = false;
            groupBox65.Text = "UI & Markers";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(16, 37);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(147, 15);
            label2.TabIndex = 13;
            label2.Text = "Create Quest NPC Markers";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(16, 67);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(142, 15);
            label1.TabIndex = 12;
            label1.Text = "Use Quest NPC Indicators";
            // 
            // UseQuestNPCIndicatorsCB
            // 
            UseQuestNPCIndicatorsCB.AutoSize = true;
            UseQuestNPCIndicatorsCB.ForeColor = Color.FromArgb(230, 230, 230);
            UseQuestNPCIndicatorsCB.Location = new Point(184, 68);
            UseQuestNPCIndicatorsCB.Margin = new Padding(4, 3, 4, 3);
            UseQuestNPCIndicatorsCB.Name = "UseQuestNPCIndicatorsCB";
            UseQuestNPCIndicatorsCB.Size = new Size(15, 14);
            UseQuestNPCIndicatorsCB.TabIndex = 1;
            UseQuestNPCIndicatorsCB.TextAlign = ContentAlignment.MiddleRight;
            UseQuestNPCIndicatorsCB.CheckedChanged += UseQuestNPCIndicatorsCB_CheckedChanged;
            // 
            // CreateQuestNPCMarkersCB
            // 
            CreateQuestNPCMarkersCB.AutoSize = true;
            CreateQuestNPCMarkersCB.ForeColor = Color.FromArgb(230, 230, 230);
            CreateQuestNPCMarkersCB.Location = new Point(184, 38);
            CreateQuestNPCMarkersCB.Margin = new Padding(4, 3, 4, 3);
            CreateQuestNPCMarkersCB.Name = "CreateQuestNPCMarkersCB";
            CreateQuestNPCMarkersCB.Size = new Size(15, 14);
            CreateQuestNPCMarkersCB.TabIndex = 0;
            CreateQuestNPCMarkersCB.TextAlign = ContentAlignment.MiddleRight;
            CreateQuestNPCMarkersCB.CheckedChanged += CreateQuestNPCMarkersCB_CheckedChanged;
            // 
            // ExpansionQuestSettingsIndicatorsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox65);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestSettingsIndicatorsControl";
            Size = new Size(213, 98);
            groupBox65.ResumeLayout(false);
            groupBox65.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox65;
        private Label label2;
        private Label label1;
        private Day2eEditor.DarkCheckBox UseQuestNPCIndicatorsCB;
        private Day2eEditor.DarkCheckBox CreateQuestNPCMarkersCB;
    }
}
