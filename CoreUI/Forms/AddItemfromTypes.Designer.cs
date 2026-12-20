namespace Day2eEditor
{
    partial class AddItemfromTypes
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            darkButton1 = new Button();
            darkButton2 = new Button();
            listBox1 = new ListBox();
            darkButton3 = new Button();
            darkButton4 = new Button();
            darkButton5 = new Button();
            darkTextBox1 = new Day2eEditor.DarkTextBox();
            darkButton6 = new Button();
            darkButton7 = new Button();
            treeViewMS1 = new MultiSelectTreeView();
            typesRB = new RadioButton();
            stringRB = new RadioButton();
            tabsHost = new Panel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            darkButton8 = new Button();
            richTextBox1 = new RichTextBox();
            tabsHost.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // darkButton1
            // 
            darkButton1.DialogResult = DialogResult.OK;
            darkButton1.FlatStyle = FlatStyle.Flat;
            darkButton1.Location = new Point(644, 476);
            darkButton1.Margin = new Padding(4, 3, 4, 3);
            darkButton1.BackColor = Color.FromArgb(76, 194, 255);
            darkButton1.FlatAppearance.BorderSize = 0;
            darkButton1.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            darkButton1.ForeColor = Color.Black;
            darkButton1.UseVisualStyleBackColor = false;
            darkButton1.Name = "darkButton1";
            darkButton1.Size = new Size(124, 27);
            darkButton1.TabIndex = 10;
            darkButton1.Text = "OK";
            // 
            // darkButton2
            // 
            darkButton2.DialogResult = DialogResult.Cancel;
            darkButton2.FlatStyle = FlatStyle.Flat;
            darkButton2.Location = new Point(513, 476);
            darkButton2.Margin = new Padding(4, 3, 4, 3);
            darkButton2.BackColor = Color.FromArgb(56, 56, 56);
            darkButton2.FlatAppearance.BorderSize = 0;
            darkButton2.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton2.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton2.UseVisualStyleBackColor = false;
            darkButton2.Name = "darkButton2";
            darkButton2.Size = new Size(124, 27);
            darkButton2.TabIndex = 11;
            darkButton2.Text = "Cancel";
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.FromArgb(56, 56, 56);
            listBox1.DrawMode = DrawMode.OwnerDrawFixed;
            listBox1.ForeColor = Color.FromArgb(230, 230, 230);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(513, 37);
            listBox1.Margin = new Padding(4, 3, 4, 3);
            listBox1.BorderStyle = BorderStyle.None;
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            listBox1.Size = new Size(254, 420);
            listBox1.TabIndex = 12;
            listBox1.DrawItem += listBox_DrawItem;
            // 
            // darkButton3
            // 
            darkButton3.FlatStyle = FlatStyle.Flat;
            darkButton3.Location = new Point(516, 7);
            darkButton3.Margin = new Padding(4, 3, 4, 3);
            darkButton3.BackColor = Color.FromArgb(56, 56, 56);
            darkButton3.FlatAppearance.BorderSize = 0;
            darkButton3.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton3.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton3.UseVisualStyleBackColor = false;
            darkButton3.Name = "darkButton3";
            darkButton3.Size = new Size(124, 27);
            darkButton3.TabIndex = 14;
            darkButton3.Text = "Remove from List";
            darkButton3.Click += RemoveItemsButton_Click;
            // 
            // darkButton4
            // 
            darkButton4.FlatStyle = FlatStyle.Flat;
            darkButton4.Location = new Point(646, 7);
            darkButton4.Margin = new Padding(4, 3, 4, 3);
            darkButton4.BackColor = Color.FromArgb(76, 194, 255);
            darkButton4.FlatAppearance.BorderSize = 0;
            darkButton4.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            darkButton4.ForeColor = Color.Black;
            darkButton4.UseVisualStyleBackColor = false;
            darkButton4.Name = "darkButton4";
            darkButton4.Size = new Size(124, 27);
            darkButton4.TabIndex = 13;
            darkButton4.Text = "Add To List";
            darkButton4.Click += darkButton4_Click;
            // 
            // darkButton5
            // 
            darkButton5.FlatStyle = FlatStyle.Flat;
            darkButton5.Location = new Point(372, 7);
            darkButton5.Margin = new Padding(4, 3, 4, 3);
            darkButton5.BackColor = Color.FromArgb(56, 56, 56);
            darkButton5.FlatAppearance.BorderSize = 0;
            darkButton5.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton5.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton5.UseVisualStyleBackColor = false;
            darkButton5.Name = "darkButton5";
            darkButton5.Size = new Size(124, 27);
            darkButton5.TabIndex = 15;
            darkButton5.Tag = "HideUsed";
            darkButton5.Text = "Hide Used Types";
            darkButton5.Click += darkButton5_Click;
            // 
            // darkTextBox1
            // 
            darkTextBox1.BackColor = Color.FromArgb(56, 56, 56);
            darkTextBox1.BorderStyle = BorderStyle.FixedSingle;
            darkTextBox1.ForeColor = Color.FromArgb(230, 230, 230);
            darkTextBox1.Location = new Point(7, 7);
            darkTextBox1.Margin = new Padding(4, 3, 4, 3);
            darkTextBox1.Name = "darkTextBox1";
            darkTextBox1.Size = new Size(225, 23);
            darkTextBox1.TabIndex = 16;
            // 
            // darkButton6
            // 
            darkButton6.FlatStyle = FlatStyle.Flat;
            darkButton6.Location = new Point(239, 7);
            darkButton6.Margin = new Padding(4, 3, 4, 3);
            darkButton6.BackColor = Color.FromArgb(56, 56, 56);
            darkButton6.FlatAppearance.BorderSize = 0;
            darkButton6.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton6.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton6.UseVisualStyleBackColor = false;
            darkButton6.Name = "darkButton6";
            darkButton6.Size = new Size(48, 27);
            darkButton6.TabIndex = 17;
            darkButton6.Text = "Find";
            darkButton6.Click += darkButton6_Click;
            // 
            // darkButton7
            // 
            darkButton7.FlatStyle = FlatStyle.Flat;
            darkButton7.Location = new Point(290, 7);
            darkButton7.Margin = new Padding(4, 3, 4, 3);
            darkButton7.BackColor = Color.FromArgb(56, 56, 56);
            darkButton7.FlatAppearance.BorderSize = 0;
            darkButton7.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton7.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton7.UseVisualStyleBackColor = false;
            darkButton7.Name = "darkButton7";
            darkButton7.Size = new Size(75, 27);
            darkButton7.TabIndex = 18;
            darkButton7.Text = "Find Next";
            darkButton7.Visible = false;
            darkButton7.Click += darkButton7_Click;
            // 
            // treeViewMS1
            // 
            treeViewMS1.BackColor = Color.FromArgb(43, 43, 43);
            treeViewMS1.ForeColor = Color.FromArgb(230, 230, 230);
            treeViewMS1.HideSelection = false;
            treeViewMS1.LineColor = Color.FromArgb(240, 240, 240);
            treeViewMS1.Location = new Point(7, 37);
            treeViewMS1.Margin = new Padding(4, 3, 4, 3);
            treeViewMS1.BorderStyle = BorderStyle.None;
            treeViewMS1.Name = "treeViewMS1";
            treeViewMS1.Size = new Size(488, 427);
            treeViewMS1.TabIndex = 19;
            treeViewMS1.NodeMouseClick += treeView1_NodeMouseClick;
            treeViewMS1.NodeMouseDoubleClick += treeView1_NodeMouseDoubleClick;
            // 
            // typesRB
            // 
            typesRB.Appearance = Appearance.Button;
            typesRB.BackColor = Color.FromArgb(56, 56, 56);
            typesRB.Checked = true;
            typesRB.FlatAppearance.BorderSize = 0;
            typesRB.FlatAppearance.CheckedBackColor = Color.FromArgb(85, 85, 85);
            typesRB.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            typesRB.FlatStyle = FlatStyle.Flat;
            typesRB.ForeColor = Color.FromArgb(230, 230, 230);
            typesRB.Location = new Point(8, 7);
            typesRB.Name = "typesRB";
            typesRB.Size = new Size(121, 26);
            typesRB.TabIndex = 21;
            typesRB.TabStop = true;
            typesRB.Text = "Add from Types";
            typesRB.TextAlign = ContentAlignment.MiddleCenter;
            typesRB.UseVisualStyleBackColor = false;
            typesRB.CheckedChanged += TabModeRB_CheckedChanged;
            // 
            // stringRB
            // 
            stringRB.Appearance = Appearance.Button;
            stringRB.BackColor = Color.FromArgb(56, 56, 56);
            stringRB.FlatAppearance.BorderSize = 0;
            stringRB.FlatAppearance.CheckedBackColor = Color.FromArgb(85, 85, 85);
            stringRB.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            stringRB.FlatStyle = FlatStyle.Flat;
            stringRB.ForeColor = Color.FromArgb(230, 230, 230);
            stringRB.Location = new Point(133, 7);
            stringRB.Name = "stringRB";
            stringRB.Size = new Size(121, 26);
            stringRB.TabIndex = 22;
            stringRB.TabStop = true;
            stringRB.Text = "Add from String";
            stringRB.TextAlign = ContentAlignment.MiddleCenter;
            stringRB.UseVisualStyleBackColor = false;
            stringRB.CheckedChanged += TabModeRB_CheckedChanged;
            // 
            // tabsHost
            // 
            tabsHost.Controls.Add(tabControl1);
            tabsHost.Location = new Point(4, 40);
            tabsHost.Name = "tabsHost";
            tabsHost.Size = new Size(501, 467);
            tabsHost.TabIndex = 20;
            // 
            // tabControl1
            // 
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.Location = new Point(-4, -5);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(509, 476);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(32, 32, 32);
            tabPage1.Controls.Add(darkTextBox1);
            tabPage1.Controls.Add(treeViewMS1);
            tabPage1.Controls.Add(darkButton5);
            tabPage1.Controls.Add(darkButton7);
            tabPage1.Controls.Add(darkButton6);
            tabPage1.ForeColor = Color.FromArgb(230, 230, 230);
            tabPage1.Location = new Point(4, 5);
            tabPage1.Margin = new Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 3, 4, 3);
            tabPage1.UseVisualStyleBackColor = false;
            tabPage1.Size = new Size(501, 467);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Add from Types";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(32, 32, 32);
            tabPage2.Controls.Add(darkButton8);
            tabPage2.Controls.Add(richTextBox1);
            tabPage2.Location = new Point(4, 5);
            tabPage2.Margin = new Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 3, 4, 3);
            tabPage2.UseVisualStyleBackColor = false;
            tabPage2.Size = new Size(501, 467);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Add from String";
            // 
            // darkButton8
            // 
            darkButton8.FlatStyle = FlatStyle.Flat;
            darkButton8.Location = new Point(372, 7);
            darkButton8.Margin = new Padding(4, 3, 4, 3);
            darkButton8.BackColor = Color.FromArgb(56, 56, 56);
            darkButton8.FlatAppearance.BorderSize = 0;
            darkButton8.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton8.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton8.UseVisualStyleBackColor = false;
            darkButton8.Name = "darkButton8";
            darkButton8.Size = new Size(124, 27);
            darkButton8.TabIndex = 16;
            darkButton8.Tag = "HideUsed";
            darkButton8.Text = "Clear Lines";
            darkButton8.Click += darkButton8_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(56, 56, 56);
            richTextBox1.ForeColor = Color.FromArgb(230, 230, 230);
            richTextBox1.Location = new Point(7, 37);
            richTextBox1.Margin = new Padding(4, 3, 4, 3);
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(488, 427);
            richTextBox1.TabIndex = 13;
            richTextBox1.Text = "";
            // 
            // AddItemfromTypes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(783, 507);
            Controls.Add(stringRB);
            Controls.Add(typesRB);
            Controls.Add(tabsHost);
            Controls.Add(darkButton3);
            Controls.Add(darkButton4);
            Controls.Add(listBox1);
            Controls.Add(darkButton2);
            Controls.Add(darkButton1);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            Margin = new Padding(4, 3, 4, 3);
            Name = "AddItemfromTypes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Items from Types";
            Load += AddItemfromTypes_Load;
            tabsHost.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button darkButton1;
        private System.Windows.Forms.Button darkButton2;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button darkButton3;
        private System.Windows.Forms.Button darkButton4;
        private System.Windows.Forms.Button darkButton5;
        private Day2eEditor.DarkTextBox darkTextBox1;
        private System.Windows.Forms.Button darkButton6;
        private System.Windows.Forms.Button darkButton7;
        private MultiSelectTreeView treeViewMS1;
        private RadioButton typesRB;
        private RadioButton stringRB;
        private Panel tabsHost;
        private TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button darkButton8;
    }
}