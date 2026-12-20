namespace ExpansionPlugin
{
    partial class ExpansionSpawnLocationControl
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
            label1 = new Label();
            label2 = new Label();
            NameTB = new Day2eEditor.DarkTextBox();
            UseCooldownCB = new Day2eEditor.DarkCheckBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(NameTB);
            groupBox1.Controls.Add(UseCooldownCB);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(405, 95);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Spawn Location";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 37);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 67);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 1;
            label2.Text = "Use Cooldown";
            // 
            // NameTB
            // 
            NameTB.BackColor = Color.FromArgb(56, 56, 56);
            NameTB.ForeColor = Color.FromArgb(230, 230, 230);
            NameTB.Location = new Point(118, 34);
            NameTB.Margin = new Padding(4, 3, 4, 3);
            NameTB.BorderStyle = BorderStyle.FixedSingle;
            NameTB.Name = "NameTB";
            NameTB.Size = new Size(280, 23);
            NameTB.TabIndex = 21;
            NameTB.TextChanged += NameTB_TextChanged;
            // 
            // UseCooldownCB
            // 
            UseCooldownCB.AutoSize = true;
            UseCooldownCB.Location = new Point(118, 68);
            UseCooldownCB.Margin = new Padding(4, 3, 4, 3);
            UseCooldownCB.Name = "UseCooldownCB";
            UseCooldownCB.Size = new Size(15, 14);
            UseCooldownCB.TabIndex = 20;
            UseCooldownCB.Tag = "CreateDeathMarker";
            UseCooldownCB.CheckedChanged += UseCooldownCB_CheckedChanged;
            // 
            // ExpansionSpawnLocationControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionSpawnLocationControl";
            Size = new Size(405, 95);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Day2eEditor.DarkTextBox NameTB;
        private Day2eEditor.DarkCheckBox UseCooldownCB;
    }
}
