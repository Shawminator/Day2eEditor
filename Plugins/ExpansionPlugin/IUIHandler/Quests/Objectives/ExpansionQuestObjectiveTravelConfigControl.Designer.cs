namespace ExpansionPlugin
{
    partial class ExpansionQuestObjectiveTravelConfigControl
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
            ObjectivesTravelGB = new Day2eEditor.DarkGroupBox();
            checkBox9 = new Day2eEditor.DarkCheckBox();
            checkBox8 = new Day2eEditor.DarkCheckBox();
            ObjectivesTravelMarkerNameTB = new Day2eEditor.DarkTextBox();
            darkLabel131 = new Label();
            ObjectivesTravelShowDistanceCB = new Day2eEditor.DarkCheckBox();
            darkLabel130 = new Label();
            ObjectivesTravelMaxDistanceNUD = new Day2eEditor.DarkNumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ObjectivesTravelGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTravelMaxDistanceNUD).BeginInit();
            SuspendLayout();
            // 
            // ObjectivesTravelGB
            // 
            ObjectivesTravelGB.Controls.Add(label3);
            ObjectivesTravelGB.Controls.Add(label2);
            ObjectivesTravelGB.Controls.Add(label1);
            ObjectivesTravelGB.Controls.Add(checkBox9);
            ObjectivesTravelGB.Controls.Add(checkBox8);
            ObjectivesTravelGB.Controls.Add(ObjectivesTravelMarkerNameTB);
            ObjectivesTravelGB.Controls.Add(darkLabel131);
            ObjectivesTravelGB.Controls.Add(ObjectivesTravelShowDistanceCB);
            ObjectivesTravelGB.Controls.Add(darkLabel130);
            ObjectivesTravelGB.Controls.Add(ObjectivesTravelMaxDistanceNUD);
            ObjectivesTravelGB.Location = new Point(0, 0);
            ObjectivesTravelGB.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTravelGB.Name = "ObjectivesTravelGB";
            ObjectivesTravelGB.Padding = new Padding(4, 3, 4, 3);
            ObjectivesTravelGB.Size = new Size(418, 189);
            ObjectivesTravelGB.TabIndex = 293;
            ObjectivesTravelGB.TabStop = false;
            ObjectivesTravelGB.Text = "Travel";
            // 
            // checkBox9
            // 
            checkBox9.AutoSize = true;
            checkBox9.ForeColor = Color.FromArgb(230, 230, 230);
            checkBox9.Location = new Point(121, 158);
            checkBox9.Margin = new Padding(4, 3, 4, 3);
            checkBox9.Name = "checkBox9";
            checkBox9.Size = new Size(15, 14);
            checkBox9.TabIndex = 347;
            checkBox9.CheckedChanged += checkBox9_CheckedChanged;
            // 
            // checkBox8
            // 
            checkBox8.AutoSize = true;
            checkBox8.ForeColor = Color.FromArgb(230, 230, 230);
            checkBox8.Location = new Point(121, 128);
            checkBox8.Margin = new Padding(4, 3, 4, 3);
            checkBox8.Name = "checkBox8";
            checkBox8.Size = new Size(15, 14);
            checkBox8.TabIndex = 346;
            checkBox8.CheckedChanged += checkBox8_CheckedChanged;
            // 
            // ObjectivesTravelMarkerNameTB
            // 
            ObjectivesTravelMarkerNameTB.BackColor = Color.FromArgb(56, 56, 56);
            ObjectivesTravelMarkerNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesTravelMarkerNameTB.Location = new Point(121, 64);
            ObjectivesTravelMarkerNameTB.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTravelMarkerNameTB.BorderStyle = BorderStyle.FixedSingle;
            ObjectivesTravelMarkerNameTB.Name = "ObjectivesTravelMarkerNameTB";
            ObjectivesTravelMarkerNameTB.Size = new Size(257, 23);
            ObjectivesTravelMarkerNameTB.TabIndex = 345;
            ObjectivesTravelMarkerNameTB.TextChanged += ObjectivesTravelMarkerNameTB_TextChanged;
            // 
            // darkLabel131
            // 
            darkLabel131.AutoSize = true;
            darkLabel131.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel131.Location = new Point(15, 67);
            darkLabel131.Margin = new Padding(4, 0, 4, 0);
            darkLabel131.Name = "darkLabel131";
            darkLabel131.Size = new Size(76, 15);
            darkLabel131.TabIndex = 344;
            darkLabel131.Text = "MarkerName";
            // 
            // ObjectivesTravelShowDistanceCB
            // 
            ObjectivesTravelShowDistanceCB.AutoSize = true;
            ObjectivesTravelShowDistanceCB.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesTravelShowDistanceCB.Location = new Point(121, 98);
            ObjectivesTravelShowDistanceCB.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTravelShowDistanceCB.Name = "ObjectivesTravelShowDistanceCB";
            ObjectivesTravelShowDistanceCB.Size = new Size(15, 14);
            ObjectivesTravelShowDistanceCB.TabIndex = 343;
            ObjectivesTravelShowDistanceCB.CheckedChanged += ObjectivesTravelShowDistanceCB_CheckedChanged;
            // 
            // darkLabel130
            // 
            darkLabel130.AutoSize = true;
            darkLabel130.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel130.Location = new Point(15, 37);
            darkLabel130.Margin = new Padding(4, 0, 4, 0);
            darkLabel130.Name = "darkLabel130";
            darkLabel130.Size = new Size(77, 15);
            darkLabel130.TabIndex = 342;
            darkLabel130.Text = "Max Distance";
            // 
            // ObjectivesTravelMaxDistanceNUD
            // 
            ObjectivesTravelMaxDistanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            ObjectivesTravelMaxDistanceNUD.DecimalPlaces = 2;
            ObjectivesTravelMaxDistanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ObjectivesTravelMaxDistanceNUD.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            ObjectivesTravelMaxDistanceNUD.Location = new Point(121, 35);
            ObjectivesTravelMaxDistanceNUD.Margin = new Padding(4, 3, 4, 3);
            ObjectivesTravelMaxDistanceNUD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            ObjectivesTravelMaxDistanceNUD.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            ObjectivesTravelMaxDistanceNUD.BorderStyle = BorderStyle.None;
            ObjectivesTravelMaxDistanceNUD.TextAlign = HorizontalAlignment.Right;
            ObjectivesTravelMaxDistanceNUD.Name = "ObjectivesTravelMaxDistanceNUD";
            ObjectivesTravelMaxDistanceNUD.Size = new Size(124, 23);
            ObjectivesTravelMaxDistanceNUD.TabIndex = 341;
            ObjectivesTravelMaxDistanceNUD.ValueChanged += ObjectivesTravelMaxDistanceNUD_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(15, 157);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 348;
            label1.Text = "Trigger On Exit";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(15, 127);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 349;
            label2.Text = "Trigger On Enter";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(15, 97);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(84, 15);
            label3.TabIndex = 350;
            label3.Text = "Show Distance";
            // 
            // ExpansionQuestObjectiveTravelConfigControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(ObjectivesTravelGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionQuestObjectiveTravelConfigControl";
            Size = new Size(418, 189);
            ObjectivesTravelGB.ResumeLayout(false);
            ObjectivesTravelGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ObjectivesTravelMaxDistanceNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox ObjectivesTravelGB;
        private Label label3;
        private Label label2;
        private Label label1;
        private Day2eEditor.DarkCheckBox checkBox9;
        private Day2eEditor.DarkCheckBox checkBox8;
        private Day2eEditor.DarkTextBox ObjectivesTravelMarkerNameTB;
        private Label darkLabel131;
        private Day2eEditor.DarkCheckBox ObjectivesTravelShowDistanceCB;
        private Label darkLabel130;
        private Day2eEditor.DarkNumericUpDown ObjectivesTravelMaxDistanceNUD;
    }
}
