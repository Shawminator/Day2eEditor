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
            groupBox1 = new Day2eEditor.DarkGroupBox();
            UseAlarmCBL = new Label();
            UseAlarmCB = new Day2eEditor.DarkCheckBox();
            AlarmSoundTBL = new Label();
            AlarmSoundTB = new Day2eEditor.DarkTextBox();
            AlarmMapwideCBL = new Label();
            AlarmMapwideCB = new Day2eEditor.DarkCheckBox();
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
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 128);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Alarm";
            //
            // UseAlarmCBL
            //
            UseAlarmCBL.AutoSize = true;
            UseAlarmCBL.ForeColor = Color.FromArgb(230, 230, 230);
            UseAlarmCBL.Location = new Point(11, 37);
            UseAlarmCBL.Margin = new Padding(4, 0, 4, 0);
            UseAlarmCBL.Name = "UseAlarmCBL";
            UseAlarmCBL.TabIndex = 0;
            UseAlarmCBL.Text = "Use Alarm";
            //
            // UseAlarmCB
            //
            UseAlarmCB.AutoSize = true;
            UseAlarmCB.Location = new Point(190, 37);
            UseAlarmCB.Margin = new Padding(4, 3, 4, 3);
            UseAlarmCB.Name = "UseAlarmCB";
            UseAlarmCB.Size = new Size(15, 14);
            UseAlarmCB.TabIndex = 1;
            UseAlarmCB.CheckedChanged += UseAlarmCB_CheckedChanged;
            //
            // AlarmSoundTBL
            //
            AlarmSoundTBL.AutoSize = true;
            AlarmSoundTBL.ForeColor = Color.FromArgb(230, 230, 230);
            AlarmSoundTBL.Location = new Point(11, 69);
            AlarmSoundTBL.Margin = new Padding(4, 0, 4, 0);
            AlarmSoundTBL.Name = "AlarmSoundTBL";
            AlarmSoundTBL.TabIndex = 2;
            AlarmSoundTBL.Text = "Alarm Sound";
            //
            // AlarmSoundTB
            //
            AlarmSoundTB.BackColor = Color.FromArgb(56, 56, 56);
            AlarmSoundTB.BorderStyle = BorderStyle.FixedSingle;
            AlarmSoundTB.ForeColor = Color.FromArgb(230, 230, 230);
            AlarmSoundTB.Location = new Point(190, 66);
            AlarmSoundTB.Margin = new Padding(4, 3, 4, 3);
            AlarmSoundTB.Name = "AlarmSoundTB";
            AlarmSoundTB.Size = new Size(230, 23);
            AlarmSoundTB.TabIndex = 3;
            AlarmSoundTB.TextChanged += AlarmSoundTB_TextChanged;
            //
            // AlarmMapwideCBL
            //
            AlarmMapwideCBL.AutoSize = true;
            AlarmMapwideCBL.ForeColor = Color.FromArgb(230, 230, 230);
            AlarmMapwideCBL.Location = new Point(11, 95);
            AlarmMapwideCBL.Margin = new Padding(4, 0, 4, 0);
            AlarmMapwideCBL.Name = "AlarmMapwideCBL";
            AlarmMapwideCBL.TabIndex = 4;
            AlarmMapwideCBL.Text = "Alarm Mapwide";
            //
            // AlarmMapwideCB
            //
            AlarmMapwideCB.AutoSize = true;
            AlarmMapwideCB.Location = new Point(190, 95);
            AlarmMapwideCB.Margin = new Padding(4, 3, 4, 3);
            AlarmMapwideCB.Name = "AlarmMapwideCB";
            AlarmMapwideCB.Size = new Size(15, 14);
            AlarmMapwideCB.TabIndex = 5;
            AlarmMapwideCB.CheckedChanged += AlarmMapwideCB_CheckedChanged;
            //
            // CapareKeyCardAlarmControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareKeyCardAlarmControl";
            Size = new Size(435, 128);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label UseAlarmCBL;
        private Day2eEditor.DarkCheckBox UseAlarmCB;
        private Label AlarmSoundTBL;
        private Day2eEditor.DarkTextBox AlarmSoundTB;
        private Label AlarmMapwideCBL;
        private Day2eEditor.DarkCheckBox AlarmMapwideCB;
    }
}
