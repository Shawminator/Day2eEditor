namespace CaparePlugin
{
    partial class CapareKeyCardLocationControl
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
            building_xNUDL = new Label();
            building_xNUD = new Day2eEditor.DarkNumericUpDown();
            building_yNUDL = new Label();
            building_yNUD = new Day2eEditor.DarkNumericUpDown();
            building_zNUDL = new Label();
            building_zNUD = new Day2eEditor.DarkNumericUpDown();
            BuildingClassNameTBL = new Label();
            BuildingClassNameTB = new TextBox();
            door_indexNUDL = new Label();
            door_indexNUD = new Day2eEditor.DarkNumericUpDown();
            KeycardClassNameComboBoxL = new Label();
            KeycardClassNameComboBox = new Day2eEditor.DarkComboBox();
            SingleUseCBL = new Label();
            SingleUseCB = new Day2eEditor.DarkCheckBox();
            AutomaticCloseTimerNUDL = new Label();
            AutomaticCloseTimerNUD = new Day2eEditor.DarkNumericUpDown();
            CloseWarningCBL = new Label();
            CloseWarningCB = new Day2eEditor.DarkCheckBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)building_xNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)building_yNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)building_zNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)door_indexNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AutomaticCloseTimerNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(building_xNUDL);
            groupBox1.Controls.Add(building_xNUD);
            groupBox1.Controls.Add(building_yNUDL);
            groupBox1.Controls.Add(building_yNUD);
            groupBox1.Controls.Add(building_zNUDL);
            groupBox1.Controls.Add(building_zNUD);
            groupBox1.Controls.Add(BuildingClassNameTBL);
            groupBox1.Controls.Add(BuildingClassNameTB);
            groupBox1.Controls.Add(door_indexNUDL);
            groupBox1.Controls.Add(door_indexNUD);
            groupBox1.Controls.Add(KeycardClassNameComboBoxL);
            groupBox1.Controls.Add(KeycardClassNameComboBox);
            groupBox1.Controls.Add(SingleUseCBL);
            groupBox1.Controls.Add(SingleUseCB);
            groupBox1.Controls.Add(AutomaticCloseTimerNUDL);
            groupBox1.Controls.Add(AutomaticCloseTimerNUD);
            groupBox1.Controls.Add(CloseWarningCBL);
            groupBox1.Controls.Add(CloseWarningCB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 290);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Door";
            //
            // building_xNUDL
            //
            building_xNUDL.AutoSize = true;
            building_xNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            building_xNUDL.Location = new Point(11, 28);
            building_xNUDL.Margin = new Padding(4, 0, 4, 0);
            building_xNUDL.Name = "building_xNUDL";
            building_xNUDL.TabIndex = 0;
            building_xNUDL.Text = "Building X";
            //
            // building_xNUD
            //
            building_xNUD.BackColor = Color.FromArgb(56, 56, 56);
            building_xNUD.DecimalPlaces = 6;
            building_xNUD.ForeColor = Color.FromArgb(230, 230, 230);
            building_xNUD.Location = new Point(190, 25);
            building_xNUD.Margin = new Padding(4, 3, 4, 3);
            building_xNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            building_xNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            building_xNUD.BorderStyle = BorderStyle.FixedSingle;
            building_xNUD.Name = "building_xNUD";
            building_xNUD.Size = new Size(230, 23);
            building_xNUD.TabIndex = 1;
            building_xNUD.TextAlign = HorizontalAlignment.Center;
            building_xNUD.ValueChanged += building_xNUD_ValueChanged;
            //
            // building_yNUDL
            //
            building_yNUDL.AutoSize = true;
            building_yNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            building_yNUDL.Location = new Point(11, 57);
            building_yNUDL.Margin = new Padding(4, 0, 4, 0);
            building_yNUDL.Name = "building_yNUDL";
            building_yNUDL.TabIndex = 2;
            building_yNUDL.Text = "Building Y";
            //
            // building_yNUD
            //
            building_yNUD.BackColor = Color.FromArgb(56, 56, 56);
            building_yNUD.DecimalPlaces = 6;
            building_yNUD.ForeColor = Color.FromArgb(230, 230, 230);
            building_yNUD.Location = new Point(190, 54);
            building_yNUD.Margin = new Padding(4, 3, 4, 3);
            building_yNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            building_yNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            building_yNUD.BorderStyle = BorderStyle.FixedSingle;
            building_yNUD.Name = "building_yNUD";
            building_yNUD.Size = new Size(230, 23);
            building_yNUD.TabIndex = 3;
            building_yNUD.TextAlign = HorizontalAlignment.Center;
            building_yNUD.ValueChanged += building_yNUD_ValueChanged;
            //
            // building_zNUDL
            //
            building_zNUDL.AutoSize = true;
            building_zNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            building_zNUDL.Location = new Point(11, 86);
            building_zNUDL.Margin = new Padding(4, 0, 4, 0);
            building_zNUDL.Name = "building_zNUDL";
            building_zNUDL.TabIndex = 4;
            building_zNUDL.Text = "Building Z";
            //
            // building_zNUD
            //
            building_zNUD.BackColor = Color.FromArgb(56, 56, 56);
            building_zNUD.DecimalPlaces = 6;
            building_zNUD.ForeColor = Color.FromArgb(230, 230, 230);
            building_zNUD.Location = new Point(190, 83);
            building_zNUD.Margin = new Padding(4, 3, 4, 3);
            building_zNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            building_zNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            building_zNUD.BorderStyle = BorderStyle.FixedSingle;
            building_zNUD.Name = "building_zNUD";
            building_zNUD.Size = new Size(230, 23);
            building_zNUD.TabIndex = 5;
            building_zNUD.TextAlign = HorizontalAlignment.Center;
            building_zNUD.ValueChanged += building_zNUD_ValueChanged;
            //
            // BuildingClassNameTBL
            //
            BuildingClassNameTBL.AutoSize = true;
            BuildingClassNameTBL.ForeColor = Color.FromArgb(230, 230, 230);
            BuildingClassNameTBL.Location = new Point(11, 115);
            BuildingClassNameTBL.Margin = new Padding(4, 0, 4, 0);
            BuildingClassNameTBL.Name = "BuildingClassNameTBL";
            BuildingClassNameTBL.TabIndex = 6;
            BuildingClassNameTBL.Text = "Building Class Name";
            //
            // BuildingClassNameTB
            //
            BuildingClassNameTB.BackColor = Color.FromArgb(56, 56, 56);
            BuildingClassNameTB.BorderStyle = BorderStyle.FixedSingle;
            BuildingClassNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            BuildingClassNameTB.Location = new Point(190, 112);
            BuildingClassNameTB.Margin = new Padding(4, 3, 4, 3);
            BuildingClassNameTB.Name = "BuildingClassNameTB";
            BuildingClassNameTB.Size = new Size(230, 23);
            BuildingClassNameTB.TabIndex = 7;
            BuildingClassNameTB.TextChanged += BuildingClassNameTB_TextChanged;
            //
            // door_indexNUDL
            //
            door_indexNUDL.AutoSize = true;
            door_indexNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            door_indexNUDL.Location = new Point(11, 144);
            door_indexNUDL.Margin = new Padding(4, 0, 4, 0);
            door_indexNUDL.Name = "door_indexNUDL";
            door_indexNUDL.TabIndex = 8;
            door_indexNUDL.Text = "Door Index";
            //
            // door_indexNUD
            //
            door_indexNUD.BackColor = Color.FromArgb(56, 56, 56);
            door_indexNUD.ForeColor = Color.FromArgb(230, 230, 230);
            door_indexNUD.Location = new Point(190, 141);
            door_indexNUD.Margin = new Padding(4, 3, 4, 3);
            door_indexNUD.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            door_indexNUD.BorderStyle = BorderStyle.FixedSingle;
            door_indexNUD.Name = "door_indexNUD";
            door_indexNUD.Size = new Size(230, 23);
            door_indexNUD.TabIndex = 9;
            door_indexNUD.TextAlign = HorizontalAlignment.Center;
            door_indexNUD.ValueChanged += door_indexNUD_ValueChanged;
            //
            // KeycardClassNameComboBoxL
            //
            KeycardClassNameComboBoxL.AutoSize = true;
            KeycardClassNameComboBoxL.ForeColor = Color.FromArgb(230, 230, 230);
            KeycardClassNameComboBoxL.Location = new Point(11, 173);
            KeycardClassNameComboBoxL.Margin = new Padding(4, 0, 4, 0);
            KeycardClassNameComboBoxL.Name = "KeycardClassNameComboBoxL";
            KeycardClassNameComboBoxL.TabIndex = 10;
            KeycardClassNameComboBoxL.Text = "Keycard Class Name";
            //
            // KeycardClassNameComboBox
            //
            KeycardClassNameComboBox.BackColor = Color.FromArgb(56, 56, 56);
            KeycardClassNameComboBox.DropDownStyle = ComboBoxStyle.DropDown;
            KeycardClassNameComboBox.ForeColor = Color.FromArgb(230, 230, 230);
            KeycardClassNameComboBox.FormattingEnabled = true;
            KeycardClassNameComboBox.Location = new Point(190, 170);
            KeycardClassNameComboBox.Margin = new Padding(4, 3, 4, 3);
            KeycardClassNameComboBox.Name = "KeycardClassNameComboBox";
            KeycardClassNameComboBox.Size = new Size(230, 23);
            KeycardClassNameComboBox.TabIndex = 11;
            KeycardClassNameComboBox.TextChanged += KeycardClassNameComboBox_TextChanged;
            //
            // SingleUseCBL
            //
            SingleUseCBL.AutoSize = true;
            SingleUseCBL.ForeColor = Color.FromArgb(230, 230, 230);
            SingleUseCBL.Location = new Point(11, 199);
            SingleUseCBL.Margin = new Padding(4, 0, 4, 0);
            SingleUseCBL.Name = "SingleUseCBL";
            SingleUseCBL.TabIndex = 12;
            SingleUseCBL.Text = "Single Use";
            //
            // SingleUseCB
            //
            SingleUseCB.AutoSize = true;
            SingleUseCB.Location = new Point(190, 199);
            SingleUseCB.Margin = new Padding(4, 3, 4, 3);
            SingleUseCB.Name = "SingleUseCB";
            SingleUseCB.Size = new Size(15, 14);
            SingleUseCB.TabIndex = 13;
            SingleUseCB.CheckedChanged += SingleUseCB_CheckedChanged;
            //
            // AutomaticCloseTimerNUDL
            //
            AutomaticCloseTimerNUDL.AutoSize = true;
            AutomaticCloseTimerNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            AutomaticCloseTimerNUDL.Location = new Point(11, 231);
            AutomaticCloseTimerNUDL.Margin = new Padding(4, 0, 4, 0);
            AutomaticCloseTimerNUDL.Name = "AutomaticCloseTimerNUDL";
            AutomaticCloseTimerNUDL.TabIndex = 14;
            AutomaticCloseTimerNUDL.Text = "Automatic Close Timer (Seconds)";
            //
            // AutomaticCloseTimerNUD
            //
            AutomaticCloseTimerNUD.BackColor = Color.FromArgb(56, 56, 56);
            AutomaticCloseTimerNUD.ForeColor = Color.FromArgb(230, 230, 230);
            AutomaticCloseTimerNUD.Location = new Point(190, 228);
            AutomaticCloseTimerNUD.Margin = new Padding(4, 3, 4, 3);
            AutomaticCloseTimerNUD.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            AutomaticCloseTimerNUD.BorderStyle = BorderStyle.FixedSingle;
            AutomaticCloseTimerNUD.Name = "AutomaticCloseTimerNUD";
            AutomaticCloseTimerNUD.Size = new Size(230, 23);
            AutomaticCloseTimerNUD.TabIndex = 15;
            AutomaticCloseTimerNUD.TextAlign = HorizontalAlignment.Center;
            AutomaticCloseTimerNUD.ValueChanged += AutomaticCloseTimerNUD_ValueChanged;
            //
            // CloseWarningCBL
            //
            CloseWarningCBL.AutoSize = true;
            CloseWarningCBL.ForeColor = Color.FromArgb(230, 230, 230);
            CloseWarningCBL.Location = new Point(11, 257);
            CloseWarningCBL.Margin = new Padding(4, 0, 4, 0);
            CloseWarningCBL.Name = "CloseWarningCBL";
            CloseWarningCBL.TabIndex = 16;
            CloseWarningCBL.Text = "Close Warning";
            //
            // CloseWarningCB
            //
            CloseWarningCB.AutoSize = true;
            CloseWarningCB.Location = new Point(190, 257);
            CloseWarningCB.Margin = new Padding(4, 3, 4, 3);
            CloseWarningCB.Name = "CloseWarningCB";
            CloseWarningCB.Size = new Size(15, 14);
            CloseWarningCB.TabIndex = 17;
            CloseWarningCB.CheckedChanged += CloseWarningCB_CheckedChanged;
            //
            // CapareKeyCardLocationControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareKeyCardLocationControl";
            Size = new Size(435, 290);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)building_xNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)building_yNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)building_zNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)door_indexNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)AutomaticCloseTimerNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label building_xNUDL;
        private Day2eEditor.DarkNumericUpDown building_xNUD;
        private Label building_yNUDL;
        private Day2eEditor.DarkNumericUpDown building_yNUD;
        private Label building_zNUDL;
        private Day2eEditor.DarkNumericUpDown building_zNUD;
        private Label BuildingClassNameTBL;
        private TextBox BuildingClassNameTB;
        private Label door_indexNUDL;
        private Day2eEditor.DarkNumericUpDown door_indexNUD;
        private Label KeycardClassNameComboBoxL;
        private Day2eEditor.DarkComboBox KeycardClassNameComboBox;
        private Label SingleUseCBL;
        private Day2eEditor.DarkCheckBox SingleUseCB;
        private Label AutomaticCloseTimerNUDL;
        private Day2eEditor.DarkNumericUpDown AutomaticCloseTimerNUD;
        private Label CloseWarningCBL;
        private Day2eEditor.DarkCheckBox CloseWarningCB;
    }
}
