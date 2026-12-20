namespace CaparePlugin
{
    partial class CapareDeadSignalBlowoutControl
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
            BlackoutSecondsNUDL = new Label();
            BlackoutSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            ReducedBlackoutSecondsNUDL = new Label();
            ReducedBlackoutSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            GroundZeroRadiusNUDL = new Label();
            GroundZeroRadiusNUD = new Day2eEditor.DarkNumericUpDown();
            ShockwaveRadiusNUDL = new Label();
            ShockwaveRadiusNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BlackoutSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ReducedBlackoutSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)GroundZeroRadiusNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ShockwaveRadiusNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(BlackoutSecondsNUDL);
            groupBox1.Controls.Add(BlackoutSecondsNUD);
            groupBox1.Controls.Add(ReducedBlackoutSecondsNUDL);
            groupBox1.Controls.Add(ReducedBlackoutSecondsNUD);
            groupBox1.Controls.Add(GroundZeroRadiusNUDL);
            groupBox1.Controls.Add(GroundZeroRadiusNUD);
            groupBox1.Controls.Add(ShockwaveRadiusNUDL);
            groupBox1.Controls.Add(ShockwaveRadiusNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 145);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Blowout";
            //
            // BlackoutSecondsNUDL
            //
            BlackoutSecondsNUDL.AutoSize = true;
            BlackoutSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            BlackoutSecondsNUDL.Location = new Point(11, 28);
            BlackoutSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            BlackoutSecondsNUDL.Name = "BlackoutSecondsNUDL";
            BlackoutSecondsNUDL.TabIndex = 0;
            BlackoutSecondsNUDL.Text = "Blackout (s)";
            //
            // BlackoutSecondsNUD
            //
            BlackoutSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            BlackoutSecondsNUD.DecimalPlaces = 1;
            BlackoutSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            BlackoutSecondsNUD.Location = new Point(190, 25);
            BlackoutSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            BlackoutSecondsNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            BlackoutSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            BlackoutSecondsNUD.Name = "BlackoutSecondsNUD";
            BlackoutSecondsNUD.Size = new Size(230, 23);
            BlackoutSecondsNUD.TabIndex = 1;
            BlackoutSecondsNUD.TextAlign = HorizontalAlignment.Center;
            BlackoutSecondsNUD.ValueChanged += BlackoutSecondsNUD_ValueChanged;
            //
            // ReducedBlackoutSecondsNUDL
            //
            ReducedBlackoutSecondsNUDL.AutoSize = true;
            ReducedBlackoutSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            ReducedBlackoutSecondsNUDL.Location = new Point(11, 57);
            ReducedBlackoutSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            ReducedBlackoutSecondsNUDL.Name = "ReducedBlackoutSecondsNUDL";
            ReducedBlackoutSecondsNUDL.TabIndex = 2;
            ReducedBlackoutSecondsNUDL.Text = "Reduced Blackout (s)";
            //
            // ReducedBlackoutSecondsNUD
            //
            ReducedBlackoutSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            ReducedBlackoutSecondsNUD.DecimalPlaces = 1;
            ReducedBlackoutSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ReducedBlackoutSecondsNUD.Location = new Point(190, 54);
            ReducedBlackoutSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            ReducedBlackoutSecondsNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            ReducedBlackoutSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            ReducedBlackoutSecondsNUD.Name = "ReducedBlackoutSecondsNUD";
            ReducedBlackoutSecondsNUD.Size = new Size(230, 23);
            ReducedBlackoutSecondsNUD.TabIndex = 3;
            ReducedBlackoutSecondsNUD.TextAlign = HorizontalAlignment.Center;
            ReducedBlackoutSecondsNUD.ValueChanged += ReducedBlackoutSecondsNUD_ValueChanged;
            //
            // GroundZeroRadiusNUDL
            //
            GroundZeroRadiusNUDL.AutoSize = true;
            GroundZeroRadiusNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            GroundZeroRadiusNUDL.Location = new Point(11, 86);
            GroundZeroRadiusNUDL.Margin = new Padding(4, 0, 4, 0);
            GroundZeroRadiusNUDL.Name = "GroundZeroRadiusNUDL";
            GroundZeroRadiusNUDL.TabIndex = 4;
            GroundZeroRadiusNUDL.Text = "Ground Zero Radius (m)";
            //
            // GroundZeroRadiusNUD
            //
            GroundZeroRadiusNUD.BackColor = Color.FromArgb(56, 56, 56);
            GroundZeroRadiusNUD.DecimalPlaces = 1;
            GroundZeroRadiusNUD.ForeColor = Color.FromArgb(230, 230, 230);
            GroundZeroRadiusNUD.Location = new Point(190, 83);
            GroundZeroRadiusNUD.Margin = new Padding(4, 3, 4, 3);
            GroundZeroRadiusNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            GroundZeroRadiusNUD.BorderStyle = BorderStyle.FixedSingle;
            GroundZeroRadiusNUD.Name = "GroundZeroRadiusNUD";
            GroundZeroRadiusNUD.Size = new Size(230, 23);
            GroundZeroRadiusNUD.TabIndex = 5;
            GroundZeroRadiusNUD.TextAlign = HorizontalAlignment.Center;
            GroundZeroRadiusNUD.ValueChanged += GroundZeroRadiusNUD_ValueChanged;
            //
            // ShockwaveRadiusNUDL
            //
            ShockwaveRadiusNUDL.AutoSize = true;
            ShockwaveRadiusNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            ShockwaveRadiusNUDL.Location = new Point(11, 115);
            ShockwaveRadiusNUDL.Margin = new Padding(4, 0, 4, 0);
            ShockwaveRadiusNUDL.Name = "ShockwaveRadiusNUDL";
            ShockwaveRadiusNUDL.TabIndex = 6;
            ShockwaveRadiusNUDL.Text = "Shockwave Radius (m)";
            //
            // ShockwaveRadiusNUD
            //
            ShockwaveRadiusNUD.BackColor = Color.FromArgb(56, 56, 56);
            ShockwaveRadiusNUD.DecimalPlaces = 1;
            ShockwaveRadiusNUD.ForeColor = Color.FromArgb(230, 230, 230);
            ShockwaveRadiusNUD.Location = new Point(190, 112);
            ShockwaveRadiusNUD.Margin = new Padding(4, 3, 4, 3);
            ShockwaveRadiusNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            ShockwaveRadiusNUD.BorderStyle = BorderStyle.FixedSingle;
            ShockwaveRadiusNUD.Name = "ShockwaveRadiusNUD";
            ShockwaveRadiusNUD.Size = new Size(230, 23);
            ShockwaveRadiusNUD.TabIndex = 7;
            ShockwaveRadiusNUD.TextAlign = HorizontalAlignment.Center;
            ShockwaveRadiusNUD.ValueChanged += ShockwaveRadiusNUD_ValueChanged;
            //
            // CapareDeadSignalBlowoutControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareDeadSignalBlowoutControl";
            Size = new Size(435, 145);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)BlackoutSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ReducedBlackoutSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)GroundZeroRadiusNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)ShockwaveRadiusNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label BlackoutSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown BlackoutSecondsNUD;
        private Label ReducedBlackoutSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown ReducedBlackoutSecondsNUD;
        private Label GroundZeroRadiusNUDL;
        private Day2eEditor.DarkNumericUpDown GroundZeroRadiusNUD;
        private Label ShockwaveRadiusNUDL;
        private Day2eEditor.DarkNumericUpDown ShockwaveRadiusNUD;
    }
}
