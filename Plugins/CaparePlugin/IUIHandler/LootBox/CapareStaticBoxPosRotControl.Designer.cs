namespace CaparePlugin
{
    partial class CapareStaticBoxPosRotControl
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
            PositionL = new Label();
            PositionXNUD = new Day2eEditor.DarkNumericUpDown();
            PositionYNUD = new Day2eEditor.DarkNumericUpDown();
            PositionZNUD = new Day2eEditor.DarkNumericUpDown();
            RotationL = new Label();
            RotationXNUD = new Day2eEditor.DarkNumericUpDown();
            RotationYNUD = new Day2eEditor.DarkNumericUpDown();
            RotationZNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PositionXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PositionYNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PositionZNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RotationXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RotationYNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RotationZNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(PositionL);
            groupBox1.Controls.Add(PositionXNUD);
            groupBox1.Controls.Add(PositionYNUD);
            groupBox1.Controls.Add(PositionZNUD);
            groupBox1.Controls.Add(RotationL);
            groupBox1.Controls.Add(RotationXNUD);
            groupBox1.Controls.Add(RotationYNUD);
            groupBox1.Controls.Add(RotationZNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 86);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Static Box Position";
            //
            // PositionL
            //
            PositionL.AutoSize = true;
            PositionL.ForeColor = Color.FromArgb(230, 230, 230);
            PositionL.Location = new Point(11, 25);
            PositionL.Margin = new Padding(4, 0, 4, 0);
            PositionL.Name = "PositionL";
            PositionL.Size = new Size(56, 15);
            PositionL.TabIndex = 0;
            PositionL.Text = "Position";
            //
            // PositionXNUD
            //
            PositionXNUD.BackColor = Color.FromArgb(56, 56, 56);
            PositionXNUD.DecimalPlaces = 3;
            PositionXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            PositionXNUD.Location = new Point(190, 22);
            PositionXNUD.Margin = new Padding(4, 3, 4, 3);
            PositionXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionXNUD.BorderStyle = BorderStyle.FixedSingle;
            PositionXNUD.Name = "PositionXNUD";
            PositionXNUD.Size = new Size(74, 23);
            PositionXNUD.TabIndex = 1;
            PositionXNUD.TextAlign = HorizontalAlignment.Center;
            PositionXNUD.ValueChanged += PositionXNUD_ValueChanged;
            //
            // PositionYNUD
            //
            PositionYNUD.BackColor = Color.FromArgb(56, 56, 56);
            PositionYNUD.DecimalPlaces = 3;
            PositionYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            PositionYNUD.Location = new Point(268, 22);
            PositionYNUD.Margin = new Padding(4, 3, 4, 3);
            PositionYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionYNUD.BorderStyle = BorderStyle.FixedSingle;
            PositionYNUD.Name = "PositionYNUD";
            PositionYNUD.Size = new Size(74, 23);
            PositionYNUD.TabIndex = 2;
            PositionYNUD.TextAlign = HorizontalAlignment.Center;
            PositionYNUD.ValueChanged += PositionYNUD_ValueChanged;
            //
            // PositionZNUD
            //
            PositionZNUD.BackColor = Color.FromArgb(56, 56, 56);
            PositionZNUD.DecimalPlaces = 3;
            PositionZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            PositionZNUD.Location = new Point(346, 22);
            PositionZNUD.Margin = new Padding(4, 3, 4, 3);
            PositionZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionZNUD.BorderStyle = BorderStyle.FixedSingle;
            PositionZNUD.Name = "PositionZNUD";
            PositionZNUD.Size = new Size(74, 23);
            PositionZNUD.TabIndex = 3;
            PositionZNUD.TextAlign = HorizontalAlignment.Center;
            PositionZNUD.ValueChanged += PositionZNUD_ValueChanged;
            //
            // RotationL
            //
            RotationL.AutoSize = true;
            RotationL.ForeColor = Color.FromArgb(230, 230, 230);
            RotationL.Location = new Point(11, 54);
            RotationL.Margin = new Padding(4, 0, 4, 0);
            RotationL.Name = "RotationL";
            RotationL.Size = new Size(56, 15);
            RotationL.TabIndex = 5;
            RotationL.Text = "Rotation";
            //
            // RotationXNUD
            //
            RotationXNUD.BackColor = Color.FromArgb(56, 56, 56);
            RotationXNUD.DecimalPlaces = 3;
            RotationXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RotationXNUD.Location = new Point(190, 51);
            RotationXNUD.Margin = new Padding(4, 3, 4, 3);
            RotationXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            RotationXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            RotationXNUD.BorderStyle = BorderStyle.FixedSingle;
            RotationXNUD.Name = "RotationXNUD";
            RotationXNUD.Size = new Size(74, 23);
            RotationXNUD.TabIndex = 6;
            RotationXNUD.TextAlign = HorizontalAlignment.Center;
            RotationXNUD.ValueChanged += RotationXNUD_ValueChanged;
            //
            // RotationYNUD
            //
            RotationYNUD.BackColor = Color.FromArgb(56, 56, 56);
            RotationYNUD.DecimalPlaces = 3;
            RotationYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RotationYNUD.Location = new Point(268, 51);
            RotationYNUD.Margin = new Padding(4, 3, 4, 3);
            RotationYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            RotationYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            RotationYNUD.BorderStyle = BorderStyle.FixedSingle;
            RotationYNUD.Name = "RotationYNUD";
            RotationYNUD.Size = new Size(74, 23);
            RotationYNUD.TabIndex = 7;
            RotationYNUD.TextAlign = HorizontalAlignment.Center;
            RotationYNUD.ValueChanged += RotationYNUD_ValueChanged;
            //
            // RotationZNUD
            //
            RotationZNUD.BackColor = Color.FromArgb(56, 56, 56);
            RotationZNUD.DecimalPlaces = 3;
            RotationZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RotationZNUD.Location = new Point(346, 51);
            RotationZNUD.Margin = new Padding(4, 3, 4, 3);
            RotationZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            RotationZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            RotationZNUD.BorderStyle = BorderStyle.FixedSingle;
            RotationZNUD.Name = "RotationZNUD";
            RotationZNUD.Size = new Size(74, 23);
            RotationZNUD.TabIndex = 8;
            RotationZNUD.TextAlign = HorizontalAlignment.Center;
            RotationZNUD.ValueChanged += RotationZNUD_ValueChanged;
            //
            // CapareStaticBoxPosRotControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareStaticBoxPosRotControl";
            Size = new Size(435, 92);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PositionXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)PositionYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)PositionZNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)RotationXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)RotationYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)RotationZNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label PositionL;
        private Day2eEditor.DarkNumericUpDown PositionXNUD;
        private Day2eEditor.DarkNumericUpDown PositionYNUD;
        private Day2eEditor.DarkNumericUpDown PositionZNUD;
        private Label RotationL;
        private Day2eEditor.DarkNumericUpDown RotationXNUD;
        private Day2eEditor.DarkNumericUpDown RotationYNUD;
        private Day2eEditor.DarkNumericUpDown RotationZNUD;
    }
}
