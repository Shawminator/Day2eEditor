namespace EconomyPlugin
{
    partial class prototypeGroupControl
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
            groupBox70 = new Day2eEditor.DarkGroupBox();
            darkButton63 = new Button();
            setDefsRB = new RadioButton();
            userDefsRB = new RadioButton();
            tiersHost = new Panel();
            tabControl24 = new TabControl();
            tabPage20 = new TabPage();
            flowLayoutPanel1 = new FlowLayoutPanel();
            tabPage21 = new TabPage();
            flowLayoutPanel2 = new FlowLayoutPanel();
            groupBox68 = new Day2eEditor.DarkGroupBox();
            MapGroupProtoGroupUseLootMaxNUD = new Day2eEditor.DarkNumericUpDown();
            MapGroupprotoGroupUseLootmaxCB = new Day2eEditor.DarkCheckBox();
            MapgroupprotoGroupNameTB = new Day2eEditor.DarkTextBox();
            label147 = new Label();
            groupBox64 = new Day2eEditor.DarkGroupBox();
            groupBox62 = new Day2eEditor.DarkGroupBox();
            darkButton56 = new Button();
            MapGroupProtoUsageCB = new Day2eEditor.DarkComboBox();
            MapGroupProtoGroupUsageLB = new ListBox();
            darkButton58 = new Button();
            groupBox1 = new Day2eEditor.DarkGroupBox();
            groupBox70.SuspendLayout();
            tiersHost.SuspendLayout();
            tabControl24.SuspendLayout();
            tabPage20.SuspendLayout();
            tabPage21.SuspendLayout();
            groupBox68.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MapGroupProtoGroupUseLootMaxNUD).BeginInit();
            groupBox64.SuspendLayout();
            groupBox62.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox70
            // 
            groupBox70.Controls.Add(darkButton63);
            groupBox70.Controls.Add(userDefsRB);
            groupBox70.Controls.Add(setDefsRB);
            groupBox70.Controls.Add(tiersHost);
            groupBox70.Location = new Point(7, 134);
            groupBox70.Margin = new Padding(4, 3, 4, 3);
            groupBox70.Name = "groupBox70";
            groupBox70.Padding = new Padding(4, 3, 4, 3);
            groupBox70.Size = new Size(472, 216);
            groupBox70.TabIndex = 75;
            groupBox70.TabStop = false;
            groupBox70.Text = "Tiers";
            // 
            // darkButton63
            // 
            darkButton63.FlatStyle = FlatStyle.Flat;
            darkButton63.Location = new Point(343, 34);
            darkButton63.Margin = new Padding(4, 3, 4, 3);
            darkButton63.BackColor = Color.FromArgb(56, 56, 56);
            darkButton63.FlatAppearance.BorderSize = 0;
            darkButton63.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton63.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton63.UseVisualStyleBackColor = false;
            darkButton63.Name = "darkButton63";
            darkButton63.Size = new Size(118, 26);
            darkButton63.TabIndex = 7;
            darkButton63.Text = "Clear All";
            // 
            // setDefsRB
            // 
            setDefsRB.Appearance = Appearance.Button;
            setDefsRB.BackColor = Color.FromArgb(56, 56, 56);
            setDefsRB.Checked = true;
            setDefsRB.FlatAppearance.BorderSize = 0;
            setDefsRB.FlatAppearance.CheckedBackColor = Color.FromArgb(85, 85, 85);
            setDefsRB.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            setDefsRB.FlatStyle = FlatStyle.Flat;
            setDefsRB.ForeColor = Color.FromArgb(230, 230, 230);
            setDefsRB.Location = new Point(8, 34);
            setDefsRB.Name = "setDefsRB";
            setDefsRB.Size = new Size(121, 26);
            setDefsRB.TabIndex = 40;
            setDefsRB.TabStop = true;
            setDefsRB.Text = "Set definitions";
            setDefsRB.TextAlign = ContentAlignment.MiddleCenter;
            setDefsRB.UseVisualStyleBackColor = false;
            setDefsRB.CheckedChanged += TierModeRB_CheckedChanged;
            // 
            // userDefsRB
            // 
            userDefsRB.Appearance = Appearance.Button;
            userDefsRB.BackColor = Color.FromArgb(56, 56, 56);
            userDefsRB.FlatAppearance.BorderSize = 0;
            userDefsRB.FlatAppearance.CheckedBackColor = Color.FromArgb(85, 85, 85);
            userDefsRB.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            userDefsRB.FlatStyle = FlatStyle.Flat;
            userDefsRB.ForeColor = Color.FromArgb(230, 230, 230);
            userDefsRB.Location = new Point(133, 34);
            userDefsRB.Name = "userDefsRB";
            userDefsRB.Size = new Size(121, 26);
            userDefsRB.TabIndex = 41;
            userDefsRB.TabStop = true;
            userDefsRB.Text = "User definitions";
            userDefsRB.TextAlign = ContentAlignment.MiddleCenter;
            userDefsRB.UseVisualStyleBackColor = false;
            userDefsRB.CheckedChanged += TierModeRB_CheckedChanged;
            // 
            // tiersHost
            // 
            tiersHost.Controls.Add(tabControl24);
            tiersHost.Location = new Point(4, 66);
            tiersHost.Name = "tiersHost";
            tiersHost.Size = new Size(464, 146);
            tiersHost.TabIndex = 42;
            // 
            // tabControl24
            // 
            tabControl24.Appearance = TabAppearance.FlatButtons;
            tabControl24.Controls.Add(tabPage20);
            tabControl24.Controls.Add(tabPage21);
            tabControl24.ItemSize = new Size(0, 1);
            tabControl24.Location = new Point(-4, -5);
            tabControl24.SizeMode = TabSizeMode.Fixed;
            tabControl24.SelectedIndexChanged += tabControl24_SelectedIndexChanged;
            tabControl24.Margin = new Padding(4, 3, 4, 3);
            tabControl24.Name = "tabControl24";
            tabControl24.SelectedIndex = 0;
            tabControl24.Size = new Size(472, 155);
            tabControl24.TabIndex = 15;
            // 
            // tabPage20
            // 
            tabPage20.BackColor = Color.FromArgb(43, 43, 43);
            tabPage20.Controls.Add(flowLayoutPanel1);
            tabPage20.Location = new Point(4, 5);
            tabPage20.Margin = new Padding(4, 3, 4, 3);
            tabPage20.Name = "tabPage20";
            tabPage20.Padding = new Padding(4, 3, 4, 3);
            tabPage20.Size = new Size(464, 146);
            tabPage20.TabIndex = 0;
            tabPage20.Text = "Set definitions";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(4, 3);
            flowLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(448, 145);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // tabPage21
            // 
            tabPage21.BackColor = Color.FromArgb(43, 43, 43);
            tabPage21.Controls.Add(flowLayoutPanel2);
            tabPage21.Location = new Point(4, 5);
            tabPage21.Margin = new Padding(4, 3, 4, 3);
            tabPage21.Name = "tabPage21";
            tabPage21.Padding = new Padding(4, 3, 4, 3);
            tabPage21.Size = new Size(464, 146);
            tabPage21.TabIndex = 1;
            tabPage21.Text = "User Definitions";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Location = new Point(4, 3);
            flowLayoutPanel2.Margin = new Padding(4, 3, 4, 3);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(448, 145);
            flowLayoutPanel2.TabIndex = 0;
            // 
            // groupBox68
            // 
            groupBox68.Controls.Add(MapGroupProtoGroupUseLootMaxNUD);
            groupBox68.Controls.Add(MapGroupprotoGroupUseLootmaxCB);
            groupBox68.Controls.Add(MapgroupprotoGroupNameTB);
            groupBox68.Controls.Add(label147);
            groupBox68.Location = new Point(7, 34);
            groupBox68.Margin = new Padding(4, 3, 4, 3);
            groupBox68.Name = "groupBox68";
            groupBox68.Padding = new Padding(4, 3, 4, 3);
            groupBox68.Size = new Size(472, 94);
            groupBox68.TabIndex = 74;
            groupBox68.TabStop = false;
            groupBox68.Text = "Group Info";
            // 
            // MapGroupProtoGroupUseLootMaxNUD
            // 
            MapGroupProtoGroupUseLootMaxNUD.BackColor = Color.FromArgb(56, 56, 56);
            MapGroupProtoGroupUseLootMaxNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MapGroupProtoGroupUseLootMaxNUD.Location = new Point(120, 57);
            MapGroupProtoGroupUseLootMaxNUD.Margin = new Padding(4, 3, 4, 3);
            MapGroupProtoGroupUseLootMaxNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            MapGroupProtoGroupUseLootMaxNUD.BorderStyle = BorderStyle.None;
            MapGroupProtoGroupUseLootMaxNUD.TextAlign = HorizontalAlignment.Right;
            MapGroupProtoGroupUseLootMaxNUD.Name = "MapGroupProtoGroupUseLootMaxNUD";
            MapGroupProtoGroupUseLootMaxNUD.Size = new Size(79, 23);
            MapGroupProtoGroupUseLootMaxNUD.TabIndex = 10;
            MapGroupProtoGroupUseLootMaxNUD.ValueChanged += MapGroupProtoGroupUseLootMaxNUD_ValueChanged;
            // 
            // MapGroupprotoGroupUseLootmaxCB
            // 
            MapGroupprotoGroupUseLootmaxCB.AutoSize = true;
            MapGroupprotoGroupUseLootmaxCB.Location = new Point(11, 58);
            MapGroupprotoGroupUseLootmaxCB.Margin = new Padding(4, 3, 4, 3);
            MapGroupprotoGroupUseLootmaxCB.Name = "MapGroupprotoGroupUseLootmaxCB";
            MapGroupprotoGroupUseLootmaxCB.Size = new Size(94, 19);
            MapGroupprotoGroupUseLootmaxCB.TabIndex = 2;
            MapGroupprotoGroupUseLootmaxCB.Text = "Use Lootmax";
            MapGroupprotoGroupUseLootmaxCB.CheckedChanged += MapGroupprotoGroupUseLootmaxCB_CheckedChanged;
            // 
            // MapgroupprotoGroupNameTB
            // 
            MapgroupprotoGroupNameTB.BackColor = Color.FromArgb(56, 56, 56);
            MapgroupprotoGroupNameTB.BorderStyle = BorderStyle.FixedSingle;
            MapgroupprotoGroupNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            MapgroupprotoGroupNameTB.Location = new Point(55, 28);
            MapgroupprotoGroupNameTB.Margin = new Padding(4, 3, 4, 3);
            MapgroupprotoGroupNameTB.Name = "MapgroupprotoGroupNameTB";
            MapgroupprotoGroupNameTB.Size = new Size(406, 23);
            MapgroupprotoGroupNameTB.TabIndex = 1;
            MapgroupprotoGroupNameTB.TextChanged += MapgroupprotoGroupNameTB_TextChanged;
            // 
            // label147
            // 
            label147.AutoSize = true;
            label147.Location = new Point(8, 30);
            label147.Margin = new Padding(4, 0, 4, 0);
            label147.Name = "label147";
            label147.Size = new Size(39, 15);
            label147.TabIndex = 0;
            label147.Text = "Name";
            // 
            // groupBox64
            // 
            groupBox64.Controls.Add(groupBox62);
            groupBox64.Controls.Add(MapGroupProtoGroupUsageLB);
            groupBox64.Controls.Add(darkButton58);
            groupBox64.Location = new Point(7, 356);
            groupBox64.Margin = new Padding(4, 3, 4, 3);
            groupBox64.Name = "groupBox64";
            groupBox64.Padding = new Padding(4, 3, 4, 3);
            groupBox64.Size = new Size(472, 174);
            groupBox64.TabIndex = 73;
            groupBox64.TabStop = false;
            groupBox64.Text = "Usage";
            // 
            // groupBox62
            // 
            groupBox62.Controls.Add(darkButton56);
            groupBox62.Controls.Add(MapGroupProtoUsageCB);
            groupBox62.Location = new Point(230, 32);
            groupBox62.Margin = new Padding(4, 3, 4, 3);
            groupBox62.Name = "groupBox62";
            groupBox62.Padding = new Padding(4, 3, 4, 3);
            groupBox62.Size = new Size(236, 127);
            groupBox62.TabIndex = 9;
            groupBox62.TabStop = false;
            groupBox62.Text = "Add Usage";
            // 
            // darkButton56
            // 
            darkButton56.FlatStyle = FlatStyle.Flat;
            darkButton56.Location = new Point(7, 70);
            darkButton56.Margin = new Padding(4, 3, 4, 3);
            darkButton56.BackColor = Color.FromArgb(76, 194, 255);
            darkButton56.FlatAppearance.BorderSize = 0;
            darkButton56.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            darkButton56.ForeColor = Color.Black;
            darkButton56.UseVisualStyleBackColor = false;
            darkButton56.Name = "darkButton56";
            darkButton56.Size = new Size(221, 51);
            darkButton56.TabIndex = 3;
            darkButton56.Text = "Add Selected";
            darkButton56.Click += darkButton56_Click;
            // 
            // MapGroupProtoUsageCB
            // 
            MapGroupProtoUsageCB.BackColor = Color.FromArgb(56, 56, 56);
            MapGroupProtoUsageCB.ForeColor = Color.FromArgb(230, 230, 230);
            MapGroupProtoUsageCB.FormattingEnabled = true;
            MapGroupProtoUsageCB.Location = new Point(7, 39);
            MapGroupProtoUsageCB.Margin = new Padding(4, 3, 4, 3);
            MapGroupProtoUsageCB.Name = "MapGroupProtoUsageCB";
            MapGroupProtoUsageCB.Size = new Size(221, 23);
            MapGroupProtoUsageCB.TabIndex = 1;
            // 
            // MapGroupProtoGroupUsageLB
            // 
            MapGroupProtoGroupUsageLB.BackColor = Color.FromArgb(56, 56, 56);
            MapGroupProtoGroupUsageLB.DrawMode = DrawMode.OwnerDrawFixed;
            MapGroupProtoGroupUsageLB.ForeColor = Color.FromArgb(230, 230, 230);
            MapGroupProtoGroupUsageLB.FormattingEnabled = true;
            MapGroupProtoGroupUsageLB.Location = new Point(9, 34);
            MapGroupProtoGroupUsageLB.Margin = new Padding(4, 3, 4, 3);
            MapGroupProtoGroupUsageLB.BorderStyle = BorderStyle.None;
            MapGroupProtoGroupUsageLB.Name = "MapGroupProtoGroupUsageLB";
            MapGroupProtoGroupUsageLB.Size = new Size(213, 84);
            MapGroupProtoGroupUsageLB.TabIndex = 59;
            MapGroupProtoGroupUsageLB.DrawItem += listBox_DrawItem;
            // 
            // darkButton58
            // 
            darkButton58.FlatStyle = FlatStyle.Flat;
            darkButton58.Location = new Point(9, 120);
            darkButton58.Margin = new Padding(4, 3, 4, 3);
            darkButton58.BackColor = Color.FromArgb(56, 56, 56);
            darkButton58.FlatAppearance.BorderSize = 0;
            darkButton58.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton58.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton58.UseVisualStyleBackColor = false;
            darkButton58.Name = "darkButton58";
            darkButton58.Size = new Size(214, 27);
            darkButton58.TabIndex = 60;
            darkButton58.Text = "Remove Selected";
            darkButton58.Click += darkButton58_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox68);
            groupBox1.Controls.Add(groupBox70);
            groupBox1.Controls.Add(groupBox64);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(493, 546);
            groupBox1.TabIndex = 76;
            groupBox1.TabStop = false;
            groupBox1.Text = "Group Info";
            // 
            // prototypeGroupControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "prototypeGroupControl";
            Size = new Size(501, 556);
            groupBox70.ResumeLayout(false);
            tiersHost.ResumeLayout(false);
            tabControl24.ResumeLayout(false);
            tabPage20.ResumeLayout(false);
            tabPage21.ResumeLayout(false);
            groupBox68.ResumeLayout(false);
            groupBox68.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MapGroupProtoGroupUseLootMaxNUD).EndInit();
            groupBox64.ResumeLayout(false);
            groupBox62.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox70;
        private Button darkButton63;
        private RadioButton setDefsRB;
        private RadioButton userDefsRB;
        private Panel tiersHost;
        private TabControl tabControl24;
        private TabPage tabPage20;
        private FlowLayoutPanel flowLayoutPanel2;
        private TabPage tabPage21;
        private Day2eEditor.DarkGroupBox groupBox68;
        private Day2eEditor.DarkNumericUpDown MapGroupProtoGroupUseLootMaxNUD;
        private Day2eEditor.DarkCheckBox MapGroupprotoGroupUseLootmaxCB;
        private Day2eEditor.DarkTextBox MapgroupprotoGroupNameTB;
        private Label label147;
        private Day2eEditor.DarkGroupBox groupBox64;
        private Day2eEditor.DarkGroupBox groupBox62;
        private Button darkButton56;
        private Day2eEditor.DarkComboBox MapGroupProtoUsageCB;
        private ListBox MapGroupProtoGroupUsageLB;
        private Button darkButton58;
        private FlowLayoutPanel flowLayoutPanel1;
        private Day2eEditor.DarkGroupBox groupBox1;
    }
}
