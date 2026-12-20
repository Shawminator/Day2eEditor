namespace EconomyPlugin
{
    partial class TypesCollectionControl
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
            TypesCollectionGB = new Day2eEditor.DarkGroupBox();
            if0setto1CB = new Day2eEditor.DarkCheckBox();
            ChangeMinCheckBox = new Day2eEditor.DarkCheckBox();
            MultiplierButton = new Button();
            MultiplierCB = new Day2eEditor.DarkComboBox();
            ChangeMinCB = new Day2eEditor.DarkCheckBox();
            SetCustomButton = new Button();
            CollectionCustomNUD = new Day2eEditor.DarkNumericUpDown();
            SyncMIntoNomButton = new Button();
            SyncNomtoMinButton = new Button();
            ZeroiseButton = new Button();
            CollectionNameTB = new Day2eEditor.DarkTextBox();
            label1 = new Label();
            TypesCollectionGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CollectionCustomNUD).BeginInit();
            SuspendLayout();
            // 
            // TypesCollectionGB
            // 
            TypesCollectionGB.Controls.Add(if0setto1CB);
            TypesCollectionGB.Controls.Add(ChangeMinCheckBox);
            TypesCollectionGB.Controls.Add(MultiplierButton);
            TypesCollectionGB.Controls.Add(MultiplierCB);
            TypesCollectionGB.Controls.Add(ChangeMinCB);
            TypesCollectionGB.Controls.Add(SetCustomButton);
            TypesCollectionGB.Controls.Add(CollectionCustomNUD);
            TypesCollectionGB.Controls.Add(SyncMIntoNomButton);
            TypesCollectionGB.Controls.Add(SyncNomtoMinButton);
            TypesCollectionGB.Controls.Add(ZeroiseButton);
            TypesCollectionGB.Controls.Add(CollectionNameTB);
            TypesCollectionGB.Controls.Add(label1);
            TypesCollectionGB.Dock = DockStyle.Fill;
            TypesCollectionGB.Location = new Point(0, 0);
            TypesCollectionGB.Name = "TypesCollectionGB";
            TypesCollectionGB.Size = new Size(645, 209);
            TypesCollectionGB.TabIndex = 0;
            TypesCollectionGB.TabStop = false;
            TypesCollectionGB.Text = "Types Collection";
            // 
            // if0setto1CB
            // 
            if0setto1CB.AutoSize = true;
            if0setto1CB.Location = new Point(483, 119);
            if0setto1CB.Name = "if0setto1CB";
            if0setto1CB.RightToLeft = RightToLeft.Yes;
            if0setto1CB.Size = new Size(143, 19);
            if0setto1CB.TabIndex = 35;
            if0setto1CB.Text = "If Nominal = 0 set as 1";
            // 
            // ChangeMinCheckBox
            // 
            ChangeMinCheckBox.AutoSize = true;
            ChangeMinCheckBox.Location = new Point(345, 119);
            ChangeMinCheckBox.Name = "ChangeMinCheckBox";
            ChangeMinCheckBox.RightToLeft = RightToLeft.Yes;
            ChangeMinCheckBox.Size = new Size(123, 19);
            ChangeMinCheckBox.TabIndex = 34;
            ChangeMinCheckBox.Text = "Change Minimum";
            // 
            // MultiplierButton
            // 
            MultiplierButton.BackColor = Color.FromArgb(56, 56, 56);
            MultiplierButton.FlatStyle = FlatStyle.Flat;
            MultiplierButton.Location = new Point(15, 117);
            MultiplierButton.FlatAppearance.BorderSize = 0;
            MultiplierButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            MultiplierButton.ForeColor = Color.FromArgb(230, 230, 230);
            MultiplierButton.Name = "MultiplierButton";
            MultiplierButton.Size = new Size(159, 23);
            MultiplierButton.TabIndex = 33;
            MultiplierButton.Text = "Do Multiplier";
            MultiplierButton.UseVisualStyleBackColor = false;
            MultiplierButton.Click += button6_Click;
            // 
            // MultiplierCB
            // 
            MultiplierCB.BackColor = Color.FromArgb(56, 56, 56);
            MultiplierCB.ForeColor = Color.FromArgb(230, 230, 230);
            MultiplierCB.FormattingEnabled = true;
            MultiplierCB.Items.AddRange(new object[] { "x10", "x9", "x8", "x7", "x6", "x5", "x4", "x3", "x2", "x1.5", "/1.5", "/2", "/3", "/4", "/5", "/6", "/7", "/8", "/9", "/10" });
            MultiplierCB.Location = new Point(180, 117);
            MultiplierCB.Name = "MultiplierCB";
            MultiplierCB.Size = new Size(159, 23);
            MultiplierCB.TabIndex = 32;
            // 
            // ChangeMinCB
            // 
            ChangeMinCB.AutoSize = true;
            ChangeMinCB.Location = new Point(345, 89);
            ChangeMinCB.Name = "ChangeMinCB";
            ChangeMinCB.RightToLeft = RightToLeft.Yes;
            ChangeMinCB.Size = new Size(123, 19);
            ChangeMinCB.TabIndex = 31;
            ChangeMinCB.Text = "Change Minimum";
            // 
            // SetCustomButton
            // 
            SetCustomButton.BackColor = Color.FromArgb(56, 56, 56);
            SetCustomButton.FlatStyle = FlatStyle.Flat;
            SetCustomButton.Location = new Point(15, 88);
            SetCustomButton.FlatAppearance.BorderSize = 0;
            SetCustomButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            SetCustomButton.ForeColor = Color.FromArgb(230, 230, 230);
            SetCustomButton.Name = "SetCustomButton";
            SetCustomButton.Size = new Size(159, 23);
            SetCustomButton.TabIndex = 30;
            SetCustomButton.Text = "Set to Custom Value";
            SetCustomButton.UseVisualStyleBackColor = false;
            SetCustomButton.Click += button5_Click;
            // 
            // CollectionCustomNUD
            // 
            CollectionCustomNUD.BackColor = Color.FromArgb(56, 56, 56);
            CollectionCustomNUD.ForeColor = Color.FromArgb(230, 230, 230);
            CollectionCustomNUD.Location = new Point(180, 88);
            CollectionCustomNUD.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            CollectionCustomNUD.BorderStyle = BorderStyle.None;
            CollectionCustomNUD.TextAlign = HorizontalAlignment.Right;
            CollectionCustomNUD.Name = "CollectionCustomNUD";
            CollectionCustomNUD.Size = new Size(159, 23);
            CollectionCustomNUD.TabIndex = 29;
            // 
            // SyncMIntoNomButton
            // 
            SyncMIntoNomButton.BackColor = Color.FromArgb(56, 56, 56);
            SyncMIntoNomButton.FlatStyle = FlatStyle.Flat;
            SyncMIntoNomButton.Location = new Point(15, 146);
            SyncMIntoNomButton.FlatAppearance.BorderSize = 0;
            SyncMIntoNomButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            SyncMIntoNomButton.ForeColor = Color.FromArgb(230, 230, 230);
            SyncMIntoNomButton.Name = "SyncMIntoNomButton";
            SyncMIntoNomButton.Size = new Size(159, 23);
            SyncMIntoNomButton.TabIndex = 28;
            SyncMIntoNomButton.Text = "Sync Min to Nom";
            SyncMIntoNomButton.UseVisualStyleBackColor = false;
            SyncMIntoNomButton.Click += button3_Click;
            // 
            // SyncNomtoMinButton
            // 
            SyncNomtoMinButton.BackColor = Color.FromArgb(56, 56, 56);
            SyncNomtoMinButton.FlatStyle = FlatStyle.Flat;
            SyncNomtoMinButton.Location = new Point(15, 175);
            SyncNomtoMinButton.FlatAppearance.BorderSize = 0;
            SyncNomtoMinButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            SyncNomtoMinButton.ForeColor = Color.FromArgb(230, 230, 230);
            SyncNomtoMinButton.Name = "SyncNomtoMinButton";
            SyncNomtoMinButton.Size = new Size(159, 23);
            SyncNomtoMinButton.TabIndex = 27;
            SyncNomtoMinButton.Text = "Sync Nom to Min";
            SyncNomtoMinButton.UseVisualStyleBackColor = false;
            SyncNomtoMinButton.Click += button2_Click;
            // 
            // ZeroiseButton
            // 
            ZeroiseButton.BackColor = Color.FromArgb(56, 56, 56);
            ZeroiseButton.FlatStyle = FlatStyle.Flat;
            ZeroiseButton.Location = new Point(15, 59);
            ZeroiseButton.FlatAppearance.BorderSize = 0;
            ZeroiseButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            ZeroiseButton.ForeColor = Color.FromArgb(230, 230, 230);
            ZeroiseButton.Name = "ZeroiseButton";
            ZeroiseButton.Size = new Size(159, 23);
            ZeroiseButton.TabIndex = 25;
            ZeroiseButton.Text = "Zero all Entries";
            ZeroiseButton.UseVisualStyleBackColor = false;
            ZeroiseButton.Click += button4_Click;
            // 
            // CollectionNameTB
            // 
            CollectionNameTB.BackColor = Color.FromArgb(56, 56, 56);
            CollectionNameTB.BorderStyle = BorderStyle.None;
            CollectionNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            CollectionNameTB.Location = new Point(101, 37);
            CollectionNameTB.Margin = new Padding(4, 3, 4, 3);
            CollectionNameTB.Name = "CollectionNameTB";
            CollectionNameTB.ReadOnly = true;
            CollectionNameTB.Size = new Size(175, 16);
            CollectionNameTB.TabIndex = 3;
            CollectionNameTB.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 37);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 2;
            label1.Text = "Catgegory";
            // 
            // TypesCollectionControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(TypesCollectionGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "TypesCollectionControl";
            Size = new Size(645, 209);
            TypesCollectionGB.ResumeLayout(false);
            TypesCollectionGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CollectionCustomNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox TypesCollectionGB;
        private Day2eEditor.DarkTextBox CollectionNameTB;
        private Label label1;
        private Button ZeroiseButton;
        private Button SyncMIntoNomButton;
        private Button SyncNomtoMinButton;
        private Button SetCustomButton;
        private Day2eEditor.DarkNumericUpDown CollectionCustomNUD;
        private Day2eEditor.DarkCheckBox ChangeMinCB;
        private Day2eEditor.DarkCheckBox ChangeMinCheckBox;
        private Button MultiplierButton;
        private Day2eEditor.DarkComboBox MultiplierCB;
        private Day2eEditor.DarkCheckBox if0setto1CB;
    }
}
