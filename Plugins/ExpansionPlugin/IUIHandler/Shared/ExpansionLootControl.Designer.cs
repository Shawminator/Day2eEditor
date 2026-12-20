namespace ExpansionPlugin
{
    partial class ExpansionLootControl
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
            components = new System.ComponentModel.Container();
            groupBox1 = new Day2eEditor.DarkGroupBox();
            ExpansionLootTV = new Day2eEditor.MultiSelectTreeView();
            expansionLootVariantGB = new Day2eEditor.DarkGroupBox();
            ExpansionLootitemSetAllRandomChanceButton = new Button();
            ExpansionLootitemSetAllChanceButton = new Button();
            darkLabel1 = new Label();
            darkLabel2 = new Label();
            trackBar2 = new Day2eEditor.DarkTrackBar();
            expansionLootItemGB = new Day2eEditor.DarkGroupBox();
            numericUpDown31 = new Day2eEditor.DarkNumericUpDown();
            darkLabel23 = new Label();
            darkLabel22 = new Label();
            numericUpDown33 = new Day2eEditor.DarkNumericUpDown();
            trackBar1 = new Day2eEditor.DarkTrackBar();
            darkLabel220 = new Label();
            darkLabel12 = new Label();
            numericUpDown12 = new Day2eEditor.DarkNumericUpDown();
            darkLabel251 = new Label();
            ExpansionLootCM = new ContextMenuStrip(components);
            addLootItemsToolStripMenuItem = new ToolStripMenuItem();
            addLootVariantsToolStripMenuItem = new ToolStripMenuItem();
            addAttachmentToolStripMenuItem = new ToolStripMenuItem();
            removeToolStripMenuItem = new ToolStripMenuItem();
            addAttchemntsFromUniversalAttachmentToolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            expansionLootVariantGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            expansionLootItemGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown31).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown33).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown12).BeginInit();
            ExpansionLootCM.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ExpansionLootTV);
            groupBox1.Controls.Add(expansionLootVariantGB);
            groupBox1.Controls.Add(expansionLootItemGB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(654, 812);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Expansion Loot";
            // 
            // ExpansionLootTV
            // 
            ExpansionLootTV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ExpansionLootTV.BackColor = Color.FromArgb(43, 43, 43);
            ExpansionLootTV.CollapseSelectedNodeOnly = true;
            ExpansionLootTV.ForeColor = Color.FromArgb(230, 230, 230);
            ExpansionLootTV.HideSelection = false;
            ExpansionLootTV.LineColor = Color.FromArgb(240, 240, 240);
            ExpansionLootTV.Location = new Point(8, 34);
            ExpansionLootTV.Margin = new Padding(4, 3, 4, 3);
            ExpansionLootTV.BorderStyle = BorderStyle.None;
            ExpansionLootTV.Name = "ExpansionLootTV";
            ExpansionLootTV.Size = new Size(308, 772);
            ExpansionLootTV.TabIndex = 214;
            ExpansionLootTV.AfterSelect += ExpansionLootTV_AfterSelect;
            ExpansionLootTV.NodeMouseClick += ExpansionLootTV_NodeMouseClick;
            // 
            // expansionLootVariantGB
            // 
            expansionLootVariantGB.Controls.Add(ExpansionLootitemSetAllRandomChanceButton);
            expansionLootVariantGB.Controls.Add(ExpansionLootitemSetAllChanceButton);
            expansionLootVariantGB.Controls.Add(darkLabel1);
            expansionLootVariantGB.Controls.Add(darkLabel2);
            expansionLootVariantGB.Controls.Add(trackBar2);
            expansionLootVariantGB.Location = new Point(323, 34);
            expansionLootVariantGB.Margin = new Padding(4, 3, 4, 3);
            expansionLootVariantGB.Name = "expansionLootVariantGB";
            expansionLootVariantGB.Padding = new Padding(4, 3, 4, 3);
            expansionLootVariantGB.Size = new Size(322, 190);
            expansionLootVariantGB.TabIndex = 225;
            expansionLootVariantGB.TabStop = false;
            expansionLootVariantGB.Text = "Expansion Loot Variant";
            expansionLootVariantGB.Visible = false;
            // 
            // ExpansionLootitemSetAllRandomChanceButton
            // 
            ExpansionLootitemSetAllRandomChanceButton.FlatStyle = FlatStyle.Flat;
            ExpansionLootitemSetAllRandomChanceButton.Location = new Point(9, 122);
            ExpansionLootitemSetAllRandomChanceButton.Margin = new Padding(4, 3, 4, 3);
            ExpansionLootitemSetAllRandomChanceButton.BackColor = Color.FromArgb(56, 56, 56);
            ExpansionLootitemSetAllRandomChanceButton.FlatAppearance.BorderSize = 0;
            ExpansionLootitemSetAllRandomChanceButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            ExpansionLootitemSetAllRandomChanceButton.ForeColor = Color.FromArgb(230, 230, 230);
            ExpansionLootitemSetAllRandomChanceButton.UseVisualStyleBackColor = false;
            ExpansionLootitemSetAllRandomChanceButton.Name = "ExpansionLootitemSetAllRandomChanceButton";
            ExpansionLootitemSetAllRandomChanceButton.Size = new Size(304, 27);
            ExpansionLootitemSetAllRandomChanceButton.TabIndex = 225;
            ExpansionLootitemSetAllRandomChanceButton.Text = "Set All Random Chance";
            ExpansionLootitemSetAllRandomChanceButton.Click += ExpansionLootitemSetAllRandomChanceButton_Click;
            // 
            // ExpansionLootitemSetAllChanceButton
            // 
            ExpansionLootitemSetAllChanceButton.FlatStyle = FlatStyle.Flat;
            ExpansionLootitemSetAllChanceButton.Location = new Point(9, 88);
            ExpansionLootitemSetAllChanceButton.Margin = new Padding(4, 3, 4, 3);
            ExpansionLootitemSetAllChanceButton.BackColor = Color.FromArgb(56, 56, 56);
            ExpansionLootitemSetAllChanceButton.FlatAppearance.BorderSize = 0;
            ExpansionLootitemSetAllChanceButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            ExpansionLootitemSetAllChanceButton.ForeColor = Color.FromArgb(230, 230, 230);
            ExpansionLootitemSetAllChanceButton.UseVisualStyleBackColor = false;
            ExpansionLootitemSetAllChanceButton.Name = "ExpansionLootitemSetAllChanceButton";
            ExpansionLootitemSetAllChanceButton.Size = new Size(304, 27);
            ExpansionLootitemSetAllChanceButton.TabIndex = 224;
            ExpansionLootitemSetAllChanceButton.Text = "Set All Selected Chance";
            ExpansionLootitemSetAllChanceButton.Click += ExpansionLootitemSetAllChanceButton_Click;
            // 
            // darkLabel1
            // 
            darkLabel1.AutoSize = true;
            darkLabel1.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel1.Location = new Point(202, 62);
            darkLabel1.Margin = new Padding(4, 0, 4, 0);
            darkLabel1.Name = "darkLabel1";
            darkLabel1.Size = new Size(17, 15);
            darkLabel1.TabIndex = 223;
            darkLabel1.Text = "%";
            // 
            // darkLabel2
            // 
            darkLabel2.AutoSize = true;
            darkLabel2.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel2.Location = new Point(6, 37);
            darkLabel2.Margin = new Padding(4, 0, 4, 0);
            darkLabel2.Name = "darkLabel2";
            darkLabel2.Size = new Size(53, 15);
            darkLabel2.TabIndex = 215;
            darkLabel2.Text = "Chance";
            // 
            // trackBar2
            // 
            trackBar2.LargeChange = 1;
            trackBar2.Location = new Point(96, 27);
            trackBar2.Margin = new Padding(4, 3, 4, 3);
            trackBar2.Maximum = 100;
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(223, 45);
            trackBar2.TabIndex = 216;
            trackBar2.Scroll += trackBar2_Scroll;
            trackBar2.ValueChanged += trackBar2_ValueChanged;
            trackBar2.MouseUp += trackBar2_MouseUp;
            // 
            // expansionLootItemGB
            // 
            expansionLootItemGB.Controls.Add(numericUpDown31);
            expansionLootItemGB.Controls.Add(darkLabel23);
            expansionLootItemGB.Controls.Add(darkLabel22);
            expansionLootItemGB.Controls.Add(numericUpDown33);
            expansionLootItemGB.Controls.Add(trackBar1);
            expansionLootItemGB.Controls.Add(darkLabel220);
            expansionLootItemGB.Controls.Add(darkLabel12);
            expansionLootItemGB.Controls.Add(numericUpDown12);
            expansionLootItemGB.Controls.Add(darkLabel251);
            expansionLootItemGB.Location = new Point(323, 34);
            expansionLootItemGB.Margin = new Padding(4, 3, 4, 3);
            expansionLootItemGB.Name = "expansionLootItemGB";
            expansionLootItemGB.Padding = new Padding(4, 3, 4, 3);
            expansionLootItemGB.Size = new Size(322, 190);
            expansionLootItemGB.TabIndex = 224;
            expansionLootItemGB.TabStop = false;
            expansionLootItemGB.Text = "Expansion Loot Item";
            expansionLootItemGB.Visible = false;
            // 
            // numericUpDown31
            // 
            numericUpDown31.BackColor = Color.FromArgb(56, 56, 56);
            numericUpDown31.DecimalPlaces = 2;
            numericUpDown31.ForeColor = Color.FromArgb(230, 230, 230);
            numericUpDown31.Location = new Point(133, 84);
            numericUpDown31.Margin = new Padding(4, 3, 4, 3);
            numericUpDown31.Minimum = new decimal(new int[] { 2, 0, 0, int.MinValue });
            numericUpDown31.BorderStyle = BorderStyle.None;
            numericUpDown31.TextAlign = HorizontalAlignment.Right;
            numericUpDown31.Name = "numericUpDown31";
            numericUpDown31.Size = new Size(173, 23);
            numericUpDown31.TabIndex = 220;
            numericUpDown31.ValueChanged += numericUpDown31_ValueChanged;
            // 
            // darkLabel23
            // 
            darkLabel23.AutoSize = true;
            darkLabel23.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel23.Location = new Point(202, 62);
            darkLabel23.Margin = new Padding(4, 0, 4, 0);
            darkLabel23.Name = "darkLabel23";
            darkLabel23.Size = new Size(17, 15);
            darkLabel23.TabIndex = 223;
            darkLabel23.Text = "%";
            // 
            // darkLabel22
            // 
            darkLabel22.AutoSize = true;
            darkLabel22.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel22.Location = new Point(6, 37);
            darkLabel22.Margin = new Padding(4, 0, 4, 0);
            darkLabel22.Name = "darkLabel22";
            darkLabel22.Size = new Size(53, 15);
            darkLabel22.TabIndex = 215;
            darkLabel22.Text = "Chance";
            // 
            // numericUpDown33
            // 
            numericUpDown33.BackColor = Color.FromArgb(56, 56, 56);
            numericUpDown33.ForeColor = Color.FromArgb(230, 230, 230);
            numericUpDown33.Location = new Point(133, 141);
            numericUpDown33.Margin = new Padding(4, 3, 4, 3);
            numericUpDown33.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            numericUpDown33.BorderStyle = BorderStyle.None;
            numericUpDown33.TextAlign = HorizontalAlignment.Right;
            numericUpDown33.Name = "numericUpDown33";
            numericUpDown33.Size = new Size(172, 23);
            numericUpDown33.TabIndex = 222;
            numericUpDown33.ValueChanged += numericUpDown33_ValueChanged;
            // 
            // trackBar1
            // 
            trackBar1.LargeChange = 1;
            trackBar1.Location = new Point(96, 27);
            trackBar1.Margin = new Padding(4, 3, 4, 3);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(223, 45);
            trackBar1.TabIndex = 216;
            trackBar1.Scroll += trackBar1_Scroll;
            trackBar1.ValueChanged += trackBar1_ValueChanged;
            trackBar1.MouseUp += trackBar1_MouseUp;
            // 
            // darkLabel220
            // 
            darkLabel220.AutoSize = true;
            darkLabel220.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel220.Location = new Point(6, 144);
            darkLabel220.Margin = new Padding(4, 0, 4, 0);
            darkLabel220.Name = "darkLabel220";
            darkLabel220.Size = new Size(64, 15);
            darkLabel220.TabIndex = 221;
            darkLabel220.Text = "Min Count";
            // 
            // darkLabel12
            // 
            darkLabel12.AutoSize = true;
            darkLabel12.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel12.Location = new Point(6, 114);
            darkLabel12.Margin = new Padding(4, 0, 4, 0);
            darkLabel12.Name = "darkLabel12";
            darkLabel12.Size = new Size(65, 15);
            darkLabel12.TabIndex = 217;
            darkLabel12.Text = "Max Count";
            // 
            // numericUpDown12
            // 
            numericUpDown12.BackColor = Color.FromArgb(56, 56, 56);
            numericUpDown12.ForeColor = Color.FromArgb(230, 230, 230);
            numericUpDown12.Location = new Point(133, 111);
            numericUpDown12.Margin = new Padding(4, 3, 4, 3);
            numericUpDown12.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            numericUpDown12.BorderStyle = BorderStyle.None;
            numericUpDown12.TextAlign = HorizontalAlignment.Right;
            numericUpDown12.Name = "numericUpDown12";
            numericUpDown12.Size = new Size(173, 23);
            numericUpDown12.TabIndex = 218;
            numericUpDown12.ValueChanged += numericUpDown12_ValueChanged;
            // 
            // darkLabel251
            // 
            darkLabel251.AutoSize = true;
            darkLabel251.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel251.Location = new Point(6, 86);
            darkLabel251.Margin = new Padding(4, 0, 4, 0);
            darkLabel251.Name = "darkLabel251";
            darkLabel251.Size = new Size(96, 15);
            darkLabel251.TabIndex = 219;
            darkLabel251.Text = "Quantity Percent";
            // 
            // ExpansionLootCM
            // 
            ExpansionLootCM.BackColor = Color.FromArgb(60, 63, 65);
            ExpansionLootCM.Items.AddRange(new ToolStripItem[] { addLootItemsToolStripMenuItem, addLootVariantsToolStripMenuItem, addAttachmentToolStripMenuItem, removeToolStripMenuItem, addAttchemntsFromUniversalAttachmentToolStripMenuItem });
            ExpansionLootCM.Name = "TypesCM";
            ExpansionLootCM.ShowImageMargin = false;
            ExpansionLootCM.Size = new Size(289, 136);
            // 
            // addLootItemsToolStripMenuItem
            // 
            addLootItemsToolStripMenuItem.ForeColor = Color.FromArgb(230, 230, 230);
            addLootItemsToolStripMenuItem.Name = "addLootItemsToolStripMenuItem";
            addLootItemsToolStripMenuItem.Size = new Size(282, 22);
            addLootItemsToolStripMenuItem.Text = "Add Items";
            addLootItemsToolStripMenuItem.Click += addLootItemsToolStripMenuItem_Click;
            // 
            // addLootVariantsToolStripMenuItem
            // 
            addLootVariantsToolStripMenuItem.ForeColor = Color.FromArgb(230, 230, 230);
            addLootVariantsToolStripMenuItem.Name = "addLootVariantsToolStripMenuItem";
            addLootVariantsToolStripMenuItem.Size = new Size(282, 22);
            addLootVariantsToolStripMenuItem.Text = "Add Variants";
            addLootVariantsToolStripMenuItem.Click += addLootVariantsToolStripMenuItem_Click;
            // 
            // addAttachmentToolStripMenuItem
            // 
            addAttachmentToolStripMenuItem.ForeColor = Color.FromArgb(230, 230, 230);
            addAttachmentToolStripMenuItem.Name = "addAttachmentToolStripMenuItem";
            addAttachmentToolStripMenuItem.Size = new Size(282, 22);
            addAttachmentToolStripMenuItem.Text = "Add Attachment";
            addAttachmentToolStripMenuItem.Click += addAttachmentToolStripMenuItem_Click;
            // 
            // removeToolStripMenuItem
            // 
            removeToolStripMenuItem.ForeColor = Color.FromArgb(230, 230, 230);
            removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            removeToolStripMenuItem.Size = new Size(282, 22);
            removeToolStripMenuItem.Text = "Remove";
            removeToolStripMenuItem.Click += removeToolStripMenuItem_Click;
            // 
            // addAttchemntsFromUniversalAttachmentToolStripMenuItem
            // 
            addAttchemntsFromUniversalAttachmentToolStripMenuItem.ForeColor = Color.FromArgb(230, 230, 230);
            addAttchemntsFromUniversalAttachmentToolStripMenuItem.Name = "addAttchemntsFromUniversalAttachmentToolStripMenuItem";
            addAttchemntsFromUniversalAttachmentToolStripMenuItem.Size = new Size(288, 22);
            addAttchemntsFromUniversalAttachmentToolStripMenuItem.Text = "Add Attachments from Universal Attachment";
            addAttchemntsFromUniversalAttachmentToolStripMenuItem.Click += addAttchemntsFromUniversalAttachmentToolStripMenuItem_Click;
            // 
            // ExpansionLootControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionLootControl";
            Size = new Size(654, 812);
            groupBox1.ResumeLayout(false);
            expansionLootVariantGB.ResumeLayout(false);
            expansionLootVariantGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            expansionLootItemGB.ResumeLayout(false);
            expansionLootItemGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown31).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown33).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown12).EndInit();
            ExpansionLootCM.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Day2eEditor.MultiSelectTreeView ExpansionLootTV;
        private Day2eEditor.DarkGroupBox expansionLootItemGB;
        private Day2eEditor.DarkNumericUpDown numericUpDown31;
        private Label darkLabel23;
        private Label darkLabel22;
        private Day2eEditor.DarkNumericUpDown numericUpDown33;
        private Day2eEditor.DarkTrackBar trackBar1;
        private Label darkLabel220;
        private Label darkLabel12;
        private Day2eEditor.DarkNumericUpDown numericUpDown12;
        private Label darkLabel251;
        private Day2eEditor.DarkGroupBox expansionLootVariantGB;
        private Button ExpansionLootitemSetAllRandomChanceButton;
        private Button ExpansionLootitemSetAllChanceButton;
        private Label darkLabel1;
        private Label darkLabel2;
        private Day2eEditor.DarkTrackBar trackBar2;
        private ContextMenuStrip ExpansionLootCM;
        private ToolStripMenuItem addLootItemsToolStripMenuItem;
        private ToolStripMenuItem addLootVariantsToolStripMenuItem;
        private ToolStripMenuItem addAttachmentToolStripMenuItem;
        private ToolStripMenuItem removeToolStripMenuItem;
        private ToolStripMenuItem addAttchemntsFromUniversalAttachmentToolStripMenuItem;
    }
}
