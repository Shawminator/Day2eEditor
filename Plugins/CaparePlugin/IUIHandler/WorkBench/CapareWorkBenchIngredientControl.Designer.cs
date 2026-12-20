namespace CaparePlugin
{
    partial class CapareWorkBenchIngredientControl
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
            IngredientNameL = new Label();
            IngredientNameTB = new Day2eEditor.DarkTextBox();
            PickTypeButton = new Button();
            PreviewImageL = new Label();
            PreviewImageTB = new Day2eEditor.DarkTextBox();
            PreviewNameL = new Label();
            PreviewNameTB = new Day2eEditor.DarkTextBox();
            IsQuantityL = new Label();
            IsQuantityCB = new Day2eEditor.DarkCheckBox();
            IngredientAmountL = new Label();
            IngredientAmountNUD = new Day2eEditor.DarkNumericUpDown();
            DestroyAfterUseL = new Label();
            DestroyAfterUseCB = new Day2eEditor.DarkCheckBox();
            HealthDecreaseL = new Label();
            HealthDecreaseNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)IngredientAmountNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HealthDecreaseNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(IngredientNameL);
            groupBox1.Controls.Add(IngredientNameTB);
            groupBox1.Controls.Add(PickTypeButton);
            groupBox1.Controls.Add(PreviewImageL);
            groupBox1.Controls.Add(PreviewImageTB);
            groupBox1.Controls.Add(PreviewNameL);
            groupBox1.Controls.Add(PreviewNameTB);
            groupBox1.Controls.Add(IsQuantityL);
            groupBox1.Controls.Add(IsQuantityCB);
            groupBox1.Controls.Add(IngredientAmountL);
            groupBox1.Controls.Add(IngredientAmountNUD);
            groupBox1.Controls.Add(DestroyAfterUseL);
            groupBox1.Controls.Add(DestroyAfterUseCB);
            groupBox1.Controls.Add(HealthDecreaseL);
            groupBox1.Controls.Add(HealthDecreaseNUD);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 243);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ingredient";
            //
            // IngredientNameL
            //
            IngredientNameL.AutoSize = true;
            IngredientNameL.ForeColor = Color.FromArgb(230, 230, 230);
            IngredientNameL.Location = new Point(11, 37);
            IngredientNameL.Margin = new Padding(4, 0, 4, 0);
            IngredientNameL.Name = "IngredientNameL";
            IngredientNameL.Size = new Size(105, 15);
            IngredientNameL.TabIndex = 0;
            IngredientNameL.Text = "Ingredient Name";
            //
            // IngredientNameTB
            //
            IngredientNameTB.BackColor = Color.FromArgb(56, 56, 56);
            IngredientNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            IngredientNameTB.Location = new Point(190, 34);
            IngredientNameTB.Margin = new Padding(4, 3, 4, 3);
            IngredientNameTB.BorderStyle = BorderStyle.FixedSingle;
            IngredientNameTB.Name = "IngredientNameTB";
            IngredientNameTB.Size = new Size(196, 23);
            IngredientNameTB.TabIndex = 1;
            IngredientNameTB.TextChanged += IngredientNameTB_TextChanged;
            //
            // PickTypeButton
            //
            PickTypeButton.BackColor = Color.FromArgb(56, 56, 56);
            PickTypeButton.FlatAppearance.BorderSize = 0;
            PickTypeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 68, 68);
            PickTypeButton.FlatStyle = FlatStyle.Flat;
            PickTypeButton.ForeColor = Color.FromArgb(230, 230, 230);
            PickTypeButton.Location = new Point(390, 33);
            PickTypeButton.Margin = new Padding(4, 3, 4, 3);
            PickTypeButton.Name = "PickTypeButton";
            PickTypeButton.Size = new Size(30, 25);
            PickTypeButton.TabIndex = 50;
            PickTypeButton.Text = "...";
            PickTypeButton.UseVisualStyleBackColor = false;
            PickTypeButton.Click += PickTypeButton_Click;
            //
            // PreviewImageL
            //
            PreviewImageL.AutoSize = true;
            PreviewImageL.ForeColor = Color.FromArgb(230, 230, 230);
            PreviewImageL.Location = new Point(11, 66);
            PreviewImageL.Margin = new Padding(4, 0, 4, 0);
            PreviewImageL.Name = "PreviewImageL";
            PreviewImageL.Size = new Size(91, 15);
            PreviewImageL.TabIndex = 2;
            PreviewImageL.Text = "Preview Image";
            //
            // PreviewImageTB
            //
            PreviewImageTB.BackColor = Color.FromArgb(56, 56, 56);
            PreviewImageTB.ForeColor = Color.FromArgb(230, 230, 230);
            PreviewImageTB.Location = new Point(190, 63);
            PreviewImageTB.Margin = new Padding(4, 3, 4, 3);
            PreviewImageTB.BorderStyle = BorderStyle.FixedSingle;
            PreviewImageTB.Name = "PreviewImageTB";
            PreviewImageTB.Size = new Size(230, 23);
            PreviewImageTB.TabIndex = 3;
            PreviewImageTB.TextChanged += PreviewImageTB_TextChanged;
            //
            // PreviewNameL
            //
            PreviewNameL.AutoSize = true;
            PreviewNameL.ForeColor = Color.FromArgb(230, 230, 230);
            PreviewNameL.Location = new Point(11, 95);
            PreviewNameL.Margin = new Padding(4, 0, 4, 0);
            PreviewNameL.Name = "PreviewNameL";
            PreviewNameL.Size = new Size(84, 15);
            PreviewNameL.TabIndex = 4;
            PreviewNameL.Text = "Preview Name";
            //
            // PreviewNameTB
            //
            PreviewNameTB.BackColor = Color.FromArgb(56, 56, 56);
            PreviewNameTB.ForeColor = Color.FromArgb(230, 230, 230);
            PreviewNameTB.Location = new Point(190, 92);
            PreviewNameTB.Margin = new Padding(4, 3, 4, 3);
            PreviewNameTB.BorderStyle = BorderStyle.FixedSingle;
            PreviewNameTB.Name = "PreviewNameTB";
            PreviewNameTB.Size = new Size(230, 23);
            PreviewNameTB.TabIndex = 5;
            PreviewNameTB.TextChanged += PreviewNameTB_TextChanged;
            //
            // IsQuantityL
            //
            IsQuantityL.AutoSize = true;
            IsQuantityL.ForeColor = Color.FromArgb(230, 230, 230);
            IsQuantityL.Location = new Point(11, 124);
            IsQuantityL.Margin = new Padding(4, 0, 4, 0);
            IsQuantityL.Name = "IsQuantityL";
            IsQuantityL.Size = new Size(77, 15);
            IsQuantityL.TabIndex = 6;
            IsQuantityL.Text = "Is Quantity";
            //
            // IsQuantityCB
            //
            IsQuantityCB.AutoSize = true;
            IsQuantityCB.Location = new Point(190, 124);
            IsQuantityCB.Margin = new Padding(4, 3, 4, 3);
            IsQuantityCB.Name = "IsQuantityCB";
            IsQuantityCB.Size = new Size(15, 14);
            IsQuantityCB.TabIndex = 7;
            IsQuantityCB.CheckedChanged += IsQuantityCB_CheckedChanged;
            //
            // IngredientAmountL
            //
            IngredientAmountL.AutoSize = true;
            IngredientAmountL.ForeColor = Color.FromArgb(230, 230, 230);
            IngredientAmountL.Location = new Point(11, 153);
            IngredientAmountL.Margin = new Padding(4, 0, 4, 0);
            IngredientAmountL.Name = "IngredientAmountL";
            IngredientAmountL.Size = new Size(119, 15);
            IngredientAmountL.TabIndex = 8;
            IngredientAmountL.Text = "Ingredient Amount";
            //
            // IngredientAmountNUD
            //
            IngredientAmountNUD.BackColor = Color.FromArgb(56, 56, 56);
            IngredientAmountNUD.ForeColor = Color.FromArgb(230, 230, 230);
            IngredientAmountNUD.Location = new Point(190, 150);
            IngredientAmountNUD.Margin = new Padding(4, 3, 4, 3);
            IngredientAmountNUD.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            IngredientAmountNUD.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            IngredientAmountNUD.BorderStyle = BorderStyle.None;
            IngredientAmountNUD.TextAlign = HorizontalAlignment.Right;
            IngredientAmountNUD.Name = "IngredientAmountNUD";
            IngredientAmountNUD.Size = new Size(230, 23);
            IngredientAmountNUD.TabIndex = 9;
            IngredientAmountNUD.ValueChanged += IngredientAmountNUD_ValueChanged;
            //
            // DestroyAfterUseL
            //
            DestroyAfterUseL.AutoSize = true;
            DestroyAfterUseL.ForeColor = Color.FromArgb(230, 230, 230);
            DestroyAfterUseL.Location = new Point(11, 182);
            DestroyAfterUseL.Margin = new Padding(4, 0, 4, 0);
            DestroyAfterUseL.Name = "DestroyAfterUseL";
            DestroyAfterUseL.Size = new Size(119, 15);
            DestroyAfterUseL.TabIndex = 10;
            DestroyAfterUseL.Text = "Destroy After Use";
            //
            // DestroyAfterUseCB
            //
            DestroyAfterUseCB.AutoSize = true;
            DestroyAfterUseCB.Location = new Point(190, 182);
            DestroyAfterUseCB.Margin = new Padding(4, 3, 4, 3);
            DestroyAfterUseCB.Name = "DestroyAfterUseCB";
            DestroyAfterUseCB.Size = new Size(15, 14);
            DestroyAfterUseCB.TabIndex = 11;
            DestroyAfterUseCB.CheckedChanged += DestroyAfterUseCB_CheckedChanged;
            //
            // HealthDecreaseL
            //
            HealthDecreaseL.AutoSize = true;
            HealthDecreaseL.ForeColor = Color.FromArgb(230, 230, 230);
            HealthDecreaseL.Location = new Point(11, 211);
            HealthDecreaseL.Margin = new Padding(4, 0, 4, 0);
            HealthDecreaseL.Name = "HealthDecreaseL";
            HealthDecreaseL.Size = new Size(105, 15);
            HealthDecreaseL.TabIndex = 12;
            HealthDecreaseL.Text = "Health Decrease";
            //
            // HealthDecreaseNUD
            //
            HealthDecreaseNUD.BackColor = Color.FromArgb(56, 56, 56);
            HealthDecreaseNUD.DecimalPlaces = 2;
            HealthDecreaseNUD.ForeColor = Color.FromArgb(230, 230, 230);
            HealthDecreaseNUD.Location = new Point(190, 208);
            HealthDecreaseNUD.Margin = new Padding(4, 3, 4, 3);
            HealthDecreaseNUD.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            HealthDecreaseNUD.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            HealthDecreaseNUD.BorderStyle = BorderStyle.None;
            HealthDecreaseNUD.TextAlign = HorizontalAlignment.Right;
            HealthDecreaseNUD.Name = "HealthDecreaseNUD";
            HealthDecreaseNUD.Size = new Size(230, 23);
            HealthDecreaseNUD.TabIndex = 13;
            HealthDecreaseNUD.ValueChanged += HealthDecreaseNUD_ValueChanged;
            //
            // CapareWorkBenchIngredientControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareWorkBenchIngredientControl";
            Size = new Size(435, 249);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)IngredientAmountNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)HealthDecreaseNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label IngredientNameL;
        private Day2eEditor.DarkTextBox IngredientNameTB;
        private Button PickTypeButton;
        private Label PreviewImageL;
        private Day2eEditor.DarkTextBox PreviewImageTB;
        private Label PreviewNameL;
        private Day2eEditor.DarkTextBox PreviewNameTB;
        private Label IsQuantityL;
        private Day2eEditor.DarkCheckBox IsQuantityCB;
        private Label IngredientAmountL;
        private Day2eEditor.DarkNumericUpDown IngredientAmountNUD;
        private Label DestroyAfterUseL;
        private Day2eEditor.DarkCheckBox DestroyAfterUseCB;
        private Label HealthDecreaseL;
        private Day2eEditor.DarkNumericUpDown HealthDecreaseNUD;
    }
}
