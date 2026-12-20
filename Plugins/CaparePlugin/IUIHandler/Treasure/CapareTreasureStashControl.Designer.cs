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
            groupBox1 = new Day2eEditor.DarkGroupBox();
            StashNameTBL = new Label();
            StashNameTB = new Day2eEditor.DarkTextBox();
            DescriptionTBL = new Label();
            DescriptionTB = new Day2eEditor.DarkTextBox();
            ContainerTypeTBL = new Label();
            ContainerTypeTB = new Day2eEditor.DarkTextBox();
            IsUndergroundCBL = new Label();
            IsUndergroundCB = new Day2eEditor.DarkCheckBox();
            TriggerRadiusNUDL = new Label();
            TriggerRadiusNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox2 = new Day2eEditor.DarkGroupBox();
            PositionXNUDL = new Label();
            PositionXNUD = new Day2eEditor.DarkNumericUpDown();
            PositionYNUDL = new Label();
            PositionYNUD = new Day2eEditor.DarkNumericUpDown();
            PositionZNUDL = new Label();
            PositionZNUD = new Day2eEditor.DarkNumericUpDown();
            RotationXNUDL = new Label();
            RotationXNUD = new Day2eEditor.DarkNumericUpDown();
            RotationYNUDL = new Label();
            RotationYNUD = new Day2eEditor.DarkNumericUpDown();
            RotationZNUDL = new Label();
            RotationZNUD = new Day2eEditor.DarkNumericUpDown();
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
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 223);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Stash";
            //
            // StashNameTBL
            //
            StashNameTBL.AutoSize = true;
            StashNameTBL.ForeColor = Color.FromArgb(230, 230, 230);
            StashNameTBL.Location = new Point(11, 40);
            StashNameTBL.Margin = new Padding(4, 0, 4, 0);
            StashNameTBL.Name = "StashNameTBL";
            StashNameTBL.TabIndex = 0;
            StashNameTBL.Text = "Stash Name (photo / document)";
            //
            // StashNameTB
            //
            StashNameTB.BackColor = Color.FromArgb(56, 56, 56);
            StashNameTB.BorderStyle = BorderStyle.FixedSingle;
            StashNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            StashNameTB.Location = new Point(190, 37);
            StashNameTB.Margin = new Padding(4, 3, 4, 3);
            StashNameTB.Name = "StashNameTB";
            StashNameTB.Size = new Size(230, 23);
            StashNameTB.TabIndex = 1;
            StashNameTB.TextChanged += StashNameTB_TextChanged;
            //
            // DescriptionTBL
            //
            DescriptionTBL.AutoSize = true;
            DescriptionTBL.ForeColor = Color.FromArgb(230, 230, 230);
            DescriptionTBL.Location = new Point(11, 69);
            DescriptionTBL.Margin = new Padding(4, 0, 4, 0);
            DescriptionTBL.Name = "DescriptionTBL";
            DescriptionTBL.TabIndex = 2;
            DescriptionTBL.Text = "Description (clue)";
            //
            // DescriptionTB
            //
            DescriptionTB.BackColor = Color.FromArgb(56, 56, 56);
            DescriptionTB.BorderStyle = BorderStyle.FixedSingle;
            DescriptionTB.ForeColor = Color.FromArgb(230, 230, 230);
            DescriptionTB.Location = new Point(190, 66);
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
            ContainerTypeTBL.ForeColor = Color.FromArgb(230, 230, 230);
            ContainerTypeTBL.Location = new Point(11, 135);
            ContainerTypeTBL.Margin = new Padding(4, 0, 4, 0);
            ContainerTypeTBL.Name = "ContainerTypeTBL";
            ContainerTypeTBL.TabIndex = 4;
            ContainerTypeTBL.Text = "Container Type";
            //
            // ContainerTypeTB
            //
            ContainerTypeTB.BackColor = Color.FromArgb(56, 56, 56);
            ContainerTypeTB.BorderStyle = BorderStyle.FixedSingle;
            ContainerTypeTB.ForeColor = Color.FromArgb(230, 230, 230);
            ContainerTypeTB.Location = new Point(190, 132);
            ContainerTypeTB.Margin = new Padding(4, 3, 4, 3);
            ContainerTypeTB.Name = "ContainerTypeTB";
            ContainerTypeTB.Size = new Size(230, 23);
            ContainerTypeTB.TabIndex = 5;
            ContainerTypeTB.TextChanged += ContainerTypeTB_TextChanged;
            //
            // IsUndergroundCBL
            //
            IsUndergroundCBL.AutoSize = true;
            IsUndergroundCBL.ForeColor = Color.FromArgb(230, 230, 230);
            IsUndergroundCBL.Location = new Point(11, 161);
            IsUndergroundCBL.Margin = new Padding(4, 0, 4, 0);
            IsUndergroundCBL.Name = "IsUndergroundCBL";
            IsUndergroundCBL.TabIndex = 6;
            IsUndergroundCBL.Text = "Is Underground";
            //
            // IsUndergroundCB
            //
            IsUndergroundCB.AutoSize = true;
            IsUndergroundCB.Location = new Point(190, 161);
            IsUndergroundCB.Margin = new Padding(4, 3, 4, 3);
            IsUndergroundCB.Name = "IsUndergroundCB";
            IsUndergroundCB.Size = new Size(15, 14);
            IsUndergroundCB.TabIndex = 7;
            IsUndergroundCB.CheckedChanged += IsUndergroundCB_CheckedChanged;
            //
            // TriggerRadiusNUDL
            //
            TriggerRadiusNUDL.AutoSize = true;
            TriggerRadiusNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            TriggerRadiusNUDL.Location = new Point(11, 193);
            TriggerRadiusNUDL.Margin = new Padding(4, 0, 4, 0);
            TriggerRadiusNUDL.Name = "TriggerRadiusNUDL";
            TriggerRadiusNUDL.TabIndex = 8;
            TriggerRadiusNUDL.Text = "Trigger Radius";
            //
            // TriggerRadiusNUD
            //
            TriggerRadiusNUD.BackColor = Color.FromArgb(56, 56, 56);
            TriggerRadiusNUD.DecimalPlaces = 2;
            TriggerRadiusNUD.ForeColor = Color.FromArgb(230, 230, 230);
            TriggerRadiusNUD.Location = new Point(190, 190);
            TriggerRadiusNUD.Margin = new Padding(4, 3, 4, 3);
            TriggerRadiusNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            TriggerRadiusNUD.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            TriggerRadiusNUD.BorderStyle = BorderStyle.None;
            TriggerRadiusNUD.TextAlign = HorizontalAlignment.Right;
            TriggerRadiusNUD.Name = "TriggerRadiusNUD";
            TriggerRadiusNUD.Size = new Size(230, 23);
            TriggerRadiusNUD.TabIndex = 9;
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
            groupBox2.Location = new Point(0, 229);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(435, 215);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Position";
            //
            // PositionXNUDL
            //
            PositionXNUDL.AutoSize = true;
            PositionXNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            PositionXNUDL.Location = new Point(11, 40);
            PositionXNUDL.Margin = new Padding(4, 0, 4, 0);
            PositionXNUDL.Name = "PositionXNUDL";
            PositionXNUDL.TabIndex = 10;
            PositionXNUDL.Text = "Position X";
            //
            // PositionXNUD
            //
            PositionXNUD.BackColor = Color.FromArgb(56, 56, 56);
            PositionXNUD.DecimalPlaces = 6;
            PositionXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            PositionXNUD.Location = new Point(190, 37);
            PositionXNUD.Margin = new Padding(4, 3, 4, 3);
            PositionXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionXNUD.BorderStyle = BorderStyle.None;
            PositionXNUD.TextAlign = HorizontalAlignment.Right;
            PositionXNUD.Name = "PositionXNUD";
            PositionXNUD.Size = new Size(230, 23);
            PositionXNUD.TabIndex = 11;
            PositionXNUD.ValueChanged += PositionXNUD_ValueChanged;
            //
            // PositionYNUDL
            //
            PositionYNUDL.AutoSize = true;
            PositionYNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            PositionYNUDL.Location = new Point(11, 69);
            PositionYNUDL.Margin = new Padding(4, 0, 4, 0);
            PositionYNUDL.Name = "PositionYNUDL";
            PositionYNUDL.TabIndex = 12;
            PositionYNUDL.Text = "Position Y";
            //
            // PositionYNUD
            //
            PositionYNUD.BackColor = Color.FromArgb(56, 56, 56);
            PositionYNUD.DecimalPlaces = 6;
            PositionYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            PositionYNUD.Location = new Point(190, 66);
            PositionYNUD.Margin = new Padding(4, 3, 4, 3);
            PositionYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionYNUD.BorderStyle = BorderStyle.None;
            PositionYNUD.TextAlign = HorizontalAlignment.Right;
            PositionYNUD.Name = "PositionYNUD";
            PositionYNUD.Size = new Size(230, 23);
            PositionYNUD.TabIndex = 13;
            PositionYNUD.ValueChanged += PositionYNUD_ValueChanged;
            //
            // PositionZNUDL
            //
            PositionZNUDL.AutoSize = true;
            PositionZNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            PositionZNUDL.Location = new Point(11, 98);
            PositionZNUDL.Margin = new Padding(4, 0, 4, 0);
            PositionZNUDL.Name = "PositionZNUDL";
            PositionZNUDL.TabIndex = 14;
            PositionZNUDL.Text = "Position Z";
            //
            // PositionZNUD
            //
            PositionZNUD.BackColor = Color.FromArgb(56, 56, 56);
            PositionZNUD.DecimalPlaces = 6;
            PositionZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            PositionZNUD.Location = new Point(190, 95);
            PositionZNUD.Margin = new Padding(4, 3, 4, 3);
            PositionZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PositionZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            PositionZNUD.BorderStyle = BorderStyle.None;
            PositionZNUD.TextAlign = HorizontalAlignment.Right;
            PositionZNUD.Name = "PositionZNUD";
            PositionZNUD.Size = new Size(230, 23);
            PositionZNUD.TabIndex = 15;
            PositionZNUD.ValueChanged += PositionZNUD_ValueChanged;
            //
            // RotationXNUDL
            //
            RotationXNUDL.AutoSize = true;
            RotationXNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            RotationXNUDL.Location = new Point(11, 127);
            RotationXNUDL.Margin = new Padding(4, 0, 4, 0);
            RotationXNUDL.Name = "RotationXNUDL";
            RotationXNUDL.TabIndex = 16;
            RotationXNUDL.Text = "Rotation X (above ground)";
            //
            // RotationXNUD
            //
            RotationXNUD.BackColor = Color.FromArgb(56, 56, 56);
            RotationXNUD.DecimalPlaces = 3;
            RotationXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RotationXNUD.Location = new Point(190, 124);
            RotationXNUD.Margin = new Padding(4, 3, 4, 3);
            RotationXNUD.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            RotationXNUD.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            RotationXNUD.BorderStyle = BorderStyle.None;
            RotationXNUD.TextAlign = HorizontalAlignment.Right;
            RotationXNUD.Name = "RotationXNUD";
            RotationXNUD.Size = new Size(230, 23);
            RotationXNUD.TabIndex = 17;
            RotationXNUD.ValueChanged += RotationXNUD_ValueChanged;
            //
            // RotationYNUDL
            //
            RotationYNUDL.AutoSize = true;
            RotationYNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            RotationYNUDL.Location = new Point(11, 156);
            RotationYNUDL.Margin = new Padding(4, 0, 4, 0);
            RotationYNUDL.Name = "RotationYNUDL";
            RotationYNUDL.TabIndex = 18;
            RotationYNUDL.Text = "Rotation Y";
            //
            // RotationYNUD
            //
            RotationYNUD.BackColor = Color.FromArgb(56, 56, 56);
            RotationYNUD.DecimalPlaces = 3;
            RotationYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RotationYNUD.Location = new Point(190, 153);
            RotationYNUD.Margin = new Padding(4, 3, 4, 3);
            RotationYNUD.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            RotationYNUD.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            RotationYNUD.BorderStyle = BorderStyle.None;
            RotationYNUD.TextAlign = HorizontalAlignment.Right;
            RotationYNUD.Name = "RotationYNUD";
            RotationYNUD.Size = new Size(230, 23);
            RotationYNUD.TabIndex = 19;
            RotationYNUD.ValueChanged += RotationYNUD_ValueChanged;
            //
            // RotationZNUDL
            //
            RotationZNUDL.AutoSize = true;
            RotationZNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            RotationZNUDL.Location = new Point(11, 185);
            RotationZNUDL.Margin = new Padding(4, 0, 4, 0);
            RotationZNUDL.Name = "RotationZNUDL";
            RotationZNUDL.TabIndex = 20;
            RotationZNUDL.Text = "Rotation Z";
            //
            // RotationZNUD
            //
            RotationZNUD.BackColor = Color.FromArgb(56, 56, 56);
            RotationZNUD.DecimalPlaces = 3;
            RotationZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RotationZNUD.Location = new Point(190, 182);
            RotationZNUD.Margin = new Padding(4, 3, 4, 3);
            RotationZNUD.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            RotationZNUD.Minimum = new decimal(new int[] { 360, 0, 0, int.MinValue });
            RotationZNUD.BorderStyle = BorderStyle.None;
            RotationZNUD.TextAlign = HorizontalAlignment.Right;
            RotationZNUD.Name = "RotationZNUD";
            RotationZNUD.Size = new Size(230, 23);
            RotationZNUD.TabIndex = 21;
            RotationZNUD.ValueChanged += RotationZNUD_ValueChanged;
            //
            // CapareTreasureStashControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareTreasureStashControl";
            Size = new Size(435, 444);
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

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label StashNameTBL;
        private Day2eEditor.DarkTextBox StashNameTB;
        private Label DescriptionTBL;
        private Day2eEditor.DarkTextBox DescriptionTB;
        private Label ContainerTypeTBL;
        private Day2eEditor.DarkTextBox ContainerTypeTB;
        private Label IsUndergroundCBL;
        private Day2eEditor.DarkCheckBox IsUndergroundCB;
        private Label TriggerRadiusNUDL;
        private Day2eEditor.DarkNumericUpDown TriggerRadiusNUD;
        private Day2eEditor.DarkGroupBox groupBox2;
        private Label PositionXNUDL;
        private Day2eEditor.DarkNumericUpDown PositionXNUD;
        private Label PositionYNUDL;
        private Day2eEditor.DarkNumericUpDown PositionYNUD;
        private Label PositionZNUDL;
        private Day2eEditor.DarkNumericUpDown PositionZNUD;
        private Label RotationXNUDL;
        private Day2eEditor.DarkNumericUpDown RotationXNUD;
        private Label RotationYNUDL;
        private Day2eEditor.DarkNumericUpDown RotationYNUD;
        private Label RotationZNUDL;
        private Day2eEditor.DarkNumericUpDown RotationZNUD;
    }
}
