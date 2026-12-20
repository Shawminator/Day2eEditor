namespace EconomyPlugin
{
    partial class eventgroupsspawnpositionControl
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
            EventspawnPositionGB = new Day2eEditor.DarkGroupBox();
            GroupCB = new Day2eEditor.DarkComboBox();
            checkBox1 = new Day2eEditor.DarkCheckBox();
            checkBox51 = new Day2eEditor.DarkCheckBox();
            checkBox50 = new Day2eEditor.DarkCheckBox();
            EventSpawnPosXNUD = new Day2eEditor.DarkNumericUpDown();
            label116 = new Label();
            EventSpawnPosYNUD = new Day2eEditor.DarkNumericUpDown();
            EventSpawnPosZNUD = new Day2eEditor.DarkNumericUpDown();
            label118 = new Label();
            EventSpawnPosANUD = new Day2eEditor.DarkNumericUpDown();
            EventspawnPositionGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosYNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosZNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosANUD).BeginInit();
            SuspendLayout();
            // 
            // EventspawnPositionGB
            // 
            EventspawnPositionGB.Controls.Add(GroupCB);
            EventspawnPositionGB.Controls.Add(checkBox1);
            EventspawnPositionGB.Controls.Add(checkBox51);
            EventspawnPositionGB.Controls.Add(checkBox50);
            EventspawnPositionGB.Controls.Add(EventSpawnPosXNUD);
            EventspawnPositionGB.Controls.Add(label116);
            EventspawnPositionGB.Controls.Add(EventSpawnPosYNUD);
            EventspawnPositionGB.Controls.Add(EventSpawnPosZNUD);
            EventspawnPositionGB.Controls.Add(label118);
            EventspawnPositionGB.Controls.Add(EventSpawnPosANUD);
            EventspawnPositionGB.Location = new Point(0, 0);
            EventspawnPositionGB.Margin = new Padding(4, 3, 4, 3);
            EventspawnPositionGB.Name = "EventspawnPositionGB";
            EventspawnPositionGB.Padding = new Padding(4, 3, 4, 3);
            EventspawnPositionGB.Size = new Size(417, 144);
            EventspawnPositionGB.TabIndex = 5;
            EventspawnPositionGB.TabStop = false;
            EventspawnPositionGB.Text = "Position";
            // 
            // GroupCB
            // 
            GroupCB.BackColor = Color.FromArgb(56, 56, 56);
            GroupCB.ForeColor = Color.FromArgb(230, 230, 230);
            GroupCB.FormattingEnabled = true;
            GroupCB.Location = new Point(98, 111);
            GroupCB.Name = "GroupCB";
            GroupCB.Size = new Size(312, 23);
            GroupCB.TabIndex = 9;
            GroupCB.SelectedIndexChanged += GroupCB_SelectedIndexChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(10, 113);
            checkBox1.Margin = new Padding(4, 3, 4, 3);
            checkBox1.Name = "checkBox1";
            checkBox1.RightToLeft = RightToLeft.Yes;
            checkBox1.Size = new Size(81, 19);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Use Group";
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // checkBox51
            // 
            checkBox51.AutoSize = true;
            checkBox51.Location = new Point(31, 83);
            checkBox51.Margin = new Padding(4, 3, 4, 3);
            checkBox51.Name = "checkBox51";
            checkBox51.RightToLeft = RightToLeft.Yes;
            checkBox51.Size = new Size(59, 19);
            checkBox51.TabIndex = 6;
            checkBox51.Text = "Use A ";
            checkBox51.CheckedChanged += checkBox51_CheckedChanged;
            // 
            // checkBox50
            // 
            checkBox50.AutoSize = true;
            checkBox50.Location = new Point(35, 53);
            checkBox50.Margin = new Padding(4, 3, 4, 3);
            checkBox50.Name = "checkBox50";
            checkBox50.RightToLeft = RightToLeft.Yes;
            checkBox50.Size = new Size(55, 19);
            checkBox50.TabIndex = 4;
            checkBox50.Text = "Use Y";
            checkBox50.CheckedChanged += checkBox50_CheckedChanged;
            // 
            // EventSpawnPosXNUD
            // 
            EventSpawnPosXNUD.BackColor = Color.FromArgb(56, 56, 56);
            EventSpawnPosXNUD.DecimalPlaces = 4;
            EventSpawnPosXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            EventSpawnPosXNUD.Location = new Point(35, 22);
            EventSpawnPosXNUD.Margin = new Padding(4, 3, 4, 3);
            EventSpawnPosXNUD.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            EventSpawnPosXNUD.Minimum = new decimal(new int[] { 30000, 0, 0, int.MinValue });
            EventSpawnPosXNUD.BorderStyle = BorderStyle.FixedSingle;
            EventSpawnPosXNUD.Name = "EventSpawnPosXNUD";
            EventSpawnPosXNUD.Size = new Size(115, 23);
            EventSpawnPosXNUD.TabIndex = 1;
            EventSpawnPosXNUD.TextAlign = HorizontalAlignment.Center;
            EventSpawnPosXNUD.ValueChanged += EventSpawnPosXNUD_ValueChanged;
            // 
            // label116
            // 
            label116.AutoSize = true;
            label116.ForeColor = Color.FromArgb(230, 230, 230);
            label116.Location = new Point(13, 24);
            label116.Margin = new Padding(4, 0, 4, 0);
            label116.Name = "label116";
            label116.Size = new Size(25, 15);
            label116.TabIndex = 0;
            label116.Text = "X - ";
            // 
            // EventSpawnPosYNUD
            // 
            EventSpawnPosYNUD.BackColor = Color.FromArgb(56, 56, 56);
            EventSpawnPosYNUD.DecimalPlaces = 4;
            EventSpawnPosYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            EventSpawnPosYNUD.Location = new Point(182, 52);
            EventSpawnPosYNUD.Margin = new Padding(4, 3, 4, 3);
            EventSpawnPosYNUD.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            EventSpawnPosYNUD.Minimum = new decimal(new int[] { 30000, 0, 0, int.MinValue });
            EventSpawnPosYNUD.BorderStyle = BorderStyle.FixedSingle;
            EventSpawnPosYNUD.Name = "EventSpawnPosYNUD";
            EventSpawnPosYNUD.Size = new Size(115, 23);
            EventSpawnPosYNUD.TabIndex = 5;
            EventSpawnPosYNUD.TextAlign = HorizontalAlignment.Center;
            EventSpawnPosYNUD.ValueChanged += EventSpawnPosYNUD_ValueChanged;
            // 
            // EventSpawnPosZNUD
            // 
            EventSpawnPosZNUD.BackColor = Color.FromArgb(56, 56, 56);
            EventSpawnPosZNUD.DecimalPlaces = 4;
            EventSpawnPosZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            EventSpawnPosZNUD.Location = new Point(182, 22);
            EventSpawnPosZNUD.Margin = new Padding(4, 3, 4, 3);
            EventSpawnPosZNUD.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            EventSpawnPosZNUD.Minimum = new decimal(new int[] { 30000, 0, 0, int.MinValue });
            EventSpawnPosZNUD.BorderStyle = BorderStyle.FixedSingle;
            EventSpawnPosZNUD.Name = "EventSpawnPosZNUD";
            EventSpawnPosZNUD.Size = new Size(115, 23);
            EventSpawnPosZNUD.TabIndex = 3;
            EventSpawnPosZNUD.TextAlign = HorizontalAlignment.Center;
            EventSpawnPosZNUD.ValueChanged += EventSpawnPosZNUD_ValueChanged;
            // 
            // label118
            // 
            label118.AutoSize = true;
            label118.ForeColor = Color.FromArgb(230, 230, 230);
            label118.Location = new Point(160, 24);
            label118.Margin = new Padding(4, 0, 4, 0);
            label118.Name = "label118";
            label118.Size = new Size(25, 15);
            label118.TabIndex = 2;
            label118.Text = "Z - ";
            // 
            // EventSpawnPosANUD
            // 
            EventSpawnPosANUD.BackColor = Color.FromArgb(56, 56, 56);
            EventSpawnPosANUD.DecimalPlaces = 4;
            EventSpawnPosANUD.ForeColor = Color.FromArgb(230, 230, 230);
            EventSpawnPosANUD.Location = new Point(182, 82);
            EventSpawnPosANUD.Margin = new Padding(4, 3, 4, 3);
            EventSpawnPosANUD.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            EventSpawnPosANUD.Minimum = new decimal(new int[] { 30000, 0, 0, int.MinValue });
            EventSpawnPosANUD.BorderStyle = BorderStyle.FixedSingle;
            EventSpawnPosANUD.Name = "EventSpawnPosANUD";
            EventSpawnPosANUD.Size = new Size(115, 23);
            EventSpawnPosANUD.TabIndex = 7;
            EventSpawnPosANUD.TextAlign = HorizontalAlignment.Center;
            EventSpawnPosANUD.ValueChanged += EventSpawnPosANUD_ValueChanged;
            // 
            // eventgroupsspawnpositionControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(EventspawnPositionGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "eventgroupsspawnpositionControl";
            Size = new Size(421, 147);
            EventspawnPositionGB.ResumeLayout(false);
            EventspawnPositionGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosZNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)EventSpawnPosANUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox EventspawnPositionGB;
        private Day2eEditor.DarkCheckBox checkBox51;
        private Day2eEditor.DarkCheckBox checkBox50;
        private Day2eEditor.DarkNumericUpDown EventSpawnPosXNUD;
        private Label label116;
        private Day2eEditor.DarkNumericUpDown EventSpawnPosYNUD;
        private Day2eEditor.DarkNumericUpDown EventSpawnPosZNUD;
        private Label label118;
        private Day2eEditor.DarkNumericUpDown EventSpawnPosANUD;
        private Day2eEditor.DarkCheckBox checkBox1;
        private Day2eEditor.DarkComboBox GroupCB;
    }
}
