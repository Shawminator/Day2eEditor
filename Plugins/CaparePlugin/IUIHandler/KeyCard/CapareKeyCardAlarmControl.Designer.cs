namespace CaparePlugin
{
    partial class CapareKeyCardAlarmControl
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
            UseAlarmCBL = new Label();
            UseAlarmCB = new CheckBox();
            AlarmSoundTBL = new Label();
            AlarmSoundTB = new TextBox();
            AlarmMapwideCBL = new Label();
            AlarmMapwideCB = new CheckBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(UseAlarmCBL);
            groupBox1.Controls.Add(UseAlarmCB);
            groupBox1.Controls.Add(AlarmSoundTBL);
            groupBox1.Controls.Add(AlarmSoundTB);
            groupBox1.Controls.Add(AlarmMapwideCBL);
            groupBox1.Controls.Add(AlarmMapwideCB);
            groupBox1.ForeColor = SystemColors.Control;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 116);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Alarm";
            //
            // UseAlarmCBL
            //
            UseAlarmCBL.AutoSize = true;
            UseAlarmCBL.ForeColor = Color.FromArgb(220, 220, 220);
            UseAlarmCBL.Location = new Point(11, 25);
            UseAlarmCBL.Margin = new Padding(4, 0, 4, 0);
            UseAlarmCBL.Name = "UseAlarmCBL";
            UseAlarmCBL.TabIndex = 0;
            UseAlarmCBL.Text = "Use Alarm";
            //
            // UseAlarmCB
            //
            UseAlarmCB.AutoSize = true;
            UseAlarmCB.Location = new Point(190, 25);
            UseAlarmCB.Margin = new Padding(4, 3, 4, 3);
            UseAlarmCB.Name = "UseAlarmCB";
            UseAlarmCB.Size = new Size(15, 14);
            UseAlarmCB.TabIndex = 1;
            UseAlarmCB.UseVisualStyleBackColor = true;
            UseAlarmCB.CheckedChanged += UseAlarmCB_CheckedChanged;
            //
            // AlarmSoundTBL
            //
            AlarmSoundTBL.AutoSize = true;
            AlarmSoundTBL.ForeColor = Color.FromArgb(220, 220, 220);
            AlarmSoundTBL.Location = new Point(11, 57);
            AlarmSoundTBL.Margin = new Padding(4, 0, 4, 0);
            AlarmSoundTBL.Name = "AlarmSoundTBL";
            AlarmSoundTBL.TabIndex = 2;
            AlarmSoundTBL.Text = "Alarm Sound";
            //
            // AlarmSoundTB
            //
            AlarmSoundTB.BackColor = Color.FromArgb(60, 63, 65);
            AlarmSoundTB.BorderStyle = BorderStyle.FixedSingle;
            AlarmSoundTB.ForeColor = SystemColors.Control;
            AlarmSoundTB.Location = new Point(190, 54);
            AlarmSoundTB.Margin = new Padding(4, 3, 4, 3);
            AlarmSoundTB.Name = "AlarmSoundTB";
            AlarmSoundTB.Size = new Size(230, 23);
            AlarmSoundTB.TabIndex = 3;
            AlarmSoundTB.TextChanged += AlarmSoundTB_TextChanged;
            //
            // AlarmMapwideCBL
            //
            AlarmMapwideCBL.AutoSize = true;
            AlarmMapwideCBL.ForeColor = Color.FromArgb(220, 220, 220);
            AlarmMapwideCBL.Location = new Point(11, 83);
            AlarmMapwideCBL.Margin = new Padding(4, 0, 4, 0);
            AlarmMapwideCBL.Name = "AlarmMapwideCBL";
            AlarmMapwideCBL.TabIndex = 4;
            AlarmMapwideCBL.Text = "Alarm Mapwide";
            //
            // AlarmMapwideCB
            //
            AlarmMapwideCB.AutoSize = true;
            AlarmMapwideCB.Location = new Point(190, 83);
            AlarmMapwideCB.Margin = new Padding(4, 3, 4, 3);
            AlarmMapwideCB.Name = "AlarmMapwideCB";
            AlarmMapwideCB.Size = new Size(15, 14);
            AlarmMapwideCB.TabIndex = 5;
            AlarmMapwideCB.UseVisualStyleBackColor = true;
            AlarmMapwideCB.CheckedChanged += AlarmMapwideCB_CheckedChanged;
            //
            // CapareKeyCardAlarmControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 63, 65);
            Controls.Add(groupBox1);
            ForeColor = SystemColors.Control;
            Name = "CapareKeyCardAlarmControl";
            Size = new Size(435, 116);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label UseAlarmCBL;
        private CheckBox UseAlarmCB;
        private Label AlarmSoundTBL;
        private TextBox AlarmSoundTB;
        private Label AlarmMapwideCBL;
        private CheckBox AlarmMapwideCB;
    }
}
