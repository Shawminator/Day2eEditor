namespace ProjectsPlugin
{
    partial class ProjectForm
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
            PluginLB = new Day2eEditor.DarkListView();
            PluginHeader = new ColumnHeader();
            InstalledHeader = new ColumnHeader();
            PluginCM = new ContextMenuStrip(components);
            downloadAndInstallToolStripMenuItem = new ToolStripMenuItem();
            removeToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new Day2eEditor.DarkGroupBox();
            CreateProjectbutton = new Button();
            MissionFoldertoUsebutton = new Button();
            MissionFoldertoUselabel = new Label();
            ProjectMissionFolderTB = new Day2eEditor.DarkTextBox();
            selectProfilefolderNamebutton = new Button();
            ProfileFolderNamelabel = new Label();
            ProjectProfileTB = new Day2eEditor.DarkTextBox();
            SelectProjectFolderbutton = new Button();
            SelectsetupTypeLabel = new Label();
            ProjectTypeComboBox = new Day2eEditor.DarkComboBox();
            SelectProjectFolderlabel = new Label();
            ProjectFolderTB = new Day2eEditor.DarkTextBox();
            ProjectNameLabel = new Label();
            ProjectNameTB = new Day2eEditor.DarkTextBox();
            listBoxProjects = new ListBox();
            ProjectsCM = new ContextMenuStrip(components);
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            groupBox2 = new Day2eEditor.DarkGroupBox();
            groupBox3 = new Day2eEditor.DarkGroupBox();
            button6 = new Button();
            ServerRootTN = new Day2eEditor.DarkTextBox();
            label12 = new Label();
            PortNUD = new Day2eEditor.DarkNumericUpDown();
            PasswordTB = new Day2eEditor.DarkTextBox();
            UsernameTB = new Day2eEditor.DarkTextBox();
            HostTB = new Day2eEditor.DarkTextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            ProtocolCB = new Day2eEditor.DarkComboBox();
            button2 = new Button();
            label6 = new Label();
            EditMapSizeNUD = new Day2eEditor.DarkNumericUpDown();
            label5 = new Label();
            EditMapPathTB = new Day2eEditor.DarkTextBox();
            label4 = new Label();
            EditMissionPathTB = new Day2eEditor.DarkTextBox();
            label3 = new Label();
            EditProfilePathTB = new Day2eEditor.DarkTextBox();
            label2 = new Label();
            EditProjectRootTB = new Day2eEditor.DarkTextBox();
            label1 = new Label();
            EditProjectNameTB = new Day2eEditor.DarkTextBox();
            button1 = new Button();
            button3 = new Button();
            MapAddonsLB = new Day2eEditor.DarkListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            button4 = new Button();
            button5 = new Button();
            PluginCM.SuspendLayout();
            groupBox1.SuspendLayout();
            ProjectsCM.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PortNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EditMapSizeNUD).BeginInit();
            SuspendLayout();
            // 
            // PluginLB
            // 
            PluginLB.BackColor = Color.FromArgb(56, 56, 56);
            PluginLB.Columns.AddRange(new ColumnHeader[] { PluginHeader, InstalledHeader });
            PluginLB.ForeColor = Color.FromArgb(230, 230, 230);
            PluginLB.FullRowSelect = true;
            PluginLB.Location = new Point(12, 41);
            PluginLB.MultiSelect = false;
            PluginLB.BorderStyle = BorderStyle.None;
            PluginLB.Name = "PluginLB";
            PluginLB.Size = new Size(307, 634);
            PluginLB.TabIndex = 1;
            PluginLB.UseCompatibleStateImageBehavior = false;
            PluginLB.View = View.Details;
            PluginLB.MouseDown += PluginLB_MouseDown;
            // 
            // PluginHeader
            // 
            PluginHeader.Text = "Plugins";
            PluginHeader.Width = 200;
            // 
            // InstalledHeader
            // 
            InstalledHeader.Text = "Installed";
            InstalledHeader.Width = 100;
            // 
            // PluginCM
            // 
            PluginCM.BackColor = Color.FromArgb(60, 63, 65);
            PluginCM.Items.AddRange(new ToolStripItem[] { downloadAndInstallToolStripMenuItem, removeToolStripMenuItem });
            PluginCM.Name = "PluginCM";
            PluginCM.ShowImageMargin = false;
            PluginCM.ShowItemToolTips = false;
            PluginCM.Size = new Size(161, 48);
            // 
            // downloadAndInstallToolStripMenuItem
            // 
            downloadAndInstallToolStripMenuItem.ForeColor = Color.FromArgb(230, 230, 230);
            downloadAndInstallToolStripMenuItem.Name = "downloadAndInstallToolStripMenuItem";
            downloadAndInstallToolStripMenuItem.Size = new Size(160, 22);
            downloadAndInstallToolStripMenuItem.Text = "Download and Install";
            downloadAndInstallToolStripMenuItem.Click += downloadAndInstallToolStripMenuItem_Click;
            // 
            // removeToolStripMenuItem
            // 
            removeToolStripMenuItem.ForeColor = Color.FromArgb(230, 230, 230);
            removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            removeToolStripMenuItem.Size = new Size(160, 22);
            removeToolStripMenuItem.Text = "Remove";
            removeToolStripMenuItem.Click += removeToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(CreateProjectbutton);
            groupBox1.Controls.Add(MissionFoldertoUsebutton);
            groupBox1.Controls.Add(MissionFoldertoUselabel);
            groupBox1.Controls.Add(ProjectMissionFolderTB);
            groupBox1.Controls.Add(selectProfilefolderNamebutton);
            groupBox1.Controls.Add(ProfileFolderNamelabel);
            groupBox1.Controls.Add(ProjectProfileTB);
            groupBox1.Controls.Add(SelectProjectFolderbutton);
            groupBox1.Controls.Add(SelectsetupTypeLabel);
            groupBox1.Controls.Add(ProjectTypeComboBox);
            groupBox1.Controls.Add(SelectProjectFolderlabel);
            groupBox1.Controls.Add(ProjectFolderTB);
            groupBox1.Controls.Add(ProjectNameLabel);
            groupBox1.Controls.Add(ProjectNameTB);
            groupBox1.Controls.Add(listBoxProjects);
            groupBox1.Location = new Point(325, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(792, 211);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Projects";
            // 
            // CreateProjectbutton
            // 
            CreateProjectbutton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CreateProjectbutton.BackColor = Color.FromArgb(76, 194, 255);
            CreateProjectbutton.FlatStyle = FlatStyle.Flat;
            CreateProjectbutton.Location = new Point(615, 179);
            CreateProjectbutton.FlatAppearance.BorderSize = 0;
            CreateProjectbutton.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            CreateProjectbutton.ForeColor = Color.Black;
            CreateProjectbutton.Name = "CreateProjectbutton";
            CreateProjectbutton.Size = new Size(171, 23);
            CreateProjectbutton.TabIndex = 11;
            CreateProjectbutton.Text = "Create Project";
            CreateProjectbutton.UseVisualStyleBackColor = false;
            CreateProjectbutton.Click += CreateProjectbutton_Click;
            // 
            // MissionFoldertoUsebutton
            // 
            MissionFoldertoUsebutton.BackColor = Color.FromArgb(56, 56, 56);
            MissionFoldertoUsebutton.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MissionFoldertoUsebutton.ForeColor = Color.FromArgb(230, 230, 230);
            MissionFoldertoUsebutton.Location = new Point(764, 150);
            MissionFoldertoUsebutton.FlatStyle = FlatStyle.Flat;
            MissionFoldertoUsebutton.FlatAppearance.BorderSize = 0;
            MissionFoldertoUsebutton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            MissionFoldertoUsebutton.Name = "MissionFoldertoUsebutton";
            MissionFoldertoUsebutton.Size = new Size(23, 23);
            MissionFoldertoUsebutton.TabIndex = 10;
            MissionFoldertoUsebutton.Text = "+";
            MissionFoldertoUsebutton.UseVisualStyleBackColor = false;
            MissionFoldertoUsebutton.Click += MissionFoldertoUsebutton_Click;
            // 
            // MissionFoldertoUselabel
            // 
            MissionFoldertoUselabel.AutoSize = true;
            MissionFoldertoUselabel.Location = new Point(202, 153);
            MissionFoldertoUselabel.Name = "MissionFoldertoUselabel";
            MissionFoldertoUselabel.Size = new Size(93, 15);
            MissionFoldertoUselabel.TabIndex = 13;
            MissionFoldertoUselabel.Text = "MPMission Path";
            // 
            // ProjectMissionFolderTB
            // 
            ProjectMissionFolderTB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProjectMissionFolderTB.BackColor = Color.FromArgb(56, 56, 56);
            ProjectMissionFolderTB.ForeColor = Color.FromArgb(230, 230, 230);
            ProjectMissionFolderTB.Location = new Point(334, 150);
            ProjectMissionFolderTB.BorderStyle = BorderStyle.FixedSingle;
            ProjectMissionFolderTB.Name = "ProjectMissionFolderTB";
            ProjectMissionFolderTB.Size = new Size(424, 23);
            ProjectMissionFolderTB.TabIndex = 9;
            // 
            // selectProfilefolderNamebutton
            // 
            selectProfilefolderNamebutton.BackColor = Color.FromArgb(56, 56, 56);
            selectProfilefolderNamebutton.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectProfilefolderNamebutton.ForeColor = Color.FromArgb(230, 230, 230);
            selectProfilefolderNamebutton.Location = new Point(764, 121);
            selectProfilefolderNamebutton.FlatStyle = FlatStyle.Flat;
            selectProfilefolderNamebutton.FlatAppearance.BorderSize = 0;
            selectProfilefolderNamebutton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            selectProfilefolderNamebutton.Name = "selectProfilefolderNamebutton";
            selectProfilefolderNamebutton.Size = new Size(23, 23);
            selectProfilefolderNamebutton.TabIndex = 8;
            selectProfilefolderNamebutton.Text = "+";
            selectProfilefolderNamebutton.UseVisualStyleBackColor = false;
            selectProfilefolderNamebutton.Click += selectProfilefolderNamebutton_Click;
            // 
            // ProfileFolderNamelabel
            // 
            ProfileFolderNamelabel.AutoSize = true;
            ProfileFolderNamelabel.Location = new Point(202, 124);
            ProfileFolderNamelabel.Name = "ProfileFolderNamelabel";
            ProfileFolderNamelabel.Size = new Size(68, 15);
            ProfileFolderNamelabel.TabIndex = 10;
            ProfileFolderNamelabel.Text = "Profile Path";
            // 
            // ProjectProfileTB
            // 
            ProjectProfileTB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProjectProfileTB.BackColor = Color.FromArgb(56, 56, 56);
            ProjectProfileTB.ForeColor = Color.FromArgb(230, 230, 230);
            ProjectProfileTB.Location = new Point(334, 121);
            ProjectProfileTB.BorderStyle = BorderStyle.FixedSingle;
            ProjectProfileTB.Name = "ProjectProfileTB";
            ProjectProfileTB.Size = new Size(424, 23);
            ProjectProfileTB.TabIndex = 7;
            // 
            // SelectProjectFolderbutton
            // 
            SelectProjectFolderbutton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SelectProjectFolderbutton.BackColor = Color.FromArgb(56, 56, 56);
            SelectProjectFolderbutton.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectProjectFolderbutton.ForeColor = Color.FromArgb(230, 230, 230);
            SelectProjectFolderbutton.Location = new Point(764, 92);
            SelectProjectFolderbutton.FlatStyle = FlatStyle.Flat;
            SelectProjectFolderbutton.FlatAppearance.BorderSize = 0;
            SelectProjectFolderbutton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            SelectProjectFolderbutton.Name = "SelectProjectFolderbutton";
            SelectProjectFolderbutton.Size = new Size(23, 23);
            SelectProjectFolderbutton.TabIndex = 6;
            SelectProjectFolderbutton.Text = "+";
            SelectProjectFolderbutton.UseVisualStyleBackColor = false;
            SelectProjectFolderbutton.Click += SelectProjectFolderbutton_Click;
            // 
            // SelectsetupTypeLabel
            // 
            SelectsetupTypeLabel.AutoSize = true;
            SelectsetupTypeLabel.Location = new Point(202, 37);
            SelectsetupTypeLabel.Name = "SelectsetupTypeLabel";
            SelectsetupTypeLabel.Size = new Size(72, 15);
            SelectsetupTypeLabel.TabIndex = 6;
            SelectsetupTypeLabel.Text = "Project Type";
            // 
            // ProjectTypeComboBox
            // 
            ProjectTypeComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProjectTypeComboBox.BackColor = Color.FromArgb(56, 56, 56);
            ProjectTypeComboBox.ForeColor = Color.FromArgb(230, 230, 230);
            ProjectTypeComboBox.FormattingEnabled = true;
            ProjectTypeComboBox.ItemHeight = 15;
            ProjectTypeComboBox.Items.AddRange(new object[] { "Create Blank", "Create Project to Existing Project Files" });
            ProjectTypeComboBox.Location = new Point(334, 34);
            ProjectTypeComboBox.Name = "ProjectTypeComboBox";
            ProjectTypeComboBox.Size = new Size(452, 23);
            ProjectTypeComboBox.TabIndex = 3;
            ProjectTypeComboBox.SelectedIndexChanged += ProjectTypeComboBox_SelectedIndexChanged;
            // 
            // SelectProjectFolderlabel
            // 
            SelectProjectFolderlabel.AutoSize = true;
            SelectProjectFolderlabel.Location = new Point(202, 95);
            SelectProjectFolderlabel.Name = "SelectProjectFolderlabel";
            SelectProjectFolderlabel.Size = new Size(72, 15);
            SelectProjectFolderlabel.TabIndex = 4;
            SelectProjectFolderlabel.Text = "Project Root";
            // 
            // ProjectFolderTB
            // 
            ProjectFolderTB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProjectFolderTB.BackColor = Color.FromArgb(56, 56, 56);
            ProjectFolderTB.ForeColor = Color.FromArgb(230, 230, 230);
            ProjectFolderTB.Location = new Point(334, 92);
            ProjectFolderTB.BorderStyle = BorderStyle.FixedSingle;
            ProjectFolderTB.Name = "ProjectFolderTB";
            ProjectFolderTB.Size = new Size(424, 23);
            ProjectFolderTB.TabIndex = 5;
            // 
            // ProjectNameLabel
            // 
            ProjectNameLabel.AutoSize = true;
            ProjectNameLabel.Location = new Point(202, 66);
            ProjectNameLabel.Name = "ProjectNameLabel";
            ProjectNameLabel.Size = new Size(79, 15);
            ProjectNameLabel.TabIndex = 2;
            ProjectNameLabel.Text = "Project Name";
            // 
            // ProjectNameTB
            // 
            ProjectNameTB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProjectNameTB.BackColor = Color.FromArgb(56, 56, 56);
            ProjectNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            ProjectNameTB.Location = new Point(334, 63);
            ProjectNameTB.BorderStyle = BorderStyle.FixedSingle;
            ProjectNameTB.Name = "ProjectNameTB";
            ProjectNameTB.Size = new Size(424, 23);
            ProjectNameTB.TabIndex = 4;
            // 
            // listBoxProjects
            // 
            listBoxProjects.BackColor = Color.FromArgb(56, 56, 56);
            listBoxProjects.ForeColor = Color.FromArgb(230, 230, 230);
            listBoxProjects.FormattingEnabled = true;
            listBoxProjects.Location = new Point(6, 34);
            listBoxProjects.BorderStyle = BorderStyle.None;
            listBoxProjects.Name = "listBoxProjects";
            listBoxProjects.Size = new Size(180, 169);
            listBoxProjects.TabIndex = 0;
            listBoxProjects.SelectedIndexChanged += listBoxProjects_SelectedIndexChanged;
            listBoxProjects.MouseDown += listBoxProjects_MouseDown;
            // 
            // ProjectsCM
            // 
            ProjectsCM.BackColor = Color.FromArgb(60, 63, 65);
            ProjectsCM.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2 });
            ProjectsCM.Name = "PluginCM";
            ProjectsCM.ShowImageMargin = false;
            ProjectsCM.ShowItemToolTips = false;
            ProjectsCM.Size = new Size(116, 48);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.ForeColor = Color.FromArgb(230, 230, 230);
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(115, 22);
            toolStripMenuItem1.Text = "Set as Active";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.ForeColor = Color.FromArgb(230, 230, 230);
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(115, 22);
            toolStripMenuItem2.Text = "Remove";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(groupBox3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(EditMapSizeNUD);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(EditMapPathTB);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(EditMissionPathTB);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(EditProfilePathTB);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(EditProjectRootTB);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(EditProjectNameTB);
            groupBox2.Location = new Point(325, 229);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(623, 482);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Highlighted Project";
            groupBox2.Visible = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button6);
            groupBox3.Controls.Add(ServerRootTN);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(PortNUD);
            groupBox3.Controls.Add(PasswordTB);
            groupBox3.Controls.Add(UsernameTB);
            groupBox3.Controls.Add(HostTB);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(ProtocolCB);
            groupBox3.Location = new Point(15, 208);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(597, 225);
            groupBox3.TabIndex = 25;
            groupBox3.TabStop = false;
            groupBox3.Text = "Server Connection Settings";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(56, 56, 56);
            button6.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.FromArgb(230, 230, 230);
            button6.Location = new Point(561, 152);
            button6.FlatStyle = FlatStyle.Flat;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button6.Name = "button6";
            button6.Size = new Size(23, 23);
            button6.TabIndex = 36;
            button6.Text = "🙈";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // ServerRootTN
            // 
            ServerRootTN.BackColor = Color.FromArgb(56, 56, 56);
            ServerRootTN.ForeColor = Color.FromArgb(230, 230, 230);
            ServerRootTN.Location = new Point(132, 181);
            ServerRootTN.BorderStyle = BorderStyle.FixedSingle;
            ServerRootTN.Name = "ServerRootTN";
            ServerRootTN.Size = new Size(452, 23);
            ServerRootTN.TabIndex = 23;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(12, 184);
            label12.Name = "label12";
            label12.Size = new Size(67, 15);
            label12.TabIndex = 35;
            label12.Text = "Server Root";
            // 
            // PortNUD
            // 
            PortNUD.BackColor = Color.FromArgb(56, 56, 56);
            PortNUD.ForeColor = Color.FromArgb(230, 230, 230);
            PortNUD.Location = new Point(132, 63);
            PortNUD.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            PortNUD.BorderStyle = BorderStyle.None;
            PortNUD.TextAlign = HorizontalAlignment.Right;
            PortNUD.Name = "PortNUD";
            PortNUD.Size = new Size(148, 23);
            PortNUD.TabIndex = 19;
            // 
            // PasswordTB
            // 
            PasswordTB.BackColor = Color.FromArgb(56, 56, 56);
            PasswordTB.ForeColor = Color.FromArgb(230, 230, 230);
            PasswordTB.Location = new Point(132, 152);
            PasswordTB.BorderStyle = BorderStyle.FixedSingle;
            PasswordTB.Name = "PasswordTB";
            PasswordTB.Size = new Size(424, 23);
            PasswordTB.TabIndex = 22;
            PasswordTB.UseSystemPasswordChar = true;
            // 
            // UsernameTB
            // 
            UsernameTB.BackColor = Color.FromArgb(56, 56, 56);
            UsernameTB.ForeColor = Color.FromArgb(230, 230, 230);
            UsernameTB.Location = new Point(132, 123);
            UsernameTB.BorderStyle = BorderStyle.FixedSingle;
            UsernameTB.Name = "UsernameTB";
            UsernameTB.Size = new Size(452, 23);
            UsernameTB.TabIndex = 21;
            // 
            // HostTB
            // 
            HostTB.BackColor = Color.FromArgb(56, 56, 56);
            HostTB.ForeColor = Color.FromArgb(230, 230, 230);
            HostTB.Location = new Point(132, 94);
            HostTB.BorderStyle = BorderStyle.FixedSingle;
            HostTB.Name = "HostTB";
            HostTB.Size = new Size(452, 23);
            HostTB.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(12, 155);
            label11.Name = "label11";
            label11.Size = new Size(57, 15);
            label11.TabIndex = 29;
            label11.Text = "Password";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(9, 126);
            label10.Name = "label10";
            label10.Size = new Size(60, 15);
            label10.TabIndex = 28;
            label10.Text = "Username";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 65);
            label9.Name = "label9";
            label9.Size = new Size(29, 15);
            label9.TabIndex = 27;
            label9.Text = "Port";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(9, 97);
            label8.Name = "label8";
            label8.Size = new Size(32, 15);
            label8.TabIndex = 26;
            label8.Text = "Host";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 37);
            label7.Name = "label7";
            label7.Size = new Size(117, 15);
            label7.TabIndex = 25;
            label7.Text = "Connection Protocol";
            // 
            // ProtocolCB
            // 
            ProtocolCB.BackColor = Color.FromArgb(56, 56, 56);
            ProtocolCB.ForeColor = Color.FromArgb(230, 230, 230);
            ProtocolCB.FormattingEnabled = true;
            ProtocolCB.Location = new Point(132, 34);
            ProtocolCB.Name = "ProtocolCB";
            ProtocolCB.Size = new Size(452, 23);
            ProtocolCB.TabIndex = 18;
            ProtocolCB.SelectedIndexChanged += ProtocolCB_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(76, 194, 255);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(15, 439);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            button2.ForeColor = Color.Black;
            button2.Name = "button2";
            button2.Size = new Size(597, 23);
            button2.TabIndex = 24;
            button2.Text = "Save Changes";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 181);
            label6.Name = "label6";
            label6.Size = new Size(10, 15);
            label6.TabIndex = 19;
            label6.Text = " ";
            // 
            // EditMapSizeNUD
            // 
            EditMapSizeNUD.BackColor = Color.FromArgb(56, 56, 56);
            EditMapSizeNUD.ForeColor = Color.FromArgb(230, 230, 230);
            EditMapSizeNUD.Location = new Point(147, 179);
            EditMapSizeNUD.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            EditMapSizeNUD.BorderStyle = BorderStyle.None;
            EditMapSizeNUD.TextAlign = HorizontalAlignment.Right;
            EditMapSizeNUD.Name = "EditMapSizeNUD";
            EditMapSizeNUD.Size = new Size(148, 23);
            EditMapSizeNUD.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 153);
            label5.Name = "label5";
            label5.Size = new Size(102, 15);
            label5.TabIndex = 17;
            label5.Text = "Relative Map Path";
            // 
            // EditMapPathTB
            // 
            EditMapPathTB.BackColor = Color.FromArgb(56, 56, 56);
            EditMapPathTB.ForeColor = Color.FromArgb(230, 230, 230);
            EditMapPathTB.Location = new Point(147, 150);
            EditMapPathTB.BorderStyle = BorderStyle.FixedSingle;
            EditMapPathTB.Name = "EditMapPathTB";
            EditMapPathTB.Size = new Size(452, 23);
            EditMapPathTB.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 124);
            label4.Name = "label4";
            label4.Size = new Size(93, 15);
            label4.TabIndex = 15;
            label4.Text = "MPMission Path";
            // 
            // EditMissionPathTB
            // 
            EditMissionPathTB.BackColor = Color.FromArgb(56, 56, 56);
            EditMissionPathTB.ForeColor = Color.FromArgb(230, 230, 230);
            EditMissionPathTB.Location = new Point(147, 121);
            EditMissionPathTB.BorderStyle = BorderStyle.FixedSingle;
            EditMissionPathTB.Name = "EditMissionPathTB";
            EditMissionPathTB.Size = new Size(452, 23);
            EditMissionPathTB.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 95);
            label3.Name = "label3";
            label3.Size = new Size(68, 15);
            label3.TabIndex = 12;
            label3.Text = "Profile Path";
            // 
            // EditProfilePathTB
            // 
            EditProfilePathTB.BackColor = Color.FromArgb(56, 56, 56);
            EditProfilePathTB.ForeColor = Color.FromArgb(230, 230, 230);
            EditProfilePathTB.Location = new Point(147, 92);
            EditProfilePathTB.BorderStyle = BorderStyle.FixedSingle;
            EditProfilePathTB.Name = "EditProfilePathTB";
            EditProfilePathTB.Size = new Size(452, 23);
            EditProfilePathTB.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 66);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 6;
            label2.Text = "Root Path";
            // 
            // EditProjectRootTB
            // 
            EditProjectRootTB.BackColor = Color.FromArgb(56, 56, 56);
            EditProjectRootTB.ForeColor = Color.FromArgb(230, 230, 230);
            EditProjectRootTB.Location = new Point(147, 63);
            EditProjectRootTB.BorderStyle = BorderStyle.FixedSingle;
            EditProjectRootTB.Name = "EditProjectRootTB";
            EditProjectRootTB.Size = new Size(424, 23);
            EditProjectRootTB.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 37);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 4;
            label1.Text = "Name";
            // 
            // EditProjectNameTB
            // 
            EditProjectNameTB.BackColor = Color.FromArgb(56, 56, 56);
            EditProjectNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            EditProjectNameTB.Location = new Point(147, 34);
            EditProjectNameTB.BorderStyle = BorderStyle.FixedSingle;
            EditProjectNameTB.Name = "EditProjectNameTB";
            EditProjectNameTB.Size = new Size(452, 23);
            EditProjectNameTB.TabIndex = 12;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(56, 56, 56);
            button1.Enabled = false;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(12, 12);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button1.ForeColor = Color.FromArgb(230, 230, 230);
            button1.Name = "button1";
            button1.Size = new Size(148, 23);
            button1.TabIndex = 1;
            button1.Text = "Plugins";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(56, 56, 56);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(171, 12);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button3.ForeColor = Color.FromArgb(230, 230, 230);
            button3.Name = "button3";
            button3.Size = new Size(148, 23);
            button3.TabIndex = 2;
            button3.Text = "MapAddons";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // MapAddonsLB
            // 
            MapAddonsLB.BackColor = Color.FromArgb(56, 56, 56);
            MapAddonsLB.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            MapAddonsLB.ForeColor = Color.FromArgb(230, 230, 230);
            MapAddonsLB.FullRowSelect = true;
            MapAddonsLB.Location = new Point(12, 102);
            MapAddonsLB.MultiSelect = false;
            MapAddonsLB.BorderStyle = BorderStyle.None;
            MapAddonsLB.Name = "MapAddonsLB";
            MapAddonsLB.Size = new Size(307, 573);
            MapAddonsLB.TabIndex = 26;
            MapAddonsLB.UseCompatibleStateImageBehavior = false;
            MapAddonsLB.View = View.Details;
            MapAddonsLB.MouseDown += PluginLB_MouseDown;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "MapAddons";
            columnHeader1.Width = 200;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Installed";
            columnHeader2.Width = 100;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(56, 56, 56);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(12, 73);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button4.ForeColor = Color.FromArgb(230, 230, 230);
            button4.Name = "button4";
            button4.Size = new Size(307, 23);
            button4.TabIndex = 27;
            button4.Text = "MapOutput to XYZ";
            button4.UseVisualStyleBackColor = false;
            button4.Visible = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(56, 56, 56);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Location = new Point(12, 44);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            button5.ForeColor = Color.FromArgb(230, 230, 230);
            button5.Name = "button5";
            button5.Size = new Size(307, 23);
            button5.TabIndex = 28;
            button5.Text = "Import Map For Current Project";
            button5.UseVisualStyleBackColor = false;
            button5.Visible = false;
            button5.Click += button5_Click;
            // 
            // ProjectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(1148, 749);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(PluginLB);
            Controls.Add(MapAddonsLB);
            Controls.Add(button4);
            Controls.Add(button5);
            ForeColor = Color.FromArgb(230, 230, 230);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ProjectForm";
            Text = "Form1";
            FormClosed += ProjectForm_FormClosed;
            Load += ProjectForm_Load;
            PluginCM.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ProjectsCM.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PortNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)EditMapSizeNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkListView PluginLB;
        private ColumnHeader PluginHeader;
        private ColumnHeader InstalledHeader;
        private ContextMenuStrip PluginCM;
        private ToolStripMenuItem downloadAndInstallToolStripMenuItem;
        private ToolStripMenuItem removeToolStripMenuItem;
        private Day2eEditor.DarkGroupBox groupBox1;
        private Day2eEditor.DarkTextBox ProjectNameTB;
        private ListBox listBoxProjects;
        private Label SelectProjectFolderlabel;
        private Day2eEditor.DarkTextBox ProjectFolderTB;
        private Label ProjectNameLabel;
        private Label SelectsetupTypeLabel;
        private Day2eEditor.DarkComboBox ProjectTypeComboBox;
        private Button SelectProjectFolderbutton;
        private Button MissionFoldertoUsebutton;
        private Label MissionFoldertoUselabel;
        private Day2eEditor.DarkTextBox ProjectMissionFolderTB;
        private Button selectProfilefolderNamebutton;
        private Label ProfileFolderNamelabel;
        private Day2eEditor.DarkTextBox ProjectProfileTB;
        private Button CreateProjectbutton;
        private ContextMenuStrip ProjectsCM;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private Day2eEditor.DarkGroupBox groupBox2;
        private Label label6;
        private Day2eEditor.DarkNumericUpDown EditMapSizeNUD;
        private Label label5;
        private Day2eEditor.DarkTextBox EditMapPathTB;
        private Label label4;
        private Day2eEditor.DarkTextBox EditMissionPathTB;
        private Label label3;
        private Day2eEditor.DarkTextBox EditProfilePathTB;
        private Label label2;
        private Day2eEditor.DarkTextBox EditProjectRootTB;
        private Label label1;
        private Day2eEditor.DarkTextBox EditProjectNameTB;
        private Button button2;
        private Button button1;
        private Button button3;
        private Day2eEditor.DarkListView MapAddonsLB;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Day2eEditor.DarkGroupBox groupBox3;
        private Day2eEditor.DarkComboBox ProtocolCB;
        private Day2eEditor.DarkNumericUpDown PortNUD;
        private Day2eEditor.DarkTextBox PasswordTB;
        private Day2eEditor.DarkTextBox UsernameTB;
        private Day2eEditor.DarkTextBox HostTB;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Day2eEditor.DarkTextBox ServerRootTN;
        private Label label12;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}
