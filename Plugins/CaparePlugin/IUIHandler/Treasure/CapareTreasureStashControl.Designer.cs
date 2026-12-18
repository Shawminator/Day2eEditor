namespace CaparePlugin
{
    partial class CapareTreasureStashControl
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
            groupBox1 = new GroupBox();
            StashNameTBL = new Label();
            StashNameTB = new TextBox();
            DescriptionTBL = new Label();
            DescriptionTB = new TextBox();
            ContainerTypeTBL = new Label();
            ContainerTypeTB = new TextBox();
            IsUndergroundCBL = new Label();
            IsUndergroundCB = new CheckBox();
            TriggerRadiusNUDL = new Label();
            TriggerRadiusNUD = new NumericUpDown();
            groupBox2 = new GroupBox();
            PositionXNUDL = new Label();
            PositionXNUD = new NumericUpDown();
            PositionYNUDL = new Label();
            PositionYNUD = new NumericUpDown();
            PositionZNUDL = new Label();
            PositionZNUD = new NumericUpDown();
            RotationXNUDL = new Label();
            RotationXNUD = new NumericUpDown();
            RotationYNUDL = new Label();
            RotationYNUD = new NumericUpDown();
            RotationZNUDL = new Label();
            RotationZNUD = new NumericUpDown();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TriggerRadiusNUD).BeginInit();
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
            groupBox1.Controls.Add(StashNameTBL);
            groupBox1.Controls.Add(StashNameTB);
            groupBox1.Controls.Add(DescriptionTBL);
            groupBox1.Controls.Add(DescriptionTB);
            groupBox1.Controls.Add(ContainerTypeTBL);
            groupBox1.Controls.Add(ContainerTypeTB);
            groupBox1.Controls.Add(IsUndergroundCBL);
            groupBox1.Controls.Add(IsUndergroundCB);
            groupBox1.Controls.Add(TriggerRadiusNUDL);
            groupBox1.Controls.Add(TriggerRadiusNUD);
            groupBox1.ForeColor = SystemColors.Control;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 211);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Stash";
            //
            // StashNameTBL
            //
            StashNameTBL.AutoSize = true;
            StashNameTBL.ForeColor = Color.FromArgb(220, 220, 220);
            StashNameTBL.Location = new Point(11, 28);
            StashNameTBL.Margin = new Padding(4, 0, 4, 0);
            StashNameTBL.Name = "StashNameTBL";
            StashNameTBL.TabIndex = 0;
            StashNameTBL.Text = "Stash Name (photo / document)";
            //
            // StashNameTB
            //
            StashNameTB.BackColor = Color.FromArgb(60, 63, 65);
            StashNameTB.BorderStyle = BorderStyle.FixedSingle;
            StashNameTB.ForeColor = SystemColors.Control;
            StashNameTB.Location = new Point(190, 25);
            StashNameTB.Margin = new Padding(4, 3, 4, 3);
            StashNameTB.Name = "StashNameTB";
            StashNameTB.Size = new Size(230, 23);
            StashNameTB.TabIndex = 1;
            StashNameTB.TextChanged += StashNameTB_TextChanged;
            //
            // DescriptionTBL
            //
            DescriptionTBL.AutoSize = true;
            DescriptionTBL.ForeColor = Color.FromArgb(220, 220, 220);
            DescriptionTBL.Location = new Point(11, 57);
            DescriptionTBL.Margin = new Padding(4, 0, 4, 0);
            DescriptionTBL.Name = "DescriptionTBL";
            DescriptionTBL.TabIndex = 2;
            DescriptionTBL.Text = "Description (clue)";
            //
            // DescriptionTB
            //
            DescriptionTB.BackColor = Color.FromArgb(60, 63, 65);
            DescriptionTB.BorderStyle = BorderStyle.FixedSingle;
            DescriptionTB.ForeColor = SystemColors.Control;
            DescriptionTB.Location = new Point(190, 54);
            DescriptionTB.Margin = new Padding(4, 3, 4, 3);
            DescriptionTB.Multiline = true;
            DescriptionTB.ScrollBars = ScrollBars.Vertical;
            DescriptionTB.Name = "DescriptionTB";
            DescriptionTB.Size = new Size(230, 60);
            DescriptionTB.TabIndex = 3;
            DescriptionTB.TextChanged += DescriptionTB_TextChanged;
            //
            // ContainerTypeTBL
            //
            ContainerTypeTBL.AutoSize = true;
            ContainerTypeTBL.ForeColor = Color.FromArgb(220, 220, 220);
            ContainerTypeTBL.Location = new Point(11, 123);
            ContainerTypeTBL.Margin = new Padding(4, 0, 4, 0);
            ContainerTypeTBL.Name = "ContainerTypeTBL";
            ContainerTypeTBL.TabIndex = 4;
            ContainerTypeTBL.Text = "Container Type";
            //
            // ContainerTypeTB
            //
            ContainerTypeTB.BackColor = Color.FromArgb(60, 63, 65);
            ContainerTypeTB.BorderStyle = BorderStyle.FixedSingle;
            ContainerTypeTB.ForeColor = SystemColors.Control;
            ContainerTypeTB.Location = new Point(190, 120);
            ContainerTypeTB.Margin = new Padding(4, 3, 4, 3);
            ContainerTypeTB.Name = "ContainerTypeTB";
            ContainerTypeTB.Size = new Size(230, 23);
            ContainerTypeTB.TabIndex = 5;
            ContainerTypeTB.TextChanged += ContainerTypeTB_TextChanged;
            //
            // IsUndergroundCBL
            //
            IsUndergroundCBL.AutoSize = true;
            IsUndergroundCBL.ForeColor = Color.FromArgb(220, 220, 220);
            IsUndergroundCBL.Location = new Point(11, 149);
            IsUndergroundCBL.Margin = new Padding(4, 0, 4, 0);
            IsUndergroundCBL.Name = "IsUndergroundCBL";
            IsUndergroundCBL.TabIndex = 6;
            IsUndergroundCBL.Text = "Is Underground";
            //
            // IsUndergroundCB
            //
            IsUndergroundCB.AutoSize = true;
            IsUndergroundCB.Location = new Point(190, 149);
            IsUndergroundCB.Margin = new Padding(4, 3, 4, 3);
            IsUndergroundCB.Name = "IsUndergroundCB";
            IsUndergroundCB.Size = new Size(15, 14);
            IsUndergroundCB.TabIndex = 7;
            IsUndergroundCB.UseVisualStyleBackColor = true;
            IsUndergroundCB.CheckedChanged += IsUndergroundCB_CheckedChanged;
            //
            // TriggerRadiusNUDL
            //
            TriggerRadiusNUDL.AutoSize = true;
            TriggerRadiusNUDL.ForeColor = Color.FromArgb(220, 220, 220);
            TriggerRadiusNUDL.Location = new Point(11, 181);
            TriggerRadiusNUDL.Margin = new Padding(4, 0, 4, 0);
            TriggerRadiusNUDL.Name = "TriggerRadiusNUDL";
            TriggerRadiusNUDL.TabIndex = 8;
            TriggerRadiusNUDL.Text = "Trigger Radius";
            //
            // TriggerRadiusNUD
            //
            TriggerRadiusNUD.BackColor = Color.FromArgb(60, 63, 65);
            TriggerRadiusNUD.DecimalPlaces = 2;
            TriggerRadiusNUD.ForeColor = SystemColors.Control;
            TriggerRadiusNUD.Location = new Point(190, 178);
            TriggerRadiusNUD.Margin = new Padding(4, 3, 4, 3);
            TriggerRadiusNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            TriggerRadiusNUD.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            TriggerRadiusNUD.Name = "TriggerRadiusNUD";
            TriggerRadiusNUD.Size = new Size(230, 23);
            TriggerRadiusNUD.TabIndex = 9;
            TriggerRadiusNUD.TextAlign = HorizontalAlignment.Center;
            TriggerRadiusNUD.ValueChanged += TriggerRadiusNUD_ValueChanged;
            //
            // groupBox2
            //
            groupBox2.Controls.Add(PositionXNUDL);
            groupBox2.Controls.Add(PositionXNUD);
            groupBox2.Controls.Add(PositionYNUDL);
            groupBox2.Controls.Add(PositionYNUD);
            groupBox2.Controls.Add(PositionZNUDL);
            groupBox2.Controls.Add(PositionZNUD);
            groupBox2.Controls.Add(RotationXNUDL);
            groupBox2.Controls.Add(RotationXNUD);
            groupBox2.Controls.Add(RotationYNUDL);
            groupBox2.Controls.Add(RotationYNUD);
            groupBox2.Controls.Add(RotationZNUDL);
            groupBox2.Controls.Add(RotationZNUD);
            groupBox2.ForeColor = SystemColors.Control;
            groupBox2.Location = new Point(0, 217);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(435, 203);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Position";
            //
            // PositionXNUDL
            //
            PositionXNUDL.AutoSize = true;
            PositionXNUDL.ForeColor = Color.FromArgb(220, 220, 220);
            PositionXNUDL.Location = new Point(11, 28);
            PositionXNUDL.Margin = new Padding(4, 0, 4, 0);
            PositionXNUDL.Name = "PositionXNUDL";
            PositionXNUDL.TabIndex = 10;
            PositionXNUDL.Text = "Position X";
            //
            // PositionXNUD
            //
            PositionXNUD.BackColor = Color.FromArgb(60, 63, 65);
            PositionXNUD.DecimalPlaces = 6;
            PositionXNUD.ForeColor = SystemColors.Control;
            PositionXNUD.Location = new Point(190, 25);
            PositionXNUD.Margin = new Padding(4, 3, 4, 3);
            PositionXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionXNUD.Name = "PositionXNUD";
            PositionXNUD.Size = new Size(230, 23);
            PositionXNUD.TabIndex = 11;
            PositionXNUD.TextAlign = HorizontalAlignment.Center;
            PositionXNUD.ValueChanged += PositionXNUD_ValueChanged;
            //
            // PositionYNUDL
            //
            PositionYNUDL.AutoSize = true;
            PositionYNUDL.ForeColor = Color.FromArgb(220, 220, 220);
            PositionYNUDL.Location = new Point(11, 57);
            PositionYNUDL.Margin = new Padding(4, 0, 4, 0);
            PositionYNUDL.Name = "PositionYNUDL";
            PositionYNUDL.TabIndex = 12;
            PositionYNUDL.Text = "Position Y";
            //
            // PositionYNUD
            //
            PositionYNUD.BackColor = Color.FromArgb(60, 63, 65);
            PositionYNUD.DecimalPlaces = 6;
            PositionYNUD.ForeColor = SystemColors.Control;
            PositionYNUD.Location = new Point(190, 54);
            PositionYNUD.Margin = new Padding(4, 3, 4, 3);
            PositionYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionYNUD.Name = "PositionYNUD";
            PositionYNUD.Size = new Size(230, 23);
            PositionYNUD.TabIndex = 13;
            PositionYNUD.TextAlign = HorizontalAlignment.Center;
            PositionYNUD.ValueChanged += PositionYNUD_ValueChanged;
            //
            // PositionZNUDL
            //
            PositionZNUDL.AutoSize = true;
            PositionZNUDL.ForeColor = Color.FromArgb(220, 220, 220);
            PositionZNUDL.Location = new Point(11, 86);
            PositionZNUDL.Margin = new Padding(4, 0, 4, 0);
            PositionZNUDL.Name = "PositionZNUDL";
            PositionZNUDL.TabIndex = 14;
            PositionZNUDL.Text = "Position Z";
            //
            // PositionZNUD
            //
            PositionZNUD.BackColor = Color.FromArgb(60, 63, 65);
            PositionZNUD.DecimalPlaces = 6;
            PositionZNUD.ForeColor = SystemColors.Control;
            PositionZNUD.Location = new Point(190, 83);
            PositionZNUD.Margin = new Padding(4, 3, 4, 3);
            PositionZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionZNUD.Name = "PositionZNUD";
            PositionZNUD.Size = new Size(230, 23);
            PositionZNUD.TabIndex = 15;
            PositionZNUD.TextAlign = HorizontalAlignment.Center;
            PositionZNUD.ValueChanged += PositionZNUD_ValueChanged;
            //
            // RotationXNUDL
            //
            RotationXNUDL.AutoSize = true;
            RotationXNUDL.ForeColor = Color.FromArgb(220, 220, 220);
            RotationXNUDL.Location = new Point(11, 115);
            RotationXNUDL.Margin = new Padding(4, 0, 4, 0);
            RotationXNUDL.Name = "RotationXNUDL";
            RotationXNUDL.TabIndex = 16;
            RotationXNUDL.Text = "Rotation X (above ground)";
            //
            // RotationXNUD
            //
            RotationXNUD.BackColor = Color.FromArgb(60, 63, 65);
            RotationXNUD.DecimalPlaces = 3;
            RotationXNUD.ForeColor = SystemColors.Control;
            RotationXNUD.Location = new Point(190, 112);
            RotationXNUD.Margin = new Padding(4, 3, 4, 3);
            RotationXNUD.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            RotationXNUD.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            RotationXNUD.Name = "RotationXNUD";
            RotationXNUD.Size = new Size(230, 23);
            RotationXNUD.TabIndex = 17;
            RotationXNUD.TextAlign = HorizontalAlignment.Center;
            RotationXNUD.ValueChanged += RotationXNUD_ValueChanged;
            //
            // RotationYNUDL
            //
            RotationYNUDL.AutoSize = true;
            RotationYNUDL.ForeColor = Color.FromArgb(220, 220, 220);
            RotationYNUDL.Location = new Point(11, 144);
            RotationYNUDL.Margin = new Padding(4, 0, 4, 0);
            RotationYNUDL.Name = "RotationYNUDL";
            RotationYNUDL.TabIndex = 18;
            RotationYNUDL.Text = "Rotation Y";
            //
            // RotationYNUD
            //
            RotationYNUD.BackColor = Color.FromArgb(60, 63, 65);
            RotationYNUD.DecimalPlaces = 3;
            RotationYNUD.ForeColor = SystemColors.Control;
            RotationYNUD.Location = new Point(190, 141);
            RotationYNUD.Margin = new Padding(4, 3, 4, 3);
            RotationYNUD.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            RotationYNUD.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            RotationYNUD.Name = "RotationYNUD";
            RotationYNUD.Size = new Size(230, 23);
            RotationYNUD.TabIndex = 19;
            RotationYNUD.TextAlign = HorizontalAlignment.Center;
            RotationYNUD.ValueChanged += RotationYNUD_ValueChanged;
            //
            // RotationZNUDL
            //
            RotationZNUDL.AutoSize = true;
            RotationZNUDL.ForeColor = Color.FromArgb(220, 220, 220);
            RotationZNUDL.Location = new Point(11, 173);
            RotationZNUDL.Margin = new Padding(4, 0, 4, 0);
            RotationZNUDL.Name = "RotationZNUDL";
            RotationZNUDL.TabIndex = 20;
            RotationZNUDL.Text = "Rotation Z";
            //
            // RotationZNUD
            //
            RotationZNUD.BackColor = Color.FromArgb(60, 63, 65);
            RotationZNUD.DecimalPlaces = 3;
            RotationZNUD.ForeColor = SystemColors.Control;
            RotationZNUD.Location = new Point(190, 170);
            RotationZNUD.Margin = new Padding(4, 3, 4, 3);
            RotationZNUD.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            RotationZNUD.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            RotationZNUD.Name = "RotationZNUD";
            RotationZNUD.Size = new Size(230, 23);
            RotationZNUD.TabIndex = 21;
            RotationZNUD.TextAlign = HorizontalAlignment.Center;
            RotationZNUD.ValueChanged += RotationZNUD_ValueChanged;
            //
            // CapareTreasureStashControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 63, 65);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            ForeColor = SystemColors.Control;
            Name = "CapareTreasureStashControl";
            Size = new Size(435, 420);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TriggerRadiusNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)PositionXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)PositionYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)PositionZNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)RotationXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)RotationYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)RotationZNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label StashNameTBL;
        private TextBox StashNameTB;
        private Label DescriptionTBL;
        private TextBox DescriptionTB;
        private Label ContainerTypeTBL;
        private TextBox ContainerTypeTB;
        private Label IsUndergroundCBL;
        private CheckBox IsUndergroundCB;
        private Label TriggerRadiusNUDL;
        private NumericUpDown TriggerRadiusNUD;
        private GroupBox groupBox2;
        private Label PositionXNUDL;
        private NumericUpDown PositionXNUD;
        private Label PositionYNUDL;
        private NumericUpDown PositionYNUD;
        private Label PositionZNUDL;
        private NumericUpDown PositionZNUD;
        private Label RotationXNUDL;
        private NumericUpDown RotationXNUD;
        private Label RotationYNUDL;
        private NumericUpDown RotationYNUD;
        private Label RotationZNUDL;
        private NumericUpDown RotationZNUD;
    }
}
