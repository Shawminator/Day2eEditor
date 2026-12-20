namespace CaparePlugin
{
    partial class CapareKeyCardLootControl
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
            SpawnLootOnInitCBL = new Label();
            SpawnLootOnInitCB = new Day2eEditor.DarkCheckBox();
            NumberOfLootPointsNUDL = new Label();
            NumberOfLootPointsNUD = new Day2eEditor.DarkNumericUpDown();
            SpawnSpecificLootCBL = new Label();
            SpawnSpecificLootCB = new Day2eEditor.DarkCheckBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumberOfLootPointsNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(SpawnLootOnInitCBL);
            groupBox1.Controls.Add(SpawnLootOnInitCB);
            groupBox1.Controls.Add(NumberOfLootPointsNUDL);
            groupBox1.Controls.Add(NumberOfLootPointsNUD);
            groupBox1.Controls.Add(SpawnSpecificLootCBL);
            groupBox1.Controls.Add(SpawnSpecificLootCB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 116);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Loot";
            //
            // SpawnLootOnInitCBL
            //
            SpawnLootOnInitCBL.AutoSize = true;
            SpawnLootOnInitCBL.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnLootOnInitCBL.Location = new Point(11, 25);
            SpawnLootOnInitCBL.Margin = new Padding(4, 0, 4, 0);
            SpawnLootOnInitCBL.Name = "SpawnLootOnInitCBL";
            SpawnLootOnInitCBL.TabIndex = 0;
            SpawnLootOnInitCBL.Text = "Spawn Loot On Init";
            //
            // SpawnLootOnInitCB
            //
            SpawnLootOnInitCB.AutoSize = true;
            SpawnLootOnInitCB.Location = new Point(190, 25);
            SpawnLootOnInitCB.Margin = new Padding(4, 3, 4, 3);
            SpawnLootOnInitCB.Name = "SpawnLootOnInitCB";
            SpawnLootOnInitCB.Size = new Size(15, 14);
            SpawnLootOnInitCB.TabIndex = 1;
            SpawnLootOnInitCB.CheckedChanged += SpawnLootOnInitCB_CheckedChanged;
            //
            // NumberOfLootPointsNUDL
            //
            NumberOfLootPointsNUDL.AutoSize = true;
            NumberOfLootPointsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            NumberOfLootPointsNUDL.Location = new Point(11, 57);
            NumberOfLootPointsNUDL.Margin = new Padding(4, 0, 4, 0);
            NumberOfLootPointsNUDL.Name = "NumberOfLootPointsNUDL";
            NumberOfLootPointsNUDL.TabIndex = 2;
            NumberOfLootPointsNUDL.Text = "Number Of Loot Points";
            //
            // NumberOfLootPointsNUD
            //
            NumberOfLootPointsNUD.BackColor = Color.FromArgb(56, 56, 56);
            NumberOfLootPointsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            NumberOfLootPointsNUD.Location = new Point(190, 54);
            NumberOfLootPointsNUD.Margin = new Padding(4, 3, 4, 3);
            NumberOfLootPointsNUD.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            NumberOfLootPointsNUD.BorderStyle = BorderStyle.FixedSingle;
            NumberOfLootPointsNUD.Name = "NumberOfLootPointsNUD";
            NumberOfLootPointsNUD.Size = new Size(230, 23);
            NumberOfLootPointsNUD.TabIndex = 3;
            NumberOfLootPointsNUD.TextAlign = HorizontalAlignment.Center;
            NumberOfLootPointsNUD.ValueChanged += NumberOfLootPointsNUD_ValueChanged;
            //
            // SpawnSpecificLootCBL
            //
            SpawnSpecificLootCBL.AutoSize = true;
            SpawnSpecificLootCBL.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnSpecificLootCBL.Location = new Point(11, 83);
            SpawnSpecificLootCBL.Margin = new Padding(4, 0, 4, 0);
            SpawnSpecificLootCBL.Name = "SpawnSpecificLootCBL";
            SpawnSpecificLootCBL.TabIndex = 4;
            SpawnSpecificLootCBL.Text = "Spawn Specific Loot";
            //
            // SpawnSpecificLootCB
            //
            SpawnSpecificLootCB.AutoSize = true;
            SpawnSpecificLootCB.Location = new Point(190, 83);
            SpawnSpecificLootCB.Margin = new Padding(4, 3, 4, 3);
            SpawnSpecificLootCB.Name = "SpawnSpecificLootCB";
            SpawnSpecificLootCB.Size = new Size(15, 14);
            SpawnSpecificLootCB.TabIndex = 5;
            SpawnSpecificLootCB.CheckedChanged += SpawnSpecificLootCB_CheckedChanged;
            //
            // CapareKeyCardLootControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareKeyCardLootControl";
            Size = new Size(435, 116);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumberOfLootPointsNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label SpawnLootOnInitCBL;
        private Day2eEditor.DarkCheckBox SpawnLootOnInitCB;
        private Label NumberOfLootPointsNUDL;
        private Day2eEditor.DarkNumericUpDown NumberOfLootPointsNUD;
        private Label SpawnSpecificLootCBL;
        private Day2eEditor.DarkCheckBox SpawnSpecificLootCB;
    }
}
