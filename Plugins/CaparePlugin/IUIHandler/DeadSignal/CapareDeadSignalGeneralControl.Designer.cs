namespace CaparePlugin
{
    partial class CapareDeadSignalGeneralControl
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
            ConfigVersionValueLL = new Label();
            ConfigVersionValueL = new Label();
            DebugLoggingCBL = new Label();
            DebugLoggingCB = new Day2eEditor.DarkCheckBox();
            BroadcastEnabledCBL = new Label();
            BroadcastEnabledCB = new Day2eEditor.DarkCheckBox();
            BlowoutEnabledCBL = new Label();
            BlowoutEnabledCB = new Day2eEditor.DarkCheckBox();
            groupBox2 = new Day2eEditor.DarkGroupBox();
            RunEventManagerCBL = new Label();
            RunEventManagerCB = new Day2eEditor.DarkCheckBox();
            EventWeightNUDL = new Label();
            EventWeightNUD = new Day2eEditor.DarkNumericUpDown();
            EventCooldownSecondsNUDL = new Label();
            EventCooldownSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            RestartIntervalHoursNUDL = new Label();
            RestartIntervalHoursNUD = new Day2eEditor.DarkNumericUpDown();
            MinRealHoursBetweenEventsNUDL = new Label();
            MinRealHoursBetweenEventsNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox3 = new Day2eEditor.DarkGroupBox();
            InitPhaseSecondsNUDL = new Label();
            InitPhaseSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            MidPhaseSecondsNUDL = new Label();
            MidPhaseSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            QuestContainerRefillMinutesNUDL = new Label();
            QuestContainerRefillMinutesNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EventWeightNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EventCooldownSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RestartIntervalHoursNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MinRealHoursBetweenEventsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InitPhaseSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MidPhaseSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)QuestContainerRefillMinutesNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(ConfigVersionValueLL);
            groupBox1.Controls.Add(ConfigVersionValueL);
            groupBox1.Controls.Add(DebugLoggingCBL);
            groupBox1.Controls.Add(DebugLoggingCB);
            groupBox1.Controls.Add(BroadcastEnabledCBL);
            groupBox1.Controls.Add(BroadcastEnabledCB);
            groupBox1.Controls.Add(BlowoutEnabledCBL);
            groupBox1.Controls.Add(BlowoutEnabledCB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 145);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "General";
            //
            // ConfigVersionValueLL
            //
            ConfigVersionValueLL.AutoSize = true;
            ConfigVersionValueLL.ForeColor = Color.FromArgb(230, 230, 230);
            ConfigVersionValueLL.Location = new Point(11, 28);
            ConfigVersionValueLL.Margin = new Padding(4, 0, 4, 0);
            ConfigVersionValueLL.Name = "ConfigVersionValueLL";
            ConfigVersionValueLL.TabIndex = 0;
            ConfigVersionValueLL.Text = "Config Version";
            //
            // ConfigVersionValueL
            //
            ConfigVersionValueL.AutoSize = true;
            ConfigVersionValueL.ForeColor = Color.FromArgb(230, 230, 230);
            ConfigVersionValueL.Location = new Point(190, 28);
            ConfigVersionValueL.Name = "ConfigVersionValueL";
            ConfigVersionValueL.TabIndex = 1;
            //
            // DebugLoggingCBL
            //
            DebugLoggingCBL.AutoSize = true;
            DebugLoggingCBL.ForeColor = Color.FromArgb(230, 230, 230);
            DebugLoggingCBL.Location = new Point(11, 54);
            DebugLoggingCBL.Margin = new Padding(4, 0, 4, 0);
            DebugLoggingCBL.Name = "DebugLoggingCBL";
            DebugLoggingCBL.TabIndex = 2;
            DebugLoggingCBL.Text = "Debug Logging";
            //
            // DebugLoggingCB
            //
            DebugLoggingCB.AutoSize = true;
            DebugLoggingCB.Location = new Point(190, 54);
            DebugLoggingCB.Margin = new Padding(4, 3, 4, 3);
            DebugLoggingCB.Name = "DebugLoggingCB";
            DebugLoggingCB.Size = new Size(15, 14);
            DebugLoggingCB.TabIndex = 3;
            DebugLoggingCB.CheckedChanged += DebugLoggingCB_CheckedChanged;
            //
            // BroadcastEnabledCBL
            //
            BroadcastEnabledCBL.AutoSize = true;
            BroadcastEnabledCBL.ForeColor = Color.FromArgb(230, 230, 230);
            BroadcastEnabledCBL.Location = new Point(11, 83);
            BroadcastEnabledCBL.Margin = new Padding(4, 0, 4, 0);
            BroadcastEnabledCBL.Name = "BroadcastEnabledCBL";
            BroadcastEnabledCBL.TabIndex = 4;
            BroadcastEnabledCBL.Text = "Broadcast Enabled (Stage 1)";
            //
            // BroadcastEnabledCB
            //
            BroadcastEnabledCB.AutoSize = true;
            BroadcastEnabledCB.Location = new Point(190, 83);
            BroadcastEnabledCB.Margin = new Padding(4, 3, 4, 3);
            BroadcastEnabledCB.Name = "BroadcastEnabledCB";
            BroadcastEnabledCB.Size = new Size(15, 14);
            BroadcastEnabledCB.TabIndex = 5;
            BroadcastEnabledCB.CheckedChanged += BroadcastEnabledCB_CheckedChanged;
            //
            // BlowoutEnabledCBL
            //
            BlowoutEnabledCBL.AutoSize = true;
            BlowoutEnabledCBL.ForeColor = Color.FromArgb(230, 230, 230);
            BlowoutEnabledCBL.Location = new Point(11, 112);
            BlowoutEnabledCBL.Margin = new Padding(4, 0, 4, 0);
            BlowoutEnabledCBL.Name = "BlowoutEnabledCBL";
            BlowoutEnabledCBL.TabIndex = 6;
            BlowoutEnabledCBL.Text = "Blowout Enabled";
            //
            // BlowoutEnabledCB
            //
            BlowoutEnabledCB.AutoSize = true;
            BlowoutEnabledCB.Location = new Point(190, 112);
            BlowoutEnabledCB.Margin = new Padding(4, 3, 4, 3);
            BlowoutEnabledCB.Name = "BlowoutEnabledCB";
            BlowoutEnabledCB.Size = new Size(15, 14);
            BlowoutEnabledCB.TabIndex = 7;
            BlowoutEnabledCB.CheckedChanged += BlowoutEnabledCB_CheckedChanged;
            //
            // groupBox2
            //
            groupBox2.Controls.Add(RunEventManagerCBL);
            groupBox2.Controls.Add(RunEventManagerCB);
            groupBox2.Controls.Add(EventWeightNUDL);
            groupBox2.Controls.Add(EventWeightNUD);
            groupBox2.Controls.Add(EventCooldownSecondsNUDL);
            groupBox2.Controls.Add(EventCooldownSecondsNUD);
            groupBox2.Controls.Add(RestartIntervalHoursNUDL);
            groupBox2.Controls.Add(RestartIntervalHoursNUD);
            groupBox2.Controls.Add(MinRealHoursBetweenEventsNUDL);
            groupBox2.Controls.Add(MinRealHoursBetweenEventsNUD);
            groupBox2.Location = new Point(0, 151);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(435, 174);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Event Pool";
            //
            // RunEventManagerCBL
            //
            RunEventManagerCBL.AutoSize = true;
            RunEventManagerCBL.ForeColor = Color.FromArgb(230, 230, 230);
            RunEventManagerCBL.Location = new Point(11, 25);
            RunEventManagerCBL.Margin = new Padding(4, 0, 4, 0);
            RunEventManagerCBL.Name = "RunEventManagerCBL";
            RunEventManagerCBL.TabIndex = 8;
            RunEventManagerCBL.Text = "Run Event Manager";
            //
            // RunEventManagerCB
            //
            RunEventManagerCB.AutoSize = true;
            RunEventManagerCB.Location = new Point(190, 25);
            RunEventManagerCB.Margin = new Padding(4, 3, 4, 3);
            RunEventManagerCB.Name = "RunEventManagerCB";
            RunEventManagerCB.Size = new Size(15, 14);
            RunEventManagerCB.TabIndex = 9;
            RunEventManagerCB.CheckedChanged += RunEventManagerCB_CheckedChanged;
            //
            // EventWeightNUDL
            //
            EventWeightNUDL.AutoSize = true;
            EventWeightNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            EventWeightNUDL.Location = new Point(11, 57);
            EventWeightNUDL.Margin = new Padding(4, 0, 4, 0);
            EventWeightNUDL.Name = "EventWeightNUDL";
            EventWeightNUDL.TabIndex = 10;
            EventWeightNUDL.Text = "Event Weight";
            //
            // EventWeightNUD
            //
            EventWeightNUD.BackColor = Color.FromArgb(56, 56, 56);
            EventWeightNUD.DecimalPlaces = 2;
            EventWeightNUD.ForeColor = Color.FromArgb(230, 230, 230);
            EventWeightNUD.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            EventWeightNUD.Location = new Point(190, 54);
            EventWeightNUD.Margin = new Padding(4, 3, 4, 3);
            EventWeightNUD.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            EventWeightNUD.BorderStyle = BorderStyle.FixedSingle;
            EventWeightNUD.Name = "EventWeightNUD";
            EventWeightNUD.Size = new Size(230, 23);
            EventWeightNUD.TabIndex = 11;
            EventWeightNUD.TextAlign = HorizontalAlignment.Center;
            EventWeightNUD.ValueChanged += EventWeightNUD_ValueChanged;
            //
            // EventCooldownSecondsNUDL
            //
            EventCooldownSecondsNUDL.AutoSize = true;
            EventCooldownSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            EventCooldownSecondsNUDL.Location = new Point(11, 86);
            EventCooldownSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            EventCooldownSecondsNUDL.Name = "EventCooldownSecondsNUDL";
            EventCooldownSecondsNUDL.TabIndex = 12;
            EventCooldownSecondsNUDL.Text = "Event Cooldown (s)";
            //
            // EventCooldownSecondsNUD
            //
            EventCooldownSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            EventCooldownSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            EventCooldownSecondsNUD.Location = new Point(190, 83);
            EventCooldownSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            EventCooldownSecondsNUD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            EventCooldownSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            EventCooldownSecondsNUD.Name = "EventCooldownSecondsNUD";
            EventCooldownSecondsNUD.Size = new Size(230, 23);
            EventCooldownSecondsNUD.TabIndex = 13;
            EventCooldownSecondsNUD.TextAlign = HorizontalAlignment.Center;
            EventCooldownSecondsNUD.ValueChanged += EventCooldownSecondsNUD_ValueChanged;
            //
            // RestartIntervalHoursNUDL
            //
            RestartIntervalHoursNUDL.AutoSize = true;
            RestartIntervalHoursNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            RestartIntervalHoursNUDL.Location = new Point(11, 115);
            RestartIntervalHoursNUDL.Margin = new Padding(4, 0, 4, 0);
            RestartIntervalHoursNUDL.Name = "RestartIntervalHoursNUDL";
            RestartIntervalHoursNUDL.TabIndex = 14;
            RestartIntervalHoursNUDL.Text = "Restart Interval (h, 0 = off)";
            //
            // RestartIntervalHoursNUD
            //
            RestartIntervalHoursNUD.BackColor = Color.FromArgb(56, 56, 56);
            RestartIntervalHoursNUD.DecimalPlaces = 2;
            RestartIntervalHoursNUD.ForeColor = Color.FromArgb(230, 230, 230);
            RestartIntervalHoursNUD.Location = new Point(190, 112);
            RestartIntervalHoursNUD.Margin = new Padding(4, 3, 4, 3);
            RestartIntervalHoursNUD.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            RestartIntervalHoursNUD.BorderStyle = BorderStyle.FixedSingle;
            RestartIntervalHoursNUD.Name = "RestartIntervalHoursNUD";
            RestartIntervalHoursNUD.Size = new Size(230, 23);
            RestartIntervalHoursNUD.TabIndex = 15;
            RestartIntervalHoursNUD.TextAlign = HorizontalAlignment.Center;
            RestartIntervalHoursNUD.ValueChanged += RestartIntervalHoursNUD_ValueChanged;
            //
            // MinRealHoursBetweenEventsNUDL
            //
            MinRealHoursBetweenEventsNUDL.AutoSize = true;
            MinRealHoursBetweenEventsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            MinRealHoursBetweenEventsNUDL.Location = new Point(11, 144);
            MinRealHoursBetweenEventsNUDL.Margin = new Padding(4, 0, 4, 0);
            MinRealHoursBetweenEventsNUDL.Name = "MinRealHoursBetweenEventsNUDL";
            MinRealHoursBetweenEventsNUDL.TabIndex = 16;
            MinRealHoursBetweenEventsNUDL.Text = "Min Real Hours Between";
            //
            // MinRealHoursBetweenEventsNUD
            //
            MinRealHoursBetweenEventsNUD.BackColor = Color.FromArgb(56, 56, 56);
            MinRealHoursBetweenEventsNUD.DecimalPlaces = 2;
            MinRealHoursBetweenEventsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MinRealHoursBetweenEventsNUD.Location = new Point(190, 141);
            MinRealHoursBetweenEventsNUD.Margin = new Padding(4, 3, 4, 3);
            MinRealHoursBetweenEventsNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            MinRealHoursBetweenEventsNUD.BorderStyle = BorderStyle.FixedSingle;
            MinRealHoursBetweenEventsNUD.Name = "MinRealHoursBetweenEventsNUD";
            MinRealHoursBetweenEventsNUD.Size = new Size(230, 23);
            MinRealHoursBetweenEventsNUD.TabIndex = 17;
            MinRealHoursBetweenEventsNUD.TextAlign = HorizontalAlignment.Center;
            MinRealHoursBetweenEventsNUD.ValueChanged += MinRealHoursBetweenEventsNUD_ValueChanged;
            //
            // groupBox3
            //
            groupBox3.Controls.Add(InitPhaseSecondsNUDL);
            groupBox3.Controls.Add(InitPhaseSecondsNUD);
            groupBox3.Controls.Add(MidPhaseSecondsNUDL);
            groupBox3.Controls.Add(MidPhaseSecondsNUD);
            groupBox3.Controls.Add(QuestContainerRefillMinutesNUDL);
            groupBox3.Controls.Add(QuestContainerRefillMinutesNUD);
            groupBox3.Location = new Point(0, 331);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 3, 4, 3);
            groupBox3.Size = new Size(435, 116);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Event Run";
            //
            // InitPhaseSecondsNUDL
            //
            InitPhaseSecondsNUDL.AutoSize = true;
            InitPhaseSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            InitPhaseSecondsNUDL.Location = new Point(11, 28);
            InitPhaseSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            InitPhaseSecondsNUDL.Name = "InitPhaseSecondsNUDL";
            InitPhaseSecondsNUDL.TabIndex = 18;
            InitPhaseSecondsNUDL.Text = "Init Phase (s)";
            //
            // InitPhaseSecondsNUD
            //
            InitPhaseSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            InitPhaseSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            InitPhaseSecondsNUD.Location = new Point(190, 25);
            InitPhaseSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            InitPhaseSecondsNUD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            InitPhaseSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            InitPhaseSecondsNUD.Name = "InitPhaseSecondsNUD";
            InitPhaseSecondsNUD.Size = new Size(230, 23);
            InitPhaseSecondsNUD.TabIndex = 19;
            InitPhaseSecondsNUD.TextAlign = HorizontalAlignment.Center;
            InitPhaseSecondsNUD.ValueChanged += InitPhaseSecondsNUD_ValueChanged;
            //
            // MidPhaseSecondsNUDL
            //
            MidPhaseSecondsNUDL.AutoSize = true;
            MidPhaseSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            MidPhaseSecondsNUDL.Location = new Point(11, 57);
            MidPhaseSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            MidPhaseSecondsNUDL.Name = "MidPhaseSecondsNUDL";
            MidPhaseSecondsNUDL.TabIndex = 20;
            MidPhaseSecondsNUDL.Text = "Mid Phase (s)";
            //
            // MidPhaseSecondsNUD
            //
            MidPhaseSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            MidPhaseSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MidPhaseSecondsNUD.Location = new Point(190, 54);
            MidPhaseSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            MidPhaseSecondsNUD.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            MidPhaseSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            MidPhaseSecondsNUD.Name = "MidPhaseSecondsNUD";
            MidPhaseSecondsNUD.Size = new Size(230, 23);
            MidPhaseSecondsNUD.TabIndex = 21;
            MidPhaseSecondsNUD.TextAlign = HorizontalAlignment.Center;
            MidPhaseSecondsNUD.ValueChanged += MidPhaseSecondsNUD_ValueChanged;
            //
            // QuestContainerRefillMinutesNUDL
            //
            QuestContainerRefillMinutesNUDL.AutoSize = true;
            QuestContainerRefillMinutesNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            QuestContainerRefillMinutesNUDL.Location = new Point(11, 86);
            QuestContainerRefillMinutesNUDL.Margin = new Padding(4, 0, 4, 0);
            QuestContainerRefillMinutesNUDL.Name = "QuestContainerRefillMinutesNUDL";
            QuestContainerRefillMinutesNUDL.TabIndex = 22;
            QuestContainerRefillMinutesNUDL.Text = "Quest Refill (min, 0 = restart)";
            //
            // QuestContainerRefillMinutesNUD
            //
            QuestContainerRefillMinutesNUD.BackColor = Color.FromArgb(56, 56, 56);
            QuestContainerRefillMinutesNUD.DecimalPlaces = 2;
            QuestContainerRefillMinutesNUD.ForeColor = Color.FromArgb(230, 230, 230);
            QuestContainerRefillMinutesNUD.Location = new Point(190, 83);
            QuestContainerRefillMinutesNUD.Margin = new Padding(4, 3, 4, 3);
            QuestContainerRefillMinutesNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            QuestContainerRefillMinutesNUD.BorderStyle = BorderStyle.FixedSingle;
            QuestContainerRefillMinutesNUD.Name = "QuestContainerRefillMinutesNUD";
            QuestContainerRefillMinutesNUD.Size = new Size(230, 23);
            QuestContainerRefillMinutesNUD.TabIndex = 23;
            QuestContainerRefillMinutesNUD.TextAlign = HorizontalAlignment.Center;
            QuestContainerRefillMinutesNUD.ValueChanged += QuestContainerRefillMinutesNUD_ValueChanged;
            //
            // CapareDeadSignalGeneralControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareDeadSignalGeneralControl";
            Size = new Size(435, 447);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)EventWeightNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)EventCooldownSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)RestartIntervalHoursNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MinRealHoursBetweenEventsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)InitPhaseSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)MidPhaseSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)QuestContainerRefillMinutesNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label ConfigVersionValueLL;
        private Label ConfigVersionValueL;
        private Label DebugLoggingCBL;
        private Day2eEditor.DarkCheckBox DebugLoggingCB;
        private Label BroadcastEnabledCBL;
        private Day2eEditor.DarkCheckBox BroadcastEnabledCB;
        private Label BlowoutEnabledCBL;
        private Day2eEditor.DarkCheckBox BlowoutEnabledCB;
        private Day2eEditor.DarkGroupBox groupBox2;
        private Label RunEventManagerCBL;
        private Day2eEditor.DarkCheckBox RunEventManagerCB;
        private Label EventWeightNUDL;
        private Day2eEditor.DarkNumericUpDown EventWeightNUD;
        private Label EventCooldownSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown EventCooldownSecondsNUD;
        private Label RestartIntervalHoursNUDL;
        private Day2eEditor.DarkNumericUpDown RestartIntervalHoursNUD;
        private Label MinRealHoursBetweenEventsNUDL;
        private Day2eEditor.DarkNumericUpDown MinRealHoursBetweenEventsNUD;
        private Day2eEditor.DarkGroupBox groupBox3;
        private Label InitPhaseSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown InitPhaseSecondsNUD;
        private Label MidPhaseSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown MidPhaseSecondsNUD;
        private Label QuestContainerRefillMinutesNUDL;
        private Day2eEditor.DarkNumericUpDown QuestContainerRefillMinutesNUD;
    }
}
