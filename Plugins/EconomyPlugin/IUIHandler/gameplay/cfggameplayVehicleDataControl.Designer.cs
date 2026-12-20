namespace EconomyPlugin
{
    partial class cfggameplayVehicleDataControl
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
            canDamageAttachedBikeWheelsCB = new Day2eEditor.DarkCheckBox();
            canDetachAttachedBikeWheelsCB = new Day2eEditor.DarkCheckBox();
            canDamageAttachedCarWheelsCB = new Day2eEditor.DarkCheckBox();
            canDetachAttachedCarWheelsCB = new Day2eEditor.DarkCheckBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            boatDecayMultiplierNUD = new Day2eEditor.DarkNumericUpDown();
            label198 = new Label();
            motorbikeDecayMultiplierNUD = new Day2eEditor.DarkNumericUpDown();
            labelMotorbikeDecay = new Label();
            carDecayMultiplierNUD = new Day2eEditor.DarkNumericUpDown();
            labelCarDecay = new Label();
            groupBox95.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)boatDecayMultiplierNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)motorbikeDecayMultiplierNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)carDecayMultiplierNUD).BeginInit();
            SuspendLayout();
            // 
            // groupBox95
            // 
            groupBox95.Controls.Add(canDamageAttachedBikeWheelsCB);
            groupBox95.Controls.Add(canDetachAttachedBikeWheelsCB);
            groupBox95.Controls.Add(canDamageAttachedCarWheelsCB);
            groupBox95.Controls.Add(canDetachAttachedCarWheelsCB);
            groupBox95.Controls.Add(label4);
            groupBox95.Controls.Add(label3);
            groupBox95.Controls.Add(label2);
            groupBox95.Controls.Add(label1);
            groupBox95.Controls.Add(boatDecayMultiplierNUD);
            groupBox95.Controls.Add(label198);
            groupBox95.Controls.Add(motorbikeDecayMultiplierNUD);
            groupBox95.Controls.Add(labelMotorbikeDecay);
            groupBox95.Controls.Add(carDecayMultiplierNUD);
            groupBox95.Controls.Add(labelCarDecay);
            groupBox95.Location = new Point(0, 0);
            groupBox95.Margin = new Padding(4, 3, 4, 3);
            groupBox95.Name = "groupBox95";
            groupBox95.Padding = new Padding(4, 3, 4, 3);
            groupBox95.Size = new Size(414, 238);
            groupBox95.TabIndex = 88;
            groupBox95.TabStop = false;
            groupBox95.Text = "Vehicle Data";
            // 
            // canDamageAttachedBikeWheelsCB
            // 
            canDamageAttachedBikeWheelsCB.AutoSize = true;
            canDamageAttachedBikeWheelsCB.Location = new Point(271, 206);
            canDamageAttachedBikeWheelsCB.Name = "canDamageAttachedBikeWheelsCB";
            canDamageAttachedBikeWheelsCB.Size = new Size(15, 14);
            canDamageAttachedBikeWheelsCB.TabIndex = 78;
            canDamageAttachedBikeWheelsCB.CheckedChanged += canDamageAttachedBikeWheelsCB_CheckedChanged;
            // 
            // canDetachAttachedBikeWheelsCB
            // 
            canDetachAttachedBikeWheelsCB.AutoSize = true;
            canDetachAttachedBikeWheelsCB.Location = new Point(271, 176);
            canDetachAttachedBikeWheelsCB.Name = "canDetachAttachedBikeWheelsCB";
            canDetachAttachedBikeWheelsCB.Size = new Size(15, 14);
            canDetachAttachedBikeWheelsCB.TabIndex = 77;
            canDetachAttachedBikeWheelsCB.CheckedChanged += canDetachAttachedBikeWheelsCB_CheckedChanged;
            // 
            // canDamageAttachedCarWheelsCB
            // 
            canDamageAttachedCarWheelsCB.AutoSize = true;
            canDamageAttachedCarWheelsCB.Location = new Point(271, 146);
            canDamageAttachedCarWheelsCB.Name = "canDamageAttachedCarWheelsCB";
            canDamageAttachedCarWheelsCB.Size = new Size(15, 14);
            canDamageAttachedCarWheelsCB.TabIndex = 76;
            canDamageAttachedCarWheelsCB.CheckedChanged += canDamageAttachedCarWheelsCB_CheckedChanged;
            // 
            // canDetachAttachedCarWheelsCB
            // 
            canDetachAttachedCarWheelsCB.AutoSize = true;
            canDetachAttachedCarWheelsCB.Location = new Point(271, 115);
            canDetachAttachedCarWheelsCB.Name = "canDetachAttachedCarWheelsCB";
            canDetachAttachedCarWheelsCB.Size = new Size(15, 14);
            canDetachAttachedCarWheelsCB.TabIndex = 75;
            canDetachAttachedCarWheelsCB.CheckedChanged += canDetachAttachedCarWheelsCB_CheckedChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(230, 230, 230);
            label4.Location = new Point(14, 205);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(192, 15);
            label4.TabIndex = 74;
            label4.Text = "Can Damage Attached Bike Wheels";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(230, 230, 230);
            label3.Location = new Point(14, 175);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(185, 15);
            label3.TabIndex = 73;
            label3.Text = "Can Detach Attached Bike Wheels";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(230, 230, 230);
            label2.Location = new Point(14, 145);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(188, 15);
            label2.TabIndex = 72;
            label2.Text = "Can Damage Attached Car Wheels";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(230, 230, 230);
            label1.Location = new Point(14, 115);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(181, 15);
            label1.TabIndex = 71;
            label1.Text = "Can Detach Attached Car Wheels";
            // 
            // boatDecayMultiplierNUD
            // 
            boatDecayMultiplierNUD.BackColor = Color.FromArgb(56, 56, 56);
            boatDecayMultiplierNUD.DecimalPlaces = 2;
            boatDecayMultiplierNUD.ForeColor = Color.FromArgb(230, 230, 230);
            boatDecayMultiplierNUD.Location = new Point(271, 23);
            boatDecayMultiplierNUD.Margin = new Padding(4, 3, 4, 3);
            boatDecayMultiplierNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            boatDecayMultiplierNUD.BorderStyle = BorderStyle.FixedSingle;
            boatDecayMultiplierNUD.Name = "boatDecayMultiplierNUD";
            boatDecayMultiplierNUD.Size = new Size(113, 23);
            boatDecayMultiplierNUD.TabIndex = 70;
            boatDecayMultiplierNUD.TextAlign = HorizontalAlignment.Center;
            boatDecayMultiplierNUD.ValueChanged += boatDecayMultiplierNUD_ValueChanged;
            // 
            // label198
            // 
            label198.AutoSize = true;
            label198.ForeColor = Color.FromArgb(230, 230, 230);
            label198.Location = new Point(14, 25);
            label198.Margin = new Padding(4, 0, 4, 0);
            label198.Name = "label198";
            label198.Size = new Size(120, 15);
            label198.TabIndex = 69;
            label198.Text = "boat Decay Multiplier";
            // 
            // motorbikeDecayMultiplierNUD
            // 
            motorbikeDecayMultiplierNUD.BackColor = Color.FromArgb(56, 56, 56);
            motorbikeDecayMultiplierNUD.DecimalPlaces = 2;
            motorbikeDecayMultiplierNUD.ForeColor = Color.FromArgb(230, 230, 230);
            motorbikeDecayMultiplierNUD.Location = new Point(271, 53);
            motorbikeDecayMultiplierNUD.Margin = new Padding(4, 3, 4, 3);
            motorbikeDecayMultiplierNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            motorbikeDecayMultiplierNUD.BorderStyle = BorderStyle.FixedSingle;
            motorbikeDecayMultiplierNUD.Name = "motorbikeDecayMultiplierNUD";
            motorbikeDecayMultiplierNUD.Size = new Size(113, 23);
            motorbikeDecayMultiplierNUD.TabIndex = 80;
            motorbikeDecayMultiplierNUD.TextAlign = HorizontalAlignment.Center;
            motorbikeDecayMultiplierNUD.ValueChanged += motorbikeDecayMultiplierNUD_ValueChanged;
            // 
            // labelMotorbikeDecay
            // 
            labelMotorbikeDecay.AutoSize = true;
            labelMotorbikeDecay.ForeColor = Color.FromArgb(230, 230, 230);
            labelMotorbikeDecay.Location = new Point(14, 55);
            labelMotorbikeDecay.Margin = new Padding(4, 0, 4, 0);
            labelMotorbikeDecay.Name = "labelMotorbikeDecay";
            labelMotorbikeDecay.Size = new Size(152, 15);
            labelMotorbikeDecay.TabIndex = 79;
            labelMotorbikeDecay.Text = "motorbike Decay Multiplier";
            // 
            // carDecayMultiplierNUD
            // 
            carDecayMultiplierNUD.BackColor = Color.FromArgb(56, 56, 56);
            carDecayMultiplierNUD.DecimalPlaces = 2;
            carDecayMultiplierNUD.ForeColor = Color.FromArgb(230, 230, 230);
            carDecayMultiplierNUD.Location = new Point(271, 83);
            carDecayMultiplierNUD.Margin = new Padding(4, 3, 4, 3);
            carDecayMultiplierNUD.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            carDecayMultiplierNUD.BorderStyle = BorderStyle.FixedSingle;
            carDecayMultiplierNUD.Name = "carDecayMultiplierNUD";
            carDecayMultiplierNUD.Size = new Size(113, 23);
            carDecayMultiplierNUD.TabIndex = 82;
            carDecayMultiplierNUD.TextAlign = HorizontalAlignment.Center;
            carDecayMultiplierNUD.ValueChanged += carDecayMultiplierNUD_ValueChanged;
            // 
            // labelCarDecay
            // 
            labelCarDecay.AutoSize = true;
            labelCarDecay.ForeColor = Color.FromArgb(230, 230, 230);
            labelCarDecay.Location = new Point(14, 85);
            labelCarDecay.Margin = new Padding(4, 0, 4, 0);
            labelCarDecay.Name = "labelCarDecay";
            labelCarDecay.Size = new Size(118, 15);
            labelCarDecay.TabIndex = 81;
            labelCarDecay.Text = "car Decay Multiplier";
            // 
            // cfggameplayVehicleDataControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox95);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "cfggameplayVehicleDataControl";
            Size = new Size(414, 238);
            groupBox95.ResumeLayout(false);
            groupBox95.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)boatDecayMultiplierNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)motorbikeDecayMultiplierNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)carDecayMultiplierNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox95;
        private Day2eEditor.DarkNumericUpDown boatDecayMultiplierNUD;
        private Label label198;
        private Label label3;
        private Label label2;
        private Label label1;
        private Day2eEditor.DarkCheckBox canDetachAttachedCarWheelsCB;
        private Label label4;
        private Day2eEditor.DarkCheckBox canDamageAttachedBikeWheelsCB;
        private Day2eEditor.DarkCheckBox canDetachAttachedBikeWheelsCB;
        private Day2eEditor.DarkCheckBox canDamageAttachedCarWheelsCB;
        private Day2eEditor.DarkNumericUpDown motorbikeDecayMultiplierNUD;
        private Label labelMotorbikeDecay;
        private Day2eEditor.DarkNumericUpDown carDecayMultiplierNUD;
        private Label labelCarDecay;
    }
}
