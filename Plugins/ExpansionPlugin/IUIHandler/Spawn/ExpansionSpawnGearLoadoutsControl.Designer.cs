namespace ExpansionPlugin
{
    partial class ExpansionSpawnGearLoadoutsControl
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
            groupBox95 = new Day2eEditor.DarkGroupBox();
            button2 = new Button();
            SpawnLoadoutsLB = new ListBox();
            groupBox95.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox95
            // 
            groupBox95.Controls.Add(button2);
            groupBox95.Controls.Add(SpawnLoadoutsLB);
            groupBox95.Location = new Point(0, 0);
            groupBox95.Margin = new Padding(4, 3, 4, 3);
            groupBox95.Name = "groupBox95";
            groupBox95.Padding = new Padding(4, 3, 4, 3);
            groupBox95.Size = new Size(330, 439);
            groupBox95.TabIndex = 5;
            groupBox95.TabStop = false;
            groupBox95.Text = "Loadouts";
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(8, 401);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.BackColor = Color.FromArgb(76, 194, 255);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            button2.ForeColor = Color.Black;
            button2.UseVisualStyleBackColor = false;
            button2.Name = "button2";
            button2.Size = new Size(314, 27);
            button2.TabIndex = 2;
            button2.Text = "Add Loadout";
            button2.Click += button2_Click;
            // 
            // SpawnLoadoutsLB
            // 
            SpawnLoadoutsLB.BackColor = Color.FromArgb(56, 56, 56);
            SpawnLoadoutsLB.DrawMode = DrawMode.OwnerDrawFixed;
            SpawnLoadoutsLB.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnLoadoutsLB.FormattingEnabled = true;
            SpawnLoadoutsLB.Location = new Point(7, 22);
            SpawnLoadoutsLB.Margin = new Padding(4, 3, 4, 3);
            SpawnLoadoutsLB.BorderStyle = BorderStyle.None;
            SpawnLoadoutsLB.Name = "SpawnLoadoutsLB";
            SpawnLoadoutsLB.Size = new Size(316, 372);
            SpawnLoadoutsLB.TabIndex = 0;
            SpawnLoadoutsLB.DrawItem += listBox_DrawItem;
            // 
            // ExpansionSpawnGearLoadoutsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox95);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionSpawnGearLoadoutsControl";
            Size = new Size(330, 439);
            groupBox95.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox95;
        private Button button2;
        private ListBox SpawnLoadoutsLB;
    }
}
