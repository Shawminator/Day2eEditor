namespace CaparePlugin
{
    partial class CapareKeyCardInfectedControl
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
            SpawnInfectedCBL = new Label();
            SpawnInfectedCB = new CheckBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(SpawnInfectedCBL);
            groupBox1.Controls.Add(SpawnInfectedCB);
            groupBox1.ForeColor = SystemColors.Control;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 58);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Infected";
            //
            // SpawnInfectedCBL
            //
            SpawnInfectedCBL.AutoSize = true;
            SpawnInfectedCBL.ForeColor = Color.FromArgb(220, 220, 220);
            SpawnInfectedCBL.Location = new Point(11, 25);
            SpawnInfectedCBL.Margin = new Padding(4, 0, 4, 0);
            SpawnInfectedCBL.Name = "SpawnInfectedCBL";
            SpawnInfectedCBL.TabIndex = 0;
            SpawnInfectedCBL.Text = "Spawn Infected";
            //
            // SpawnInfectedCB
            //
            SpawnInfectedCB.AutoSize = true;
            SpawnInfectedCB.Location = new Point(190, 25);
            SpawnInfectedCB.Margin = new Padding(4, 3, 4, 3);
            SpawnInfectedCB.Name = "SpawnInfectedCB";
            SpawnInfectedCB.Size = new Size(15, 14);
            SpawnInfectedCB.TabIndex = 1;
            SpawnInfectedCB.UseVisualStyleBackColor = true;
            SpawnInfectedCB.CheckedChanged += SpawnInfectedCB_CheckedChanged;
            //
            // CapareKeyCardInfectedControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 63, 65);
            Controls.Add(groupBox1);
            ForeColor = SystemColors.Control;
            Name = "CapareKeyCardInfectedControl";
            Size = new Size(435, 58);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label SpawnInfectedCBL;
        private CheckBox SpawnInfectedCB;
    }
}
