namespace CaparePlugin
{
    partial class CapareKeyCardPowerControl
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
            RequiresPowerCBL = new Label();
            RequiresPowerCB = new Day2eEditor.DarkCheckBox();
            HasInsidePointCBL = new Label();
            HasInsidePointCB = new Day2eEditor.DarkCheckBox();
            inside_xNUDL = new Label();
            inside_xNUD = new Day2eEditor.DarkNumericUpDown();
            inside_yNUDL = new Label();
            inside_yNUD = new Day2eEditor.DarkNumericUpDown();
            inside_zNUDL = new Label();
            inside_zNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)inside_xNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)inside_yNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)inside_zNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(RequiresPowerCBL);
            groupBox1.Controls.Add(RequiresPowerCB);
            groupBox1.Controls.Add(HasInsidePointCBL);
            groupBox1.Controls.Add(HasInsidePointCB);
            groupBox1.Controls.Add(inside_xNUDL);
            groupBox1.Controls.Add(inside_xNUD);
            groupBox1.Controls.Add(inside_yNUDL);
            groupBox1.Controls.Add(inside_yNUD);
            groupBox1.Controls.Add(inside_zNUDL);
            groupBox1.Controls.Add(inside_zNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 174);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Power / Inside Exit";
            //
            // RequiresPowerCBL
            //
            RequiresPowerCBL.AutoSize = true;
            RequiresPowerCBL.ForeColor = Color.FromArgb(230, 230, 230);
            RequiresPowerCBL.Location = new Point(11, 25);
            RequiresPowerCBL.Margin = new Padding(4, 0, 4, 0);
            RequiresPowerCBL.Name = "RequiresPowerCBL";
            RequiresPowerCBL.TabIndex = 0;
            RequiresPowerCBL.Text = "Requires Power";
            //
            // RequiresPowerCB
            //
            RequiresPowerCB.AutoSize = true;
            RequiresPowerCB.Location = new Point(190, 25);
            RequiresPowerCB.Margin = new Padding(4, 3, 4, 3);
            RequiresPowerCB.Name = "RequiresPowerCB";
            RequiresPowerCB.Size = new Size(15, 14);
            RequiresPowerCB.TabIndex = 1;
            RequiresPowerCB.CheckedChanged += RequiresPowerCB_CheckedChanged;
            //
            // HasInsidePointCBL
            //
            HasInsidePointCBL.AutoSize = true;
            HasInsidePointCBL.ForeColor = Color.FromArgb(230, 230, 230);
            HasInsidePointCBL.Location = new Point(11, 54);
            HasInsidePointCBL.Margin = new Padding(4, 0, 4, 0);
            HasInsidePointCBL.Name = "HasInsidePointCBL";
            HasInsidePointCBL.TabIndex = 2;
            HasInsidePointCBL.Text = "Has Inside Exit Point";
            //
            // HasInsidePointCB
            //
            HasInsidePointCB.AutoSize = true;
            HasInsidePointCB.Location = new Point(190, 54);
            HasInsidePointCB.Margin = new Padding(4, 3, 4, 3);
            HasInsidePointCB.Name = "HasInsidePointCB";
            HasInsidePointCB.Size = new Size(15, 14);
            HasInsidePointCB.TabIndex = 3;
            HasInsidePointCB.CheckedChanged += HasInsidePointCB_CheckedChanged;
            //
            // inside_xNUDL
            //
            inside_xNUDL.AutoSize = true;
            inside_xNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            inside_xNUDL.Location = new Point(11, 86);
            inside_xNUDL.Margin = new Padding(4, 0, 4, 0);
            inside_xNUDL.Name = "inside_xNUDL";
            inside_xNUDL.TabIndex = 4;
            inside_xNUDL.Text = "Inside X";
            //
            // inside_xNUD
            //
            inside_xNUD.BackColor = Color.FromArgb(56, 56, 56);
            inside_xNUD.DecimalPlaces = 6;
            inside_xNUD.ForeColor = Color.FromArgb(230, 230, 230);
            inside_xNUD.Location = new Point(190, 83);
            inside_xNUD.Margin = new Padding(4, 3, 4, 3);
            inside_xNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            inside_xNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            inside_xNUD.BorderStyle = BorderStyle.FixedSingle;
            inside_xNUD.Name = "inside_xNUD";
            inside_xNUD.Size = new Size(230, 23);
            inside_xNUD.TabIndex = 5;
            inside_xNUD.TextAlign = HorizontalAlignment.Center;
            inside_xNUD.ValueChanged += inside_xNUD_ValueChanged;
            //
            // inside_yNUDL
            //
            inside_yNUDL.AutoSize = true;
            inside_yNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            inside_yNUDL.Location = new Point(11, 115);
            inside_yNUDL.Margin = new Padding(4, 0, 4, 0);
            inside_yNUDL.Name = "inside_yNUDL";
            inside_yNUDL.TabIndex = 6;
            inside_yNUDL.Text = "Inside Y";
            //
            // inside_yNUD
            //
            inside_yNUD.BackColor = Color.FromArgb(56, 56, 56);
            inside_yNUD.DecimalPlaces = 6;
            inside_yNUD.ForeColor = Color.FromArgb(230, 230, 230);
            inside_yNUD.Location = new Point(190, 112);
            inside_yNUD.Margin = new Padding(4, 3, 4, 3);
            inside_yNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            inside_yNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            inside_yNUD.BorderStyle = BorderStyle.FixedSingle;
            inside_yNUD.Name = "inside_yNUD";
            inside_yNUD.Size = new Size(230, 23);
            inside_yNUD.TabIndex = 7;
            inside_yNUD.TextAlign = HorizontalAlignment.Center;
            inside_yNUD.ValueChanged += inside_yNUD_ValueChanged;
            //
            // inside_zNUDL
            //
            inside_zNUDL.AutoSize = true;
            inside_zNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            inside_zNUDL.Location = new Point(11, 144);
            inside_zNUDL.Margin = new Padding(4, 0, 4, 0);
            inside_zNUDL.Name = "inside_zNUDL";
            inside_zNUDL.TabIndex = 8;
            inside_zNUDL.Text = "Inside Z";
            //
            // inside_zNUD
            //
            inside_zNUD.BackColor = Color.FromArgb(56, 56, 56);
            inside_zNUD.DecimalPlaces = 6;
            inside_zNUD.ForeColor = Color.FromArgb(230, 230, 230);
            inside_zNUD.Location = new Point(190, 141);
            inside_zNUD.Margin = new Padding(4, 3, 4, 3);
            inside_zNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            inside_zNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            inside_zNUD.BorderStyle = BorderStyle.FixedSingle;
            inside_zNUD.Name = "inside_zNUD";
            inside_zNUD.Size = new Size(230, 23);
            inside_zNUD.TabIndex = 9;
            inside_zNUD.TextAlign = HorizontalAlignment.Center;
            inside_zNUD.ValueChanged += inside_zNUD_ValueChanged;
            //
            // CapareKeyCardPowerControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareKeyCardPowerControl";
            Size = new Size(435, 174);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)inside_xNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)inside_yNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)inside_zNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label RequiresPowerCBL;
        private Day2eEditor.DarkCheckBox RequiresPowerCB;
        private Label HasInsidePointCBL;
        private Day2eEditor.DarkCheckBox HasInsidePointCB;
        private Label inside_xNUDL;
        private Day2eEditor.DarkNumericUpDown inside_xNUD;
        private Label inside_yNUDL;
        private Day2eEditor.DarkNumericUpDown inside_yNUD;
        private Label inside_zNUDL;
        private Day2eEditor.DarkNumericUpDown inside_zNUD;
    }
}
