namespace EconomyPlugin
{
    partial class SpawnGearItemControl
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
            itemTypeGB = new Day2eEditor.DarkGroupBox();
            darkButton70 = new Button();
            SpawnGearItemTypeTB = new Day2eEditor.DarkTextBox();
            itemTypeGB.SuspendLayout();
            SuspendLayout();
            // 
            // itemTypeGB
            // 
            itemTypeGB.Controls.Add(darkButton70);
            itemTypeGB.Controls.Add(SpawnGearItemTypeTB);
            itemTypeGB.Location = new Point(0, 0);
            itemTypeGB.Margin = new Padding(4, 3, 4, 3);
            itemTypeGB.Name = "itemTypeGB";
            itemTypeGB.Padding = new Padding(4, 3, 4, 3);
            itemTypeGB.Size = new Size(324, 71);
            itemTypeGB.TabIndex = 227;
            itemTypeGB.TabStop = false;
            itemTypeGB.Text = "item Type";
            // 
            // darkButton70
            // 
            darkButton70.FlatStyle = FlatStyle.Flat;
            darkButton70.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            darkButton70.Location = new Point(290, 33);
            darkButton70.Margin = new Padding(4, 3, 4, 3);
            darkButton70.BackColor = Color.FromArgb(56, 56, 56);
            darkButton70.FlatAppearance.BorderSize = 0;
            darkButton70.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton70.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton70.UseVisualStyleBackColor = false;
            darkButton70.Name = "darkButton70";
            darkButton70.Size = new Size(25, 25);
            darkButton70.TabIndex = 179;
            darkButton70.Text = "+";
            darkButton70.Click += darkButton70_Click;
            // 
            // SpawnGearItemTypeTB
            // 
            SpawnGearItemTypeTB.BackColor = Color.FromArgb(56, 56, 56);
            SpawnGearItemTypeTB.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnGearItemTypeTB.Location = new Point(7, 34);
            SpawnGearItemTypeTB.Margin = new Padding(4, 3, 4, 3);
            SpawnGearItemTypeTB.BorderStyle = BorderStyle.FixedSingle;
            SpawnGearItemTypeTB.Name = "SpawnGearItemTypeTB";
            SpawnGearItemTypeTB.ReadOnly = true;
            SpawnGearItemTypeTB.Size = new Size(279, 23);
            SpawnGearItemTypeTB.TabIndex = 180;
            // 
            // SpawnGearItemControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(itemTypeGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "SpawnGearItemControl";
            Size = new Size(332, 80);
            itemTypeGB.ResumeLayout(false);
            itemTypeGB.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox itemTypeGB;
        private Button darkButton70;
        private Day2eEditor.DarkTextBox SpawnGearItemTypeTB;
    }
}
