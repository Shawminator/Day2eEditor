namespace Day2eEditor
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            ContextStatusL = new ToolStripStatusLabel();
            PluginsStatusL = new ToolStripStatusLabel();
            VersionStatusL = new ToolStripStatusLabel();
            ShowConsoleCB = new CheckBox();
            slidePanel = new Panel();
            listView1 = new ListView();
            PluginsTitle = new Label();
            HidePBox = new Label();
            Slidelabel = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            toolTip1 = new ToolTip(components);
            statusStrip1.SuspendLayout();
            slidePanel.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.AutoSize = false;
            statusStrip1.BackColor = Color.FromArgb(28, 28, 28);
            statusStrip1.Font = new Font("Segoe UI", 9F);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, ContextStatusL, PluginsStatusL, VersionStatusL });
            statusStrip1.Location = new Point(0, 667);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.RenderMode = ToolStripRenderMode.ManagerRenderMode;
            statusStrip1.Size = new Size(1148, 28);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.ForeColor = Color.FromArgb(170, 170, 170);
            toolStripStatusLabel1.Margin = new Padding(8, 3, 0, 2);
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(118, 23);
            toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            //
            // ContextStatusL
            //
            ContextStatusL.ForeColor = Color.FromArgb(170, 170, 170);
            ContextStatusL.Margin = new Padding(0, 3, 0, 2);
            ContextStatusL.Name = "ContextStatusL";
            ContextStatusL.Size = new Size(70, 23);
            ContextStatusL.Text = "·  types.xml";
            ContextStatusL.Visible = false;
            //
            // PluginsStatusL
            //
            PluginsStatusL.ForeColor = Color.FromArgb(170, 170, 170);
            PluginsStatusL.Margin = new Padding(0, 3, 0, 2);
            PluginsStatusL.Name = "PluginsStatusL";
            PluginsStatusL.Size = new Size(110, 23);
            PluginsStatusL.Text = "·  0 plugins loaded";
            //
            // VersionStatusL
            //
            VersionStatusL.ForeColor = Color.FromArgb(170, 170, 170);
            VersionStatusL.Margin = new Padding(0, 3, 0, 2);
            VersionStatusL.Name = "VersionStatusL";
            VersionStatusL.Size = new Size(50, 23);
            VersionStatusL.Text = "·  v1.0.0";
            //
            // ShowConsoleCB
            // 
            ShowConsoleCB.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ShowConsoleCB.Appearance = Appearance.ToggleSwitch;
            ShowConsoleCB.AutoSize = true;
            ShowConsoleCB.BackColor = Color.FromArgb(28, 28, 28);
            ShowConsoleCB.Checked = true;
            ShowConsoleCB.CheckState = CheckState.Checked;
            ShowConsoleCB.Font = new Font("Segoe UI", 9F);
            ShowConsoleCB.ForeColor = Color.FromArgb(170, 170, 170);
            ShowConsoleCB.Location = new Point(1010, 670);
            ShowConsoleCB.Name = "ShowConsoleCB";
            ShowConsoleCB.Size = new Size(126, 22);
            ShowConsoleCB.TabIndex = 8;
            ShowConsoleCB.Text = "Show console";
            ShowConsoleCB.UseVisualStyleBackColor = false;
            ShowConsoleCB.VisualStylesMode = VisualStylesMode.Net11;
            ShowConsoleCB.CheckedChanged += ShowConsoleCB_CheckedChanged;
            // 
            // slidePanel
            // 
            slidePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            slidePanel.BackColor = Color.FromArgb(28, 28, 28);
            slidePanel.Controls.Add(listView1);
            slidePanel.Controls.Add(PluginsTitle);
            slidePanel.Controls.Add(HidePBox);
            slidePanel.Controls.Add(Slidelabel);
            slidePanel.Cursor = Cursors.Hand;
            slidePanel.Location = new Point(0, 0);
            slidePanel.Name = "slidePanel";
            slidePanel.Size = new Size(260, 667);
            slidePanel.TabIndex = 12;
            toolTip1.SetToolTip(slidePanel, "Plugins");
            slidePanel.Click += label2_Click;
            slidePanel.SizeChanged += slidePanel_SizeChanged;
            // 
            // listView1
            // 
            listView1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            listView1.BackColor = Color.FromArgb(28, 28, 28);
            listView1.BorderStyle = BorderStyle.None;
            listView1.Cursor = Cursors.Default;
            listView1.Font = new Font("Segoe UI", 10F);
            listView1.ForeColor = Color.FromArgb(230, 230, 230);
            listView1.Location = new Point(64, 64);
            listView1.Name = "listView1";
            listView1.ShowItemToolTips = true;
            listView1.Size = new Size(180, 587);
            listView1.TabIndex = 13;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.MouseClick += listView1_MouseClick;
            // 
            // PluginsTitle
            // 
            PluginsTitle.AutoSize = true;
            PluginsTitle.Cursor = Cursors.Default;
            PluginsTitle.Font = new Font("Segoe UI Semibold", 14F);
            PluginsTitle.ForeColor = Color.FromArgb(230, 230, 230);
            PluginsTitle.Location = new Point(62, 14);
            PluginsTitle.Name = "PluginsTitle";
            PluginsTitle.Size = new Size(73, 25);
            PluginsTitle.TabIndex = 14;
            PluginsTitle.Text = "Plugins";
            // 
            // HidePBox
            // 
            HidePBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            HidePBox.Font = new Font("Segoe MDL2 Assets", 11F);
            HidePBox.ForeColor = Color.FromArgb(200, 200, 200);
            HidePBox.Location = new Point(216, 12);
            HidePBox.Name = "HidePBox";
            HidePBox.Size = new Size(32, 32);
            HidePBox.TabIndex = 12;
            HidePBox.Text = "\uE711";
            HidePBox.TextAlign = ContentAlignment.MiddleCenter;
            toolTip1.SetToolTip(HidePBox, "Close");
            HidePBox.Click += label2_Click;
            // 
            // Slidelabel
            // 
            Slidelabel.Font = new Font("Segoe MDL2 Assets", 13F);
            Slidelabel.ForeColor = Color.FromArgb(230, 230, 230);
            Slidelabel.Location = new Point(0, 8);
            Slidelabel.Name = "Slidelabel";
            Slidelabel.Size = new Size(44, 40);
            Slidelabel.TabIndex = 11;
            Slidelabel.Text = "\uE700";
            Slidelabel.TextAlign = ContentAlignment.MiddleCenter;
            toolTip1.SetToolTip(Slidelabel, "Plugins");
            Slidelabel.Click += label2_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(1148, 695);
            Controls.Add(slidePanel);
            Controls.Add(ShowConsoleCB);
            Controls.Add(statusStrip1);
            DoubleBuffered = true;
            IsMdiContainer = true;
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Day2eEditor by Shawminator";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            slidePanel.ResumeLayout(false);
            slidePanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private StatusStrip statusStrip1;
        public ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel ContextStatusL;
        private ToolStripStatusLabel PluginsStatusL;
        private ToolStripStatusLabel VersionStatusL;
        private CheckBox ShowConsoleCB;
        private Panel slidePanel;
        private Label Slidelabel;
        private Label HidePBox;
        private System.Windows.Forms.Timer timer1;
        private ListView listView1;
        private Label PluginsTitle;
        private ToolTip toolTip1;
    }
}
