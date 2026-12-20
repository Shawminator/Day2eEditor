namespace EconomyPlugin
{
    partial class SpawnGearSpawnWeightControl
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
            spawnWeightGB = new Day2eEditor.DarkGroupBox();
            spawnWeightNUD = new Day2eEditor.DarkNumericUpDown();
            spawnWeightGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spawnWeightNUD).BeginInit();
            SuspendLayout();
            // 
            // spawnWeightGB
            // 
            spawnWeightGB.Controls.Add(spawnWeightNUD);
            spawnWeightGB.Location = new Point(0, 0);
            spawnWeightGB.Margin = new Padding(4, 3, 4, 3);
            spawnWeightGB.Name = "spawnWeightGB";
            spawnWeightGB.Padding = new Padding(4, 3, 4, 3);
            spawnWeightGB.Size = new Size(140, 60);
            spawnWeightGB.TabIndex = 228;
            spawnWeightGB.TabStop = false;
            spawnWeightGB.Text = "Spawn Weight";
            // 
            // spawnWeightNUD
            // 
            spawnWeightNUD.BackColor = Color.FromArgb(56, 56, 56);
            spawnWeightNUD.ForeColor = Color.FromArgb(230, 230, 230);
            spawnWeightNUD.Location = new Point(7, 22);
            spawnWeightNUD.Margin = new Padding(4, 3, 4, 3);
            spawnWeightNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            spawnWeightNUD.BorderStyle = BorderStyle.FixedSingle;
            spawnWeightNUD.Name = "spawnWeightNUD";
            spawnWeightNUD.Size = new Size(122, 23);
            spawnWeightNUD.TabIndex = 186;
            spawnWeightNUD.TextAlign = HorizontalAlignment.Center;
            spawnWeightNUD.ValueChanged += spawnWeightNUD_ValueChanged;
            // 
            // SpawnGearSpawnWeightControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(spawnWeightGB);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "SpawnGearSpawnWeightControl";
            Size = new Size(150, 66);
            spawnWeightGB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spawnWeightNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox spawnWeightGB;
        private Day2eEditor.DarkNumericUpDown spawnWeightNUD;
    }
}
