namespace ExpansionPlugin
{
    partial class ExpansionMapMapControl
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
            groupBox6 = new Day2eEditor.DarkGroupBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            EnableMapCB = new Day2eEditor.DarkCheckBox();
            EnableHUDGPSCB = new Day2eEditor.DarkCheckBox();
            darkLabel264 = new Label();
            ShowPlayerPositionCB = new Day2eEditor.DarkComboBox();
            UseMapOnMapItemCB = new Day2eEditor.DarkCheckBox();
            CanOpenMapWithKeyBindingCB = new Day2eEditor.DarkCheckBox();
            NeedMapItemForKeyBindingCB = new Day2eEditor.DarkCheckBox();
            NeedGPSItemForKeyBindingCB = new Day2eEditor.DarkCheckBox();
            CreateDeathMarkerCB = new Day2eEditor.DarkCheckBox();
            ShowMapStatsCB = new Day2eEditor.DarkCheckBox();
            PlayerLocationNotifierCB = new Day2eEditor.DarkCheckBox();
            groupBox6.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(flowLayoutPanel1);
            groupBox6.Dock = DockStyle.Fill;
            groupBox6.Location = new Point(0, 0);
            groupBox6.Margin = new Padding(4, 3, 4, 3);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new Padding(4, 3, 4, 3);
            groupBox6.Size = new Size(260, 308);
            groupBox6.TabIndex = 6;
            groupBox6.TabStop = false;
            groupBox6.Text = "Map";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(EnableMapCB);
            flowLayoutPanel1.Controls.Add(EnableHUDGPSCB);
            flowLayoutPanel1.Controls.Add(darkLabel264);
            flowLayoutPanel1.Controls.Add(ShowPlayerPositionCB);
            flowLayoutPanel1.Controls.Add(UseMapOnMapItemCB);
            flowLayoutPanel1.Controls.Add(CanOpenMapWithKeyBindingCB);
            flowLayoutPanel1.Controls.Add(NeedMapItemForKeyBindingCB);
            flowLayoutPanel1.Controls.Add(NeedGPSItemForKeyBindingCB);
            flowLayoutPanel1.Controls.Add(CreateDeathMarkerCB);
            flowLayoutPanel1.Controls.Add(ShowMapStatsCB);
            flowLayoutPanel1.Controls.Add(PlayerLocationNotifierCB);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(4, 19);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(252, 274);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // EnableMapCB
            // 
            EnableMapCB.AutoSize = true;
            EnableMapCB.ForeColor = Color.FromArgb(230, 230, 230);
            EnableMapCB.Location = new Point(4, 3);
            EnableMapCB.Margin = new Padding(4, 3, 4, 3);
            EnableMapCB.Name = "EnableMapCB";
            EnableMapCB.Size = new Size(88, 19);
            EnableMapCB.TabIndex = 0;
            EnableMapCB.Text = "Enable Map";
            EnableMapCB.TextAlign = ContentAlignment.MiddleRight;
            EnableMapCB.CheckedChanged += EnableMapCB_CheckedChanged;
            // 
            // EnableHUDGPSCB
            // 
            EnableHUDGPSCB.AutoSize = true;
            EnableHUDGPSCB.ForeColor = Color.FromArgb(230, 230, 230);
            EnableHUDGPSCB.Location = new Point(4, 28);
            EnableHUDGPSCB.Margin = new Padding(4, 3, 4, 3);
            EnableHUDGPSCB.Name = "EnableHUDGPSCB";
            EnableHUDGPSCB.Size = new Size(113, 19);
            EnableHUDGPSCB.TabIndex = 0;
            EnableHUDGPSCB.Text = "Enable HUD GPS";
            EnableHUDGPSCB.TextAlign = ContentAlignment.MiddleRight;
            EnableHUDGPSCB.CheckedChanged += EnableHUDGPSCB_CheckedChanged;
            // 
            // darkLabel264
            // 
            darkLabel264.AutoSize = true;
            darkLabel264.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel264.Location = new Point(4, 50);
            darkLabel264.Margin = new Padding(4, 0, 4, 0);
            darkLabel264.Name = "darkLabel264";
            darkLabel264.Size = new Size(117, 15);
            darkLabel264.TabIndex = 2;
            darkLabel264.Text = "Show Player Position";
            // 
            // ShowPlayerPositionCB
            // 
            ShowPlayerPositionCB.BackColor = Color.FromArgb(56, 56, 56);
            ShowPlayerPositionCB.ForeColor = Color.FromArgb(230, 230, 230);
            ShowPlayerPositionCB.FormattingEnabled = true;
            ShowPlayerPositionCB.Items.AddRange(new object[] { "not visible", "visible", "visible if the player have a compass" });
            ShowPlayerPositionCB.Location = new Point(4, 68);
            ShowPlayerPositionCB.Margin = new Padding(4, 3, 4, 3);
            ShowPlayerPositionCB.Name = "ShowPlayerPositionCB";
            ShowPlayerPositionCB.Size = new Size(233, 23);
            ShowPlayerPositionCB.TabIndex = 3;
            ShowPlayerPositionCB.SelectedIndexChanged += ShowPlayerPositionCB_SelectedIndexChanged;
            // 
            // UseMapOnMapItemCB
            // 
            UseMapOnMapItemCB.AutoSize = true;
            UseMapOnMapItemCB.ForeColor = Color.FromArgb(230, 230, 230);
            UseMapOnMapItemCB.Location = new Point(4, 97);
            UseMapOnMapItemCB.Margin = new Padding(4, 3, 4, 3);
            UseMapOnMapItemCB.Name = "UseMapOnMapItemCB";
            UseMapOnMapItemCB.Size = new Size(145, 19);
            UseMapOnMapItemCB.TabIndex = 1;
            UseMapOnMapItemCB.Text = "Use Map On Map Item";
            UseMapOnMapItemCB.TextAlign = ContentAlignment.MiddleRight;
            UseMapOnMapItemCB.CheckedChanged += UseMapOnMapItemCB_CheckedChanged;
            // 
            // CanOpenMapWithKeyBindingCB
            // 
            CanOpenMapWithKeyBindingCB.AutoSize = true;
            CanOpenMapWithKeyBindingCB.ForeColor = Color.FromArgb(230, 230, 230);
            CanOpenMapWithKeyBindingCB.Location = new Point(4, 122);
            CanOpenMapWithKeyBindingCB.Margin = new Padding(4, 3, 4, 3);
            CanOpenMapWithKeyBindingCB.Name = "CanOpenMapWithKeyBindingCB";
            CanOpenMapWithKeyBindingCB.Size = new Size(200, 19);
            CanOpenMapWithKeyBindingCB.TabIndex = 5;
            CanOpenMapWithKeyBindingCB.Text = "Can Open Map With Key Binding";
            CanOpenMapWithKeyBindingCB.TextAlign = ContentAlignment.MiddleRight;
            CanOpenMapWithKeyBindingCB.CheckedChanged += CanOpenMapWithKeyBindingCB_CheckedChanged;
            // 
            // NeedMapItemForKeyBindingCB
            // 
            NeedMapItemForKeyBindingCB.AutoSize = true;
            NeedMapItemForKeyBindingCB.ForeColor = Color.FromArgb(230, 230, 230);
            NeedMapItemForKeyBindingCB.Location = new Point(4, 147);
            NeedMapItemForKeyBindingCB.Margin = new Padding(4, 3, 4, 3);
            NeedMapItemForKeyBindingCB.Name = "NeedMapItemForKeyBindingCB";
            NeedMapItemForKeyBindingCB.Size = new Size(194, 19);
            NeedMapItemForKeyBindingCB.TabIndex = 7;
            NeedMapItemForKeyBindingCB.Text = "Need Map Item For Key Binding";
            NeedMapItemForKeyBindingCB.TextAlign = ContentAlignment.MiddleCenter;
            NeedMapItemForKeyBindingCB.CheckedChanged += NeedMapItemForKeyBindingCB_CheckedChanged;
            // 
            // NeedGPSItemForKeyBindingCB
            // 
            NeedGPSItemForKeyBindingCB.AutoSize = true;
            NeedGPSItemForKeyBindingCB.ForeColor = Color.FromArgb(230, 230, 230);
            NeedGPSItemForKeyBindingCB.Location = new Point(4, 172);
            NeedGPSItemForKeyBindingCB.Margin = new Padding(4, 3, 4, 3);
            NeedGPSItemForKeyBindingCB.Name = "NeedGPSItemForKeyBindingCB";
            NeedGPSItemForKeyBindingCB.Size = new Size(191, 19);
            NeedGPSItemForKeyBindingCB.TabIndex = 6;
            NeedGPSItemForKeyBindingCB.Text = "Need GPS Item For Key Binding";
            NeedGPSItemForKeyBindingCB.TextAlign = ContentAlignment.MiddleRight;
            NeedGPSItemForKeyBindingCB.CheckedChanged += NeedGPSItemForKeyBindingCB_CheckedChanged;
            // 
            // CreateDeathMarkerCB
            // 
            CreateDeathMarkerCB.AutoSize = true;
            CreateDeathMarkerCB.ForeColor = Color.FromArgb(230, 230, 230);
            CreateDeathMarkerCB.Location = new Point(4, 197);
            CreateDeathMarkerCB.Margin = new Padding(4, 3, 4, 3);
            CreateDeathMarkerCB.Name = "CreateDeathMarkerCB";
            CreateDeathMarkerCB.Size = new Size(134, 19);
            CreateDeathMarkerCB.TabIndex = 8;
            CreateDeathMarkerCB.Text = "Create Death Marker";
            CreateDeathMarkerCB.TextAlign = ContentAlignment.MiddleCenter;
            CreateDeathMarkerCB.CheckedChanged += CreateDeathMarkerCB_CheckedChanged;
            // 
            // ShowMapStatsCB
            // 
            ShowMapStatsCB.AutoSize = true;
            ShowMapStatsCB.ForeColor = Color.FromArgb(230, 230, 230);
            ShowMapStatsCB.Location = new Point(4, 222);
            ShowMapStatsCB.Margin = new Padding(4, 3, 4, 3);
            ShowMapStatsCB.Name = "ShowMapStatsCB";
            ShowMapStatsCB.Size = new Size(110, 19);
            ShowMapStatsCB.TabIndex = 4;
            ShowMapStatsCB.Text = "Show Map Stats";
            ShowMapStatsCB.TextAlign = ContentAlignment.MiddleRight;
            ShowMapStatsCB.CheckedChanged += ShowMapStatsCB_CheckedChanged;
            // 
            // PlayerLocationNotifierCB
            // 
            PlayerLocationNotifierCB.AutoSize = true;
            PlayerLocationNotifierCB.ForeColor = Color.FromArgb(230, 230, 230);
            PlayerLocationNotifierCB.Location = new Point(4, 247);
            PlayerLocationNotifierCB.Margin = new Padding(4, 3, 4, 3);
            PlayerLocationNotifierCB.Name = "PlayerLocationNotifierCB";
            PlayerLocationNotifierCB.Size = new Size(150, 19);
            PlayerLocationNotifierCB.TabIndex = 9;
            PlayerLocationNotifierCB.Text = "Player Location Notifier";
            PlayerLocationNotifierCB.TextAlign = ContentAlignment.MiddleCenter;
            PlayerLocationNotifierCB.CheckedChanged += PlayerLocationNotifierCB_CheckedChanged;
            // 
            // ExpansionMapMapControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox6);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionMapMapControl";
            Size = new Size(260, 308);
            groupBox6.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox6;
        private FlowLayoutPanel flowLayoutPanel1;
        private Day2eEditor.DarkCheckBox NeedGPSItemForKeyBindingCB;
        private Day2eEditor.DarkCheckBox CanOpenMapWithKeyBindingCB;
        private Day2eEditor.DarkCheckBox NeedMapItemForKeyBindingCB;
        private Day2eEditor.DarkCheckBox CreateDeathMarkerCB;
        private Day2eEditor.DarkCheckBox ShowMapStatsCB;
        private Day2eEditor.DarkCheckBox PlayerLocationNotifierCB;
        private Day2eEditor.DarkCheckBox UseMapOnMapItemCB;
        private Day2eEditor.DarkComboBox ShowPlayerPositionCB;
        private Day2eEditor.DarkCheckBox EnableMapCB;
        private Label darkLabel264;
        private Day2eEditor.DarkCheckBox EnableHUDGPSCB;
    }
}
