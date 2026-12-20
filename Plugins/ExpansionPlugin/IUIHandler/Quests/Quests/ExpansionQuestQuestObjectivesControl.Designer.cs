namespace ExpansionPlugin
{
    partial class ExpansionQuestQuestObjectivesControl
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
            ObjIdCB = new Day2eEditor.DarkComboBox();
            label1 = new Label();
            ObjTypeCB = new Day2eEditor.DarkComboBox();
            darkLabel38 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ObjIdCB);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(ObjTypeCB);
            groupBox1.Controls.Add(darkLabel38);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(625, 99);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Objectives";
            // 
            // ObjIdCB
            // 
            ObjIdCB.BackColor = Color.FromArgb(56, 56, 56);
            ObjIdCB.ForeColor = Color.FromArgb(230, 230, 230);
            ObjIdCB.FormattingEnabled = true;
            ObjIdCB.Location = new Point(95, 64);
            ObjIdCB.Margin = new Padding(4, 3, 4, 3);
            ObjIdCB.Name = "ObjIdCB";
            ObjIdCB.Size = new Size(523, 23);
            ObjIdCB.TabIndex = 186;
            ObjIdCB.SelectedIndexChanged += ObjIdCB_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(15, 67);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 185;
            label1.Text = "Objective";
            // 
            // ObjTypeCB
            // 
            ObjTypeCB.BackColor = Color.FromArgb(56, 56, 56);
            ObjTypeCB.ForeColor = Color.FromArgb(230, 230, 230);
            ObjTypeCB.FormattingEnabled = true;
            ObjTypeCB.Location = new Point(95, 34);
            ObjTypeCB.Margin = new Padding(4, 3, 4, 3);
            ObjTypeCB.Name = "ObjTypeCB";
            ObjTypeCB.Size = new Size(523, 23);
            ObjTypeCB.TabIndex = 184;
            ObjTypeCB.SelectedIndexChanged += ObjTypeCB_SelectedIndexChanged;
            // 
            // darkLabel38
            // 
            darkLabel38.AutoSize = true;
            darkLabel38.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel38.Location = new Point(15, 37);
            darkLabel38.Margin = new Padding(4, 0, 4, 0);
            darkLabel38.Name = "darkLabel38";
            darkLabel38.Size = new Size(32, 15);
            darkLabel38.TabIndex = 174;
            darkLabel38.Text = "Type";
            // 
            // ExpansionQuestQuestObjectivesControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestQuestObjectivesControl";
            Size = new Size(640, 109);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Day2eEditor.DarkComboBox ObjIdCB;
        private Label label1;
        private Day2eEditor.DarkComboBox ObjTypeCB;
        private Label darkLabel38;
    }
}
