namespace ExpansionPlugin
{
    partial class ExpansionTraderMapsSpecialNameLoadoutControl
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
            darkLabel141 = new Label();
            StaticPatrolLoadoutsCB = new Day2eEditor.DarkComboBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(StaticPatrolLoadoutsCB);
            groupBox1.Controls.Add(darkLabel141);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(556, 67);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Special";
            // 
            // darkLabel141
            // 
            darkLabel141.AutoSize = true;
            darkLabel141.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel141.Location = new Point(14, 37);
            darkLabel141.Margin = new Padding(4, 0, 4, 0);
            darkLabel141.Name = "darkLabel141";
            darkLabel141.Size = new Size(51, 15);
            darkLabel141.TabIndex = 195;
            darkLabel141.Text = "Loadout";
            // 
            // StaticPatrolLoadoutsCB
            // 
            StaticPatrolLoadoutsCB.BackColor = Color.FromArgb(56, 56, 56);
            StaticPatrolLoadoutsCB.ForeColor = Color.FromArgb(230, 230, 230);
            StaticPatrolLoadoutsCB.FormattingEnabled = true;
            StaticPatrolLoadoutsCB.Location = new Point(113, 34);
            StaticPatrolLoadoutsCB.Margin = new Padding(4, 3, 4, 3);
            StaticPatrolLoadoutsCB.Name = "StaticPatrolLoadoutsCB";
            StaticPatrolLoadoutsCB.Size = new Size(430, 23);
            StaticPatrolLoadoutsCB.TabIndex = 312;
            StaticPatrolLoadoutsCB.SelectedIndexChanged += StaticPatrolLoadoutsCB_SelectedIndexChanged;
            // 
            // ExpansionTraderMapsSpecialNameLoadoutControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionTraderMapsSpecialNameLoadoutControl";
            Size = new Size(556, 67);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label darkLabel141;
        private Day2eEditor.DarkComboBox StaticPatrolLoadoutsCB;
    }
}
