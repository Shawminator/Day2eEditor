namespace EconomyPlugin
{
    partial class SpawnabletypesTagsControl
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
            SpawnabletypestagGB = new Day2eEditor.DarkGroupBox();
            textBox2 = new Day2eEditor.DarkTextBox();
            groupBox24 = new Day2eEditor.DarkGroupBox();
            comboBox5 = new Day2eEditor.DarkComboBox();
            darkButton29 = new Button();
            SpawnabletypestagGB.SuspendLayout();
            groupBox24.SuspendLayout();
            SuspendLayout();
            // 
            // SpawnabletypestagGB
            // 
            SpawnabletypestagGB.Controls.Add(textBox2);
            SpawnabletypestagGB.Controls.Add(groupBox24);
            SpawnabletypestagGB.Location = new Point(0, 0);
            SpawnabletypestagGB.Margin = new Padding(4, 3, 4, 3);
            SpawnabletypestagGB.Name = "SpawnabletypestagGB";
            SpawnabletypestagGB.Padding = new Padding(4, 3, 4, 3);
            SpawnabletypestagGB.Size = new Size(282, 202);
            SpawnabletypestagGB.TabIndex = 65;
            SpawnabletypestagGB.TabStop = false;
            SpawnabletypestagGB.Text = "Tags";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(56, 56, 56);
            textBox2.ForeColor = Color.FromArgb(230, 230, 230);
            textBox2.Location = new Point(10, 34);
            textBox2.Margin = new Padding(4, 3, 4, 3);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(254, 23);
            textBox2.TabIndex = 8;
            // 
            // groupBox24
            // 
            groupBox24.Controls.Add(comboBox5);
            groupBox24.Controls.Add(darkButton29);
            groupBox24.Location = new Point(10, 64);
            groupBox24.Margin = new Padding(4, 3, 4, 3);
            groupBox24.Name = "groupBox24";
            groupBox24.Padding = new Padding(4, 3, 4, 3);
            groupBox24.Size = new Size(254, 127);
            groupBox24.TabIndex = 7;
            groupBox24.TabStop = false;
            groupBox24.Text = "Change Tag";
            // 
            // comboBox5
            // 
            comboBox5.BackColor = Color.FromArgb(56, 56, 56);
            comboBox5.ForeColor = Color.FromArgb(230, 230, 230);
            comboBox5.FormattingEnabled = true;
            comboBox5.Location = new Point(12, 41);
            comboBox5.Margin = new Padding(4, 3, 4, 3);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(235, 23);
            comboBox5.TabIndex = 1;
            // 
            // darkButton29
            // 
            darkButton29.FlatStyle = FlatStyle.Flat;
            darkButton29.Location = new Point(9, 72);
            darkButton29.Margin = new Padding(4, 3, 4, 3);
            darkButton29.BackColor = Color.FromArgb(56, 56, 56);
            darkButton29.FlatAppearance.BorderSize = 0;
            darkButton29.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton29.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton29.UseVisualStyleBackColor = false;
            darkButton29.Name = "darkButton29";
            darkButton29.Size = new Size(238, 31);
            darkButton29.TabIndex = 5;
            darkButton29.Text = "Change Tag";
            darkButton29.Click += darkButton29_Click;
            // 
            // SpawnabletypesTagsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(SpawnabletypestagGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "SpawnabletypesTagsControl";
            Size = new Size(291, 213);
            SpawnabletypestagGB.ResumeLayout(false);
            SpawnabletypestagGB.PerformLayout();
            groupBox24.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox SpawnabletypestagGB;
        private Day2eEditor.DarkTextBox textBox2;
        private Day2eEditor.DarkGroupBox groupBox24;
        private Day2eEditor.DarkComboBox comboBox5;
        private Button darkButton29;
    }
}
