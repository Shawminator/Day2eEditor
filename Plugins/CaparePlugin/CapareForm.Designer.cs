namespace CaparePlugin
{
    partial class CapareForm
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
            components = new System.ComponentModel.Container();
            searchBox = new Panel();
            searchIcon = new Label();
            toolTip1 = new ToolTip(components);
            panel1 = new Panel();
            NextButton = new Button();
            FindButton = new Button();
            txtSearch = new Day2eEditor.DarkTextBox();
            OpenFolderButton = new Button();
            SaveButton = new Button();
            splitContainer1 = new SplitContainer();
            CapareTV = new Day2eEditor.MultiSelectTreeView();
            _mapControl = new Day2eEditor.MapViewerControl();
            CapareCM = new ContextMenuStrip(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            searchBox.SuspendLayout();
            SuspendLayout();
            //
            // panel1
            //
            panel1.Controls.Add(NextButton);
            panel1.Controls.Add(FindButton);
            panel1.Controls.Add(searchBox);
            panel1.Controls.Add(OpenFolderButton);
            panel1.Controls.Add(SaveButton);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.BackColor = Color.FromArgb(32, 32, 32);
            panel1.Size = new Size(1192, 42);
            panel1.TabIndex = 6;
            //
            // NextButton
            //
            NextButton.FlatStyle = FlatStyle.Flat;
            NextButton.Location = new Point(348, 7);
            NextButton.BackColor = Color.FromArgb(56, 56, 56);
            NextButton.FlatAppearance.BorderSize = 0;
            NextButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            NextButton.ForeColor = Color.FromArgb(230, 230, 230);
            NextButton.Name = "NextButton";
            NextButton.Size = new Size(56, 28);
            NextButton.TabIndex = 9;
            NextButton.Text = "Next";
            NextButton.UseVisualStyleBackColor = false;
            NextButton.Click += NextButton_Click;
            //
            // FindButton
            //
            FindButton.FlatStyle = FlatStyle.Flat;
            FindButton.Location = new Point(288, 7);
            FindButton.BackColor = Color.FromArgb(56, 56, 56);
            FindButton.FlatAppearance.BorderSize = 0;
            FindButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            FindButton.ForeColor = Color.FromArgb(230, 230, 230);
            FindButton.Name = "FindButton";
            FindButton.Size = new Size(56, 28);
            FindButton.TabIndex = 8;
            FindButton.Text = "Find";
            FindButton.UseVisualStyleBackColor = false;
            FindButton.Click += FindButton_Click;
            // 
            // searchBox
            // 
            searchBox.BackColor = Color.FromArgb(56, 56, 56);
            searchBox.Controls.Add(searchIcon);
            searchBox.Controls.Add(txtSearch);
            searchBox.Location = new Point(84, 7);
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(198, 28);
            searchBox.TabIndex = 4;
            // 
            // searchIcon
            // 
            searchIcon.AutoSize = true;
            searchIcon.Font = new Font("Segoe MDL2 Assets", 9F);
            searchIcon.ForeColor = Color.FromArgb(160, 160, 160);
            searchIcon.Location = new Point(6, 7);
            searchIcon.Name = "searchIcon";
            searchIcon.Size = new Size(16, 16);
            searchIcon.TabIndex = 0;
            searchIcon.Text = "";
            //
            // txtSearch
            //
            txtSearch.BackColor = Color.FromArgb(56, 56, 56);
            txtSearch.ForeColor = Color.FromArgb(230, 230, 230);
            txtSearch.Location = new Point(28, 6);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Name = "txtSearch";
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.Size = new Size(164, 16);
            txtSearch.TabIndex = 7;
            //
            // OpenFolderButton
            //
            OpenFolderButton.FlatStyle = FlatStyle.Flat;
            OpenFolderButton.Location = new Point(46, 7);
            OpenFolderButton.BackColor = Color.FromArgb(56, 56, 56);
            OpenFolderButton.FlatAppearance.BorderSize = 0;
            OpenFolderButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            OpenFolderButton.ForeColor = Color.FromArgb(230, 230, 230);
            OpenFolderButton.Name = "OpenFolderButton";
            OpenFolderButton.Text = "";
            toolTip1.SetToolTip(OpenFolderButton, "Open the folder");
            OpenFolderButton.Font = new Font("Segoe MDL2 Assets", 11F);
            OpenFolderButton.Size = new Size(32, 28);
            OpenFolderButton.TabIndex = 1;
            OpenFolderButton.UseVisualStyleBackColor = false;
            OpenFolderButton.Click += OpenFolderButton_Click;
            //
            // SaveButton
            //
            SaveButton.FlatStyle = FlatStyle.Flat;
            SaveButton.Location = new Point(8, 7);
            SaveButton.BackColor = Color.FromArgb(56, 56, 56);
            SaveButton.FlatAppearance.BorderSize = 0;
            SaveButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            SaveButton.ForeColor = Color.FromArgb(230, 230, 230);
            SaveButton.Name = "SaveButton";
            SaveButton.Text = "";
            toolTip1.SetToolTip(SaveButton, "Save");
            SaveButton.Font = new Font("Segoe MDL2 Assets", 11F);
            SaveButton.Size = new Size(32, 28);
            SaveButton.TabIndex = 0;
            SaveButton.UseVisualStyleBackColor = false;
            SaveButton.Click += SaveButton_Click;
            //
            // splitContainer1
            //
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 42);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.BackColor = Color.FromArgb(32, 32, 32);
            //
            // splitContainer1.Panel1
            //
            splitContainer1.Panel1.Controls.Add(CapareTV);
            splitContainer1.Panel1.Padding = new Padding(6, 6, 0, 6);
            splitContainer1.Panel1.BackColor = Color.FromArgb(43, 43, 43);
            //
            // splitContainer1.Panel2
            //
            splitContainer1.Panel2.Controls.Add(_mapControl);
            splitContainer1.Panel2.AutoScroll = true;
            splitContainer1.Panel2.BackColor = Color.FromArgb(32, 32, 32);
            splitContainer1.Size = new Size(1192, 657);
            splitContainer1.SplitterDistance = 394;
            splitContainer1.SplitterWidth = 6;
            splitContainer1.TabIndex = 5;
            //
            // CapareTV
            //
            CapareTV.BackColor = Color.FromArgb(43, 43, 43);
            CapareTV.CollapseSelectedNodeOnly = true;
            CapareTV.Dock = DockStyle.Fill;
            CapareTV.ForeColor = Color.FromArgb(230, 230, 230);
            CapareTV.HideSelection = false;
            CapareTV.LineColor = Color.FromArgb(110, 110, 110);
            CapareTV.Location = new Point(0, 0);
            CapareTV.BorderStyle = BorderStyle.None;
            CapareTV.Name = "CapareTV";
            CapareTV.Size = new Size(394, 657);
            CapareTV.TabIndex = 0;
            CapareTV.AfterSelect += CapareTV_AfterSelect;
            CapareTV.NodeMouseClick += CapareTV_NodeMouseClick;
            //
            // _mapControl
            //
            _mapControl.Dock = DockStyle.Fill;
            _mapControl.Location = new Point(0, 0);
            _mapControl.Name = "_mapControl";
            _mapControl.Size = new Size(788, 657);
            _mapControl.TabIndex = 1;
            _mapControl.Text = "mapViewerControl1";
            _mapControl.Visible = false;
            //
            // CapareCM
            //
            CapareCM.Name = "CapareCM";
            CapareCM.Size = new Size(61, 4);
            //
            // CapareForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(1192, 688);
            Controls.Add(splitContainer1);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CapareForm";
            Text = "Capare Manager";
            FormClosing += CapareForm_FormClosing;
            FormClosed += CapareForm_FormClosed;
            Load += CapareForm_Load;
            searchBox.ResumeLayout(false);
            searchBox.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button NextButton;
        private Button FindButton;
        private Day2eEditor.DarkTextBox txtSearch;
        private Panel searchBox;
        private Label searchIcon;
        private ToolTip toolTip1;
        private Button OpenFolderButton;
        private Button SaveButton;
        private SplitContainer splitContainer1;
        private Day2eEditor.MultiSelectTreeView CapareTV;
        private Day2eEditor.MapViewerControl _mapControl;
        private ContextMenuStrip CapareCM;
    }
}
