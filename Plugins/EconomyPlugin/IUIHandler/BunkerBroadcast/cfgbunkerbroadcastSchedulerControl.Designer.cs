namespace EconomyPlugin
{
    partial class cfgbunkerbroadcastSchedulerControl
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
            label1 = new Label();
            batchLifetimeLengthNUD = new NumericUpDown();
            label2 = new Label();
            reportIntervalNUD = new NumericUpDown();
            periodsLabel = new Label();
            periodsLB = new ListBox();
            addPeriodButton = new Button();
            removePeriodButton = new Button();
            startTimeDTPLabel = new Label();
            startTimeDTP = new DateTimePicker();
            endTimeDTPLabel = new Label();
            endTimeDTP = new DateTimePicker();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)batchLifetimeLengthNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)reportIntervalNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(batchLifetimeLengthNUD);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(reportIntervalNUD);
            groupBox1.Controls.Add(periodsLabel);
            groupBox1.Controls.Add(periodsLB);
            groupBox1.Controls.Add(addPeriodButton);
            groupBox1.Controls.Add(removePeriodButton);
            groupBox1.Controls.Add(startTimeDTPLabel);
            groupBox1.Controls.Add(startTimeDTP);
            groupBox1.Controls.Add(endTimeDTPLabel);
            groupBox1.Controls.Add(endTimeDTP);
            groupBox1.ForeColor = SystemColors.Control;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(414, 275);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Scheduler Settings";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(14, 25);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.TabIndex = 1;
            label1.Text = "Batch Lifetime (minutes, 1-1000)";
            // 
            // batchLifetimeLengthNUD
            // 
            batchLifetimeLengthNUD.BackColor = Color.FromArgb(60, 63, 65);
            batchLifetimeLengthNUD.ForeColor = SystemColors.Control;
            batchLifetimeLengthNUD.Location = new Point(271, 23);
            batchLifetimeLengthNUD.Margin = new Padding(4, 3, 4, 3);
            batchLifetimeLengthNUD.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            batchLifetimeLengthNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            batchLifetimeLengthNUD.Name = "batchLifetimeLengthNUD";
            batchLifetimeLengthNUD.Size = new Size(113, 23);
            batchLifetimeLengthNUD.TabIndex = 2;
            batchLifetimeLengthNUD.TextAlign = HorizontalAlignment.Center;
            batchLifetimeLengthNUD.ValueChanged += batchLifetimeLengthNUD_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(14, 55);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.TabIndex = 3;
            label2.Text = "Report Interval (minutes, 1-120)";
            // 
            // reportIntervalNUD
            // 
            reportIntervalNUD.BackColor = Color.FromArgb(60, 63, 65);
            reportIntervalNUD.ForeColor = SystemColors.Control;
            reportIntervalNUD.Location = new Point(271, 53);
            reportIntervalNUD.Margin = new Padding(4, 3, 4, 3);
            reportIntervalNUD.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            reportIntervalNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            reportIntervalNUD.Name = "reportIntervalNUD";
            reportIntervalNUD.Size = new Size(113, 23);
            reportIntervalNUD.TabIndex = 4;
            reportIntervalNUD.TextAlign = HorizontalAlignment.Center;
            reportIntervalNUD.ValueChanged += reportIntervalNUD_ValueChanged;
            // 
            // periodsLabel
            // 
            periodsLabel.AutoSize = true;
            periodsLabel.ForeColor = SystemColors.Control;
            periodsLabel.Location = new Point(14, 85);
            periodsLabel.Name = "periodsLabel";
            periodsLabel.Text = "Broadcast Periods (24h, may cross midnight)";
            // 
            // periodsLB
            // 
            periodsLB.BackColor = Color.FromArgb(60, 63, 65);
            periodsLB.ForeColor = SystemColors.Control;
            periodsLB.FormattingEnabled = true;
            periodsLB.ItemHeight = 15;
            periodsLB.Location = new Point(14, 105);
            periodsLB.Name = "periodsLB";
            periodsLB.Size = new Size(240, 94);
            periodsLB.SelectedIndexChanged += periodsLB_SelectedIndexChanged;
            // 
            // addPeriodButton
            // 
            addPeriodButton.FlatStyle = FlatStyle.Flat;
            addPeriodButton.Location = new Point(271, 105);
            addPeriodButton.Name = "addPeriodButton";
            addPeriodButton.Size = new Size(113, 25);
            addPeriodButton.Text = "Add Period";
            addPeriodButton.UseVisualStyleBackColor = true;
            addPeriodButton.Click += addPeriodButton_Click;
            // 
            // removePeriodButton
            // 
            removePeriodButton.FlatStyle = FlatStyle.Flat;
            removePeriodButton.Location = new Point(271, 135);
            removePeriodButton.Name = "removePeriodButton";
            removePeriodButton.Size = new Size(113, 25);
            removePeriodButton.Text = "Remove Period";
            removePeriodButton.UseVisualStyleBackColor = true;
            removePeriodButton.Click += removePeriodButton_Click;
            // 
            // startTimeDTPLabel
            // 
            startTimeDTPLabel.AutoSize = true;
            startTimeDTPLabel.ForeColor = SystemColors.Control;
            startTimeDTPLabel.Location = new Point(14, 209);
            startTimeDTPLabel.Name = "startTimeDTPLabel";
            startTimeDTPLabel.Text = "Start Time";
            // 
            // startTimeDTP
            // 
            startTimeDTP.CustomFormat = "HH:mm";
            startTimeDTP.Format = DateTimePickerFormat.Custom;
            startTimeDTP.Location = new Point(271, 207);
            startTimeDTP.Name = "startTimeDTP";
            startTimeDTP.ShowUpDown = true;
            startTimeDTP.Size = new Size(113, 23);
            startTimeDTP.ValueChanged += startTimeDTP_ValueChanged;
            // 
            // endTimeDTPLabel
            // 
            endTimeDTPLabel.AutoSize = true;
            endTimeDTPLabel.ForeColor = SystemColors.Control;
            endTimeDTPLabel.Location = new Point(14, 239);
            endTimeDTPLabel.Name = "endTimeDTPLabel";
            endTimeDTPLabel.Text = "End Time";
            // 
            // endTimeDTP
            // 
            endTimeDTP.CustomFormat = "HH:mm";
            endTimeDTP.Format = DateTimePickerFormat.Custom;
            endTimeDTP.Location = new Point(271, 237);
            endTimeDTP.Name = "endTimeDTP";
            endTimeDTP.ShowUpDown = true;
            endTimeDTP.Size = new Size(113, 23);
            endTimeDTP.ValueChanged += endTimeDTP_ValueChanged;
            // 
            // cfgbunkerbroadcastSchedulerControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(60, 63, 65);
            Controls.Add(groupBox1);
            ForeColor = SystemColors.Control;
            Name = "cfgbunkerbroadcastSchedulerControl";
            Size = new Size(414, 275);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)batchLifetimeLengthNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)reportIntervalNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private NumericUpDown batchLifetimeLengthNUD;
        private Label label2;
        private NumericUpDown reportIntervalNUD;
        private Label periodsLabel;
        private ListBox periodsLB;
        private Button addPeriodButton;
        private Button removePeriodButton;
        private Label startTimeDTPLabel;
        private DateTimePicker startTimeDTP;
        private Label endTimeDTPLabel;
        private DateTimePicker endTimeDTP;
    }
}
