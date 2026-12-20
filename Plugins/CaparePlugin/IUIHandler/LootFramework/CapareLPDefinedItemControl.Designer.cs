namespace CaparePlugin
{
    partial class CapareLPDefinedItemControl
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
            DefineNameL = new Label();
            DefineNameTB = new Day2eEditor.DarkTextBox();
            ItemL = new Label();
            ItemTB = new Day2eEditor.DarkTextBox();
            ChangeItemButton = new Button();
            SpawnExactL = new Label();
            SpawnExactCB = new Day2eEditor.DarkCheckBox();
            groupBox1.SuspendLayout();

            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(DefineNameL);
            groupBox1.Controls.Add(DefineNameTB);
            groupBox1.Controls.Add(ItemL);
            groupBox1.Controls.Add(ItemTB);
            groupBox1.Controls.Add(ChangeItemButton);
            groupBox1.Controls.Add(SpawnExactL);
            groupBox1.Controls.Add(SpawnExactCB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 127);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Defined Item";
            //
            // DefineNameL
            //
            DefineNameL.AutoSize = true;
            DefineNameL.ForeColor = Color.FromArgb(230, 230, 230);
            DefineNameL.Location = new Point(11, 37);
            DefineNameL.Margin = new Padding(4, 0, 4, 0);
            DefineNameL.Name = "DefineNameL";
            DefineNameL.Size = new Size(77, 15);
            DefineNameL.TabIndex = 0;
            DefineNameL.Text = "Define Name";
            //
            // DefineNameTB
            //
            DefineNameTB.BackColor = Color.FromArgb(56, 56, 56);
            DefineNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            DefineNameTB.Location = new Point(190, 34);
            DefineNameTB.Margin = new Padding(4, 3, 4, 3);
            DefineNameTB.BorderStyle = BorderStyle.FixedSingle;
            DefineNameTB.Name = "DefineNameTB";
            DefineNameTB.Size = new Size(230, 23);
            DefineNameTB.TabIndex = 1;
            DefineNameTB.TextChanged += DefineNameTB_TextChanged;
            //
            // ItemL
            //
            ItemL.AutoSize = true;
            ItemL.ForeColor = Color.FromArgb(230, 230, 230);
            ItemL.Location = new Point(11, 66);
            ItemL.Margin = new Padding(4, 0, 4, 0);
            ItemL.Name = "ItemL";
            ItemL.Size = new Size(30, 15);
            ItemL.TabIndex = 2;
            ItemL.Text = "Item";
            //
            // ItemTB
            //
            ItemTB.BackColor = Color.FromArgb(56, 56, 56);
            ItemTB.ForeColor = Color.FromArgb(230, 230, 230);
            ItemTB.Location = new Point(190, 63);
            ItemTB.Margin = new Padding(4, 3, 4, 3);
            ItemTB.BorderStyle = BorderStyle.FixedSingle;
            ItemTB.Name = "ItemTB";
            ItemTB.Size = new Size(170, 23);
            ItemTB.TabIndex = 3;
            ItemTB.TextChanged += ItemTB_TextChanged;
            //
            // ChangeItemButton
            //
            ChangeItemButton.FlatStyle = FlatStyle.Flat;
            ChangeItemButton.Location = new Point(364, 62);
            ChangeItemButton.Margin = new Padding(4, 3, 4, 3);
            ChangeItemButton.BackColor = Color.FromArgb(56, 56, 56);
            ChangeItemButton.FlatAppearance.BorderSize = 0;
            ChangeItemButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            ChangeItemButton.ForeColor = Color.FromArgb(230, 230, 230);
            ChangeItemButton.UseVisualStyleBackColor = false;
            ChangeItemButton.Name = "ChangeItemButton";
            ChangeItemButton.Size = new Size(56, 25);
            ChangeItemButton.TabIndex = 7;
            ChangeItemButton.Text = "Change";
            ChangeItemButton.Click += ChangeItemButton_Click;
            //
            // SpawnExactL
            //
            SpawnExactL.AutoSize = true;
            SpawnExactL.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnExactL.Location = new Point(11, 95);
            SpawnExactL.Margin = new Padding(4, 0, 4, 0);
            SpawnExactL.Name = "SpawnExactL";
            SpawnExactL.Size = new Size(77, 15);
            SpawnExactL.TabIndex = 4;
            SpawnExactL.Text = "Spawn Exact";
            //
            // SpawnExactCB
            //
            SpawnExactCB.AutoSize = true;
            SpawnExactCB.Location = new Point(190, 95);
            SpawnExactCB.Margin = new Padding(4, 3, 4, 3);
            SpawnExactCB.Name = "SpawnExactCB";
            SpawnExactCB.Size = new Size(15, 14);
            SpawnExactCB.TabIndex = 5;
            SpawnExactCB.CheckedChanged += SpawnExactCB_CheckedChanged;
            //
            // CapareLPDefinedItemControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareLPDefinedItemControl";
            Size = new Size(435, 133);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();

            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label DefineNameL;
        private Day2eEditor.DarkTextBox DefineNameTB;
        private Label ItemL;
        private Day2eEditor.DarkTextBox ItemTB;
        private Button ChangeItemButton;
        private Label SpawnExactL;
        private Day2eEditor.DarkCheckBox SpawnExactCB;
    }
}
