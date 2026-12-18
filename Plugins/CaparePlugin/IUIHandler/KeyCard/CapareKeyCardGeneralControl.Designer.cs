namespace CaparePlugin
{
    partial class CapareKeyCardGeneralControl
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
            LockedDoorsEnabledL = new Label();
            LockedDoorsEnabledCB = new CheckBox();
            AdminToolsEnabledL = new Label();
            AdminToolsEnabledCB = new CheckBox();
            LogDoorOpensL = new Label();
            LogDoorOpensCB = new CheckBox();
            groupBox1.SuspendLayout();

            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(LockedDoorsEnabledL);
            groupBox1.Controls.Add(LockedDoorsEnabledCB);
            groupBox1.Controls.Add(AdminToolsEnabledL);
            groupBox1.Controls.Add(AdminToolsEnabledCB);
            groupBox1.Controls.Add(LogDoorOpensL);
            groupBox1.Controls.Add(LogDoorOpensCB);
            groupBox1.ForeColor = SystemColors.Control;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 115);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "General";
            //
            // LockedDoorsEnabledL
            //
            LockedDoorsEnabledL.AutoSize = true;
            LockedDoorsEnabledL.ForeColor = Color.FromArgb(220, 220, 220);
            LockedDoorsEnabledL.Location = new Point(11, 25);
            LockedDoorsEnabledL.Margin = new Padding(4, 0, 4, 0);
            LockedDoorsEnabledL.Name = "LockedDoorsEnabledL";
            LockedDoorsEnabledL.Size = new Size(140, 15);
            LockedDoorsEnabledL.TabIndex = 0;
            LockedDoorsEnabledL.Text = "Locked Doors Enabled";
            //
            // LockedDoorsEnabledCB
            //
            LockedDoorsEnabledCB.AutoSize = true;
            LockedDoorsEnabledCB.Location = new Point(190, 25);
            LockedDoorsEnabledCB.Margin = new Padding(4, 3, 4, 3);
            LockedDoorsEnabledCB.Name = "LockedDoorsEnabledCB";
            LockedDoorsEnabledCB.Size = new Size(15, 14);
            LockedDoorsEnabledCB.TabIndex = 1;
            LockedDoorsEnabledCB.UseVisualStyleBackColor = true;
            LockedDoorsEnabledCB.CheckedChanged += LockedDoorsEnabledCB_CheckedChanged;
            //
            // AdminToolsEnabledL
            //
            AdminToolsEnabledL.AutoSize = true;
            AdminToolsEnabledL.ForeColor = Color.FromArgb(220, 220, 220);
            AdminToolsEnabledL.Location = new Point(11, 54);
            AdminToolsEnabledL.Margin = new Padding(4, 0, 4, 0);
            AdminToolsEnabledL.Name = "AdminToolsEnabledL";
            AdminToolsEnabledL.Size = new Size(126, 15);
            AdminToolsEnabledL.TabIndex = 2;
            AdminToolsEnabledL.Text = "Admin Tools Enabled";
            //
            // AdminToolsEnabledCB
            //
            AdminToolsEnabledCB.AutoSize = true;
            AdminToolsEnabledCB.Location = new Point(190, 54);
            AdminToolsEnabledCB.Margin = new Padding(4, 3, 4, 3);
            AdminToolsEnabledCB.Name = "AdminToolsEnabledCB";
            AdminToolsEnabledCB.Size = new Size(15, 14);
            AdminToolsEnabledCB.TabIndex = 3;
            AdminToolsEnabledCB.UseVisualStyleBackColor = true;
            AdminToolsEnabledCB.CheckedChanged += AdminToolsEnabledCB_CheckedChanged;
            //
            // LogDoorOpensL
            //
            LogDoorOpensL.AutoSize = true;
            LogDoorOpensL.ForeColor = Color.FromArgb(220, 220, 220);
            LogDoorOpensL.Location = new Point(11, 83);
            LogDoorOpensL.Margin = new Padding(4, 0, 4, 0);
            LogDoorOpensL.Name = "LogDoorOpensL";
            LogDoorOpensL.Size = new Size(147, 15);
            LogDoorOpensL.TabIndex = 4;
            LogDoorOpensL.Text = "Log Door Opens";
            //
            // LogDoorOpensCB
            //
            LogDoorOpensCB.AutoSize = true;
            LogDoorOpensCB.Location = new Point(190, 83);
            LogDoorOpensCB.Margin = new Padding(4, 3, 4, 3);
            LogDoorOpensCB.Name = "LogDoorOpensCB";
            LogDoorOpensCB.Size = new Size(15, 14);
            LogDoorOpensCB.TabIndex = 5;
            LogDoorOpensCB.UseVisualStyleBackColor = true;
            LogDoorOpensCB.CheckedChanged += LogDoorOpensCB_CheckedChanged;
            //
            // CapareKeyCardGeneralControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 63, 65);
            Controls.Add(groupBox1);
            ForeColor = SystemColors.Control;
            Name = "CapareKeyCardGeneralControl";
            Size = new Size(435, 121);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();

            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label LockedDoorsEnabledL;
        private CheckBox LockedDoorsEnabledCB;
        private Label AdminToolsEnabledL;
        private CheckBox AdminToolsEnabledCB;
        private Label LogDoorOpensL;
        private CheckBox LogDoorOpensCB;
    }
}
