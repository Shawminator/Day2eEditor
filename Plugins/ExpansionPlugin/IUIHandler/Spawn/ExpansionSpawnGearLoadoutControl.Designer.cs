namespace ExpansionPlugin
{
    partial class ExpansionSpawnGearLoadoutControl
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
            groupBox66 = new Day2eEditor.DarkGroupBox();
            darkLabel172 = new Label();
            MaleChanceNUD = new Day2eEditor.DarkNumericUpDown();
            darkButton64 = new Button();
            groupBox66.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MaleChanceNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox66
            // 
            groupBox66.Controls.Add(darkLabel172);
            groupBox66.Controls.Add(MaleChanceNUD);
            groupBox66.Controls.Add(darkButton64);
            groupBox66.Location = new Point(0, 0);
            groupBox66.Margin = new Padding(4, 3, 4, 3);
            groupBox66.Name = "groupBox66";
            groupBox66.Padding = new Padding(4, 3, 4, 3);
            groupBox66.Size = new Size(293, 66);
            groupBox66.TabIndex = 6;
            groupBox66.TabStop = false;
            groupBox66.Text = "Spawn Loadouts";
            // 
            // darkLabel172
            // 
            darkLabel172.AutoSize = true;
            darkLabel172.ForeColor = Color.FromArgb(230, 230, 230);
            darkLabel172.Location = new Point(14, 25);
            darkLabel172.Margin = new Padding(4, 0, 4, 0);
            darkLabel172.Name = "darkLabel172";
            darkLabel172.Size = new Size(47, 15);
            darkLabel172.TabIndex = 5;
            darkLabel172.Text = "Chance";
            // 
            // MaleChanceNUD
            // 
            MaleChanceNUD.BackColor = Color.FromArgb(56, 56, 56);
            MaleChanceNUD.DecimalPlaces = 2;
            MaleChanceNUD.ForeColor = Color.FromArgb(230, 230, 230);
            MaleChanceNUD.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            MaleChanceNUD.Location = new Point(93, 23);
            MaleChanceNUD.Margin = new Padding(4, 3, 4, 3);
            MaleChanceNUD.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            MaleChanceNUD.BorderStyle = BorderStyle.FixedSingle;
            MaleChanceNUD.Name = "MaleChanceNUD";
            MaleChanceNUD.Size = new Size(184, 23);
            MaleChanceNUD.TabIndex = 6;
            MaleChanceNUD.Tag = "SpawnSelectionScreenMenuID";
            MaleChanceNUD.TextAlign = HorizontalAlignment.Center;
            MaleChanceNUD.ValueChanged += MaleChanceNUD_ValueChanged;
            // 
            // darkButton64
            // 
            darkButton64.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            darkButton64.Location = new Point(182, 198);
            darkButton64.Margin = new Padding(4, 3, 4, 3);
            darkButton64.BackColor = Color.FromArgb(56, 56, 56);
            darkButton64.FlatStyle = FlatStyle.Flat;
            darkButton64.FlatAppearance.BorderSize = 0;
            darkButton64.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            darkButton64.ForeColor = Color.FromArgb(230, 230, 230);
            darkButton64.UseVisualStyleBackColor = false;
            darkButton64.Name = "darkButton64";
            darkButton64.Size = new Size(142, 27);
            darkButton64.TabIndex = 2;
            darkButton64.Text = "Remove";
            // 
            // ExpansionSpawnGearLoadoutControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox66);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "ExpansionSpawnGearLoadoutControl";
            Size = new Size(293, 66);
            groupBox66.ResumeLayout(false);
            groupBox66.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MaleChanceNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox66;
        private Label darkLabel172;
        private Day2eEditor.DarkNumericUpDown MaleChanceNUD;
        private Button darkButton64;
    }
}
