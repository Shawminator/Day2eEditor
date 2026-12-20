namespace CaparePlugin
{
    partial class CapareBedSpawnGeneralControl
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
            NumberOfBedspawnAllowedNUDL = new Label();
            NumberOfBedspawnAllowedNUD = new Day2eEditor.DarkNumericUpDown();
            UseRandomBedWhenMultipleCBL = new Label();
            UseRandomBedWhenMultipleCB = new Day2eEditor.DarkCheckBox();
            SpawnHeightOffsetNUDL = new Label();
            SpawnHeightOffsetNUD = new Day2eEditor.DarkNumericUpDown();
            BedLifetimeSecondsNUDL = new Label();
            BedLifetimeSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            RefreshLifetimeOnUseCBL = new Label();
            RefreshLifetimeOnUseCB = new Day2eEditor.DarkCheckBox();
            UseExpansionFlagRespawnCBL = new Label();
            UseExpansionFlagRespawnCB = new Day2eEditor.DarkCheckBox();
            groupBox2 = new Day2eEditor.DarkGroupBox();
            CanDestroyOtherBedsCBL = new Label();
            CanDestroyOtherBedsCB = new Day2eEditor.DarkCheckBox();
            DestroyTimeSecondsNUDL = new Label();
            DestroyTimeSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox3 = new Day2eEditor.DarkGroupBox();
            EnableSpawnSelectMenuCBL = new Label();
            EnableSpawnSelectMenuCB = new Day2eEditor.DarkCheckBox();
            SpawnSelectTimeoutSecondsNUDL = new Label();
            SpawnSelectTimeoutSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            BedRespawnCooldownSecondsNUDL = new Label();
            BedRespawnCooldownSecondsNUD = new Day2eEditor.DarkNumericUpDown();
            HideCharacterWhileSelectingCBL = new Label();
            HideCharacterWhileSelectingCB = new Day2eEditor.DarkCheckBox();
            HoldXNUDL = new Label();
            HoldXNUD = new Day2eEditor.DarkNumericUpDown();
            HoldYNUDL = new Label();
            HoldYNUD = new Day2eEditor.DarkNumericUpDown();
            HoldZNUDL = new Label();
            HoldZNUD = new Day2eEditor.DarkNumericUpDown();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumberOfBedspawnAllowedNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SpawnHeightOffsetNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BedLifetimeSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DestroyTimeSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SpawnSelectTimeoutSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BedRespawnCooldownSecondsNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HoldXNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HoldYNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HoldZNUD).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(NumberOfBedspawnAllowedNUDL);
            groupBox1.Controls.Add(NumberOfBedspawnAllowedNUD);
            groupBox1.Controls.Add(UseRandomBedWhenMultipleCBL);
            groupBox1.Controls.Add(UseRandomBedWhenMultipleCB);
            groupBox1.Controls.Add(SpawnHeightOffsetNUDL);
            groupBox1.Controls.Add(SpawnHeightOffsetNUD);
            groupBox1.Controls.Add(BedLifetimeSecondsNUDL);
            groupBox1.Controls.Add(BedLifetimeSecondsNUD);
            groupBox1.Controls.Add(RefreshLifetimeOnUseCBL);
            groupBox1.Controls.Add(RefreshLifetimeOnUseCB);
            groupBox1.Controls.Add(UseExpansionFlagRespawnCBL);
            groupBox1.Controls.Add(UseExpansionFlagRespawnCB);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(435, 203);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Beds";
            //
            // NumberOfBedspawnAllowedNUDL
            //
            NumberOfBedspawnAllowedNUDL.AutoSize = true;
            NumberOfBedspawnAllowedNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            NumberOfBedspawnAllowedNUDL.Location = new Point(11, 28);
            NumberOfBedspawnAllowedNUDL.Margin = new Padding(4, 0, 4, 0);
            NumberOfBedspawnAllowedNUDL.Name = "NumberOfBedspawnAllowedNUDL";
            NumberOfBedspawnAllowedNUDL.TabIndex = 0;
            NumberOfBedspawnAllowedNUDL.Text = "Beds Allowed Per Player";
            //
            // NumberOfBedspawnAllowedNUD
            //
            NumberOfBedspawnAllowedNUD.BackColor = Color.FromArgb(56, 56, 56);
            NumberOfBedspawnAllowedNUD.ForeColor = Color.FromArgb(230, 230, 230);
            NumberOfBedspawnAllowedNUD.Location = new Point(190, 25);
            NumberOfBedspawnAllowedNUD.Margin = new Padding(4, 3, 4, 3);
            NumberOfBedspawnAllowedNUD.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            NumberOfBedspawnAllowedNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumberOfBedspawnAllowedNUD.BorderStyle = BorderStyle.FixedSingle;
            NumberOfBedspawnAllowedNUD.Name = "NumberOfBedspawnAllowedNUD";
            NumberOfBedspawnAllowedNUD.Size = new Size(230, 23);
            NumberOfBedspawnAllowedNUD.TabIndex = 1;
            NumberOfBedspawnAllowedNUD.TextAlign = HorizontalAlignment.Center;
            NumberOfBedspawnAllowedNUD.ValueChanged += NumberOfBedspawnAllowedNUD_ValueChanged;
            //
            // UseRandomBedWhenMultipleCBL
            //
            UseRandomBedWhenMultipleCBL.AutoSize = true;
            UseRandomBedWhenMultipleCBL.ForeColor = Color.FromArgb(230, 230, 230);
            UseRandomBedWhenMultipleCBL.Location = new Point(11, 54);
            UseRandomBedWhenMultipleCBL.Margin = new Padding(4, 0, 4, 0);
            UseRandomBedWhenMultipleCBL.Name = "UseRandomBedWhenMultipleCBL";
            UseRandomBedWhenMultipleCBL.TabIndex = 2;
            UseRandomBedWhenMultipleCBL.Text = "Random Bed When Multiple";
            //
            // UseRandomBedWhenMultipleCB
            //
            UseRandomBedWhenMultipleCB.AutoSize = true;
            UseRandomBedWhenMultipleCB.Location = new Point(190, 54);
            UseRandomBedWhenMultipleCB.Margin = new Padding(4, 3, 4, 3);
            UseRandomBedWhenMultipleCB.Name = "UseRandomBedWhenMultipleCB";
            UseRandomBedWhenMultipleCB.Size = new Size(15, 14);
            UseRandomBedWhenMultipleCB.TabIndex = 3;
            UseRandomBedWhenMultipleCB.CheckedChanged += UseRandomBedWhenMultipleCB_CheckedChanged;
            //
            // SpawnHeightOffsetNUDL
            //
            SpawnHeightOffsetNUDL.AutoSize = true;
            SpawnHeightOffsetNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnHeightOffsetNUDL.Location = new Point(11, 86);
            SpawnHeightOffsetNUDL.Margin = new Padding(4, 0, 4, 0);
            SpawnHeightOffsetNUDL.Name = "SpawnHeightOffsetNUDL";
            SpawnHeightOffsetNUDL.TabIndex = 4;
            SpawnHeightOffsetNUDL.Text = "Spawn Height Offset";
            //
            // SpawnHeightOffsetNUD
            //
            SpawnHeightOffsetNUD.BackColor = Color.FromArgb(56, 56, 56);
            SpawnHeightOffsetNUD.DecimalPlaces = 2;
            SpawnHeightOffsetNUD.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnHeightOffsetNUD.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            SpawnHeightOffsetNUD.Location = new Point(190, 83);
            SpawnHeightOffsetNUD.Margin = new Padding(4, 3, 4, 3);
            SpawnHeightOffsetNUD.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            SpawnHeightOffsetNUD.BorderStyle = BorderStyle.FixedSingle;
            SpawnHeightOffsetNUD.Name = "SpawnHeightOffsetNUD";
            SpawnHeightOffsetNUD.Size = new Size(230, 23);
            SpawnHeightOffsetNUD.TabIndex = 5;
            SpawnHeightOffsetNUD.TextAlign = HorizontalAlignment.Center;
            SpawnHeightOffsetNUD.ValueChanged += SpawnHeightOffsetNUD_ValueChanged;
            //
            // BedLifetimeSecondsNUDL
            //
            BedLifetimeSecondsNUDL.AutoSize = true;
            BedLifetimeSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            BedLifetimeSecondsNUDL.Location = new Point(11, 115);
            BedLifetimeSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            BedLifetimeSecondsNUDL.Name = "BedLifetimeSecondsNUDL";
            BedLifetimeSecondsNUDL.TabIndex = 6;
            BedLifetimeSecondsNUDL.Text = "Bed Lifetime (s, 0 = types.xml)";
            //
            // BedLifetimeSecondsNUD
            //
            BedLifetimeSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            BedLifetimeSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            BedLifetimeSecondsNUD.Location = new Point(190, 112);
            BedLifetimeSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            BedLifetimeSecondsNUD.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            BedLifetimeSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            BedLifetimeSecondsNUD.Name = "BedLifetimeSecondsNUD";
            BedLifetimeSecondsNUD.Size = new Size(230, 23);
            BedLifetimeSecondsNUD.TabIndex = 7;
            BedLifetimeSecondsNUD.TextAlign = HorizontalAlignment.Center;
            BedLifetimeSecondsNUD.ValueChanged += BedLifetimeSecondsNUD_ValueChanged;
            //
            // RefreshLifetimeOnUseCBL
            //
            RefreshLifetimeOnUseCBL.AutoSize = true;
            RefreshLifetimeOnUseCBL.ForeColor = Color.FromArgb(230, 230, 230);
            RefreshLifetimeOnUseCBL.Location = new Point(11, 141);
            RefreshLifetimeOnUseCBL.Margin = new Padding(4, 0, 4, 0);
            RefreshLifetimeOnUseCBL.Name = "RefreshLifetimeOnUseCBL";
            RefreshLifetimeOnUseCBL.TabIndex = 8;
            RefreshLifetimeOnUseCBL.Text = "Refresh Lifetime On Use";
            //
            // RefreshLifetimeOnUseCB
            //
            RefreshLifetimeOnUseCB.AutoSize = true;
            RefreshLifetimeOnUseCB.Location = new Point(190, 141);
            RefreshLifetimeOnUseCB.Margin = new Padding(4, 3, 4, 3);
            RefreshLifetimeOnUseCB.Name = "RefreshLifetimeOnUseCB";
            RefreshLifetimeOnUseCB.Size = new Size(15, 14);
            RefreshLifetimeOnUseCB.TabIndex = 9;
            RefreshLifetimeOnUseCB.CheckedChanged += RefreshLifetimeOnUseCB_CheckedChanged;
            //
            // UseExpansionFlagRespawnCBL
            //
            UseExpansionFlagRespawnCBL.AutoSize = true;
            UseExpansionFlagRespawnCBL.ForeColor = Color.FromArgb(230, 230, 230);
            UseExpansionFlagRespawnCBL.Location = new Point(11, 170);
            UseExpansionFlagRespawnCBL.Margin = new Padding(4, 0, 4, 0);
            UseExpansionFlagRespawnCBL.Name = "UseExpansionFlagRespawnCBL";
            UseExpansionFlagRespawnCBL.TabIndex = 10;
            UseExpansionFlagRespawnCBL.Text = "Use Expansion Flag Respawn";
            //
            // UseExpansionFlagRespawnCB
            //
            UseExpansionFlagRespawnCB.AutoSize = true;
            UseExpansionFlagRespawnCB.Location = new Point(190, 170);
            UseExpansionFlagRespawnCB.Margin = new Padding(4, 3, 4, 3);
            UseExpansionFlagRespawnCB.Name = "UseExpansionFlagRespawnCB";
            UseExpansionFlagRespawnCB.Size = new Size(15, 14);
            UseExpansionFlagRespawnCB.TabIndex = 11;
            UseExpansionFlagRespawnCB.CheckedChanged += UseExpansionFlagRespawnCB_CheckedChanged;
            //
            // groupBox2
            //
            groupBox2.Controls.Add(CanDestroyOtherBedsCBL);
            groupBox2.Controls.Add(CanDestroyOtherBedsCB);
            groupBox2.Controls.Add(DestroyTimeSecondsNUDL);
            groupBox2.Controls.Add(DestroyTimeSecondsNUD);
            groupBox2.Location = new Point(0, 209);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 3, 4, 3);
            groupBox2.Size = new Size(435, 87);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Destroying Beds";
            //
            // CanDestroyOtherBedsCBL
            //
            CanDestroyOtherBedsCBL.AutoSize = true;
            CanDestroyOtherBedsCBL.ForeColor = Color.FromArgb(230, 230, 230);
            CanDestroyOtherBedsCBL.Location = new Point(11, 25);
            CanDestroyOtherBedsCBL.Margin = new Padding(4, 0, 4, 0);
            CanDestroyOtherBedsCBL.Name = "CanDestroyOtherBedsCBL";
            CanDestroyOtherBedsCBL.TabIndex = 12;
            CanDestroyOtherBedsCBL.Text = "Can Destroy Other Beds";
            //
            // CanDestroyOtherBedsCB
            //
            CanDestroyOtherBedsCB.AutoSize = true;
            CanDestroyOtherBedsCB.Location = new Point(190, 25);
            CanDestroyOtherBedsCB.Margin = new Padding(4, 3, 4, 3);
            CanDestroyOtherBedsCB.Name = "CanDestroyOtherBedsCB";
            CanDestroyOtherBedsCB.Size = new Size(15, 14);
            CanDestroyOtherBedsCB.TabIndex = 13;
            CanDestroyOtherBedsCB.CheckedChanged += CanDestroyOtherBedsCB_CheckedChanged;
            //
            // DestroyTimeSecondsNUDL
            //
            DestroyTimeSecondsNUDL.AutoSize = true;
            DestroyTimeSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            DestroyTimeSecondsNUDL.Location = new Point(11, 57);
            DestroyTimeSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            DestroyTimeSecondsNUDL.Name = "DestroyTimeSecondsNUDL";
            DestroyTimeSecondsNUDL.TabIndex = 14;
            DestroyTimeSecondsNUDL.Text = "Destroy Time (s)";
            //
            // DestroyTimeSecondsNUD
            //
            DestroyTimeSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            DestroyTimeSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            DestroyTimeSecondsNUD.Location = new Point(190, 54);
            DestroyTimeSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            DestroyTimeSecondsNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            DestroyTimeSecondsNUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            DestroyTimeSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            DestroyTimeSecondsNUD.Name = "DestroyTimeSecondsNUD";
            DestroyTimeSecondsNUD.Size = new Size(230, 23);
            DestroyTimeSecondsNUD.TabIndex = 15;
            DestroyTimeSecondsNUD.TextAlign = HorizontalAlignment.Center;
            DestroyTimeSecondsNUD.ValueChanged += DestroyTimeSecondsNUD_ValueChanged;
            //
            // groupBox3
            //
            groupBox3.Controls.Add(EnableSpawnSelectMenuCBL);
            groupBox3.Controls.Add(EnableSpawnSelectMenuCB);
            groupBox3.Controls.Add(SpawnSelectTimeoutSecondsNUDL);
            groupBox3.Controls.Add(SpawnSelectTimeoutSecondsNUD);
            groupBox3.Controls.Add(BedRespawnCooldownSecondsNUDL);
            groupBox3.Controls.Add(BedRespawnCooldownSecondsNUD);
            groupBox3.Controls.Add(HideCharacterWhileSelectingCBL);
            groupBox3.Controls.Add(HideCharacterWhileSelectingCB);
            groupBox3.Controls.Add(HoldXNUDL);
            groupBox3.Controls.Add(HoldXNUD);
            groupBox3.Controls.Add(HoldYNUDL);
            groupBox3.Controls.Add(HoldYNUD);
            groupBox3.Controls.Add(HoldZNUDL);
            groupBox3.Controls.Add(HoldZNUD);
            groupBox3.Location = new Point(0, 302);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 3, 4, 3);
            groupBox3.Size = new Size(435, 232);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Spawn Select Menu (without Expansion)";
            //
            // EnableSpawnSelectMenuCBL
            //
            EnableSpawnSelectMenuCBL.AutoSize = true;
            EnableSpawnSelectMenuCBL.ForeColor = Color.FromArgb(230, 230, 230);
            EnableSpawnSelectMenuCBL.Location = new Point(11, 25);
            EnableSpawnSelectMenuCBL.Margin = new Padding(4, 0, 4, 0);
            EnableSpawnSelectMenuCBL.Name = "EnableSpawnSelectMenuCBL";
            EnableSpawnSelectMenuCBL.TabIndex = 16;
            EnableSpawnSelectMenuCBL.Text = "Enable Spawn Select Menu";
            //
            // EnableSpawnSelectMenuCB
            //
            EnableSpawnSelectMenuCB.AutoSize = true;
            EnableSpawnSelectMenuCB.Location = new Point(190, 25);
            EnableSpawnSelectMenuCB.Margin = new Padding(4, 3, 4, 3);
            EnableSpawnSelectMenuCB.Name = "EnableSpawnSelectMenuCB";
            EnableSpawnSelectMenuCB.Size = new Size(15, 14);
            EnableSpawnSelectMenuCB.TabIndex = 17;
            EnableSpawnSelectMenuCB.CheckedChanged += EnableSpawnSelectMenuCB_CheckedChanged;
            //
            // SpawnSelectTimeoutSecondsNUDL
            //
            SpawnSelectTimeoutSecondsNUDL.AutoSize = true;
            SpawnSelectTimeoutSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnSelectTimeoutSecondsNUDL.Location = new Point(11, 57);
            SpawnSelectTimeoutSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            SpawnSelectTimeoutSecondsNUDL.Name = "SpawnSelectTimeoutSecondsNUDL";
            SpawnSelectTimeoutSecondsNUDL.TabIndex = 18;
            SpawnSelectTimeoutSecondsNUDL.Text = "Menu Timeout (s)";
            //
            // SpawnSelectTimeoutSecondsNUD
            //
            SpawnSelectTimeoutSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            SpawnSelectTimeoutSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            SpawnSelectTimeoutSecondsNUD.Location = new Point(190, 54);
            SpawnSelectTimeoutSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            SpawnSelectTimeoutSecondsNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            SpawnSelectTimeoutSecondsNUD.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            SpawnSelectTimeoutSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            SpawnSelectTimeoutSecondsNUD.Name = "SpawnSelectTimeoutSecondsNUD";
            SpawnSelectTimeoutSecondsNUD.Size = new Size(230, 23);
            SpawnSelectTimeoutSecondsNUD.TabIndex = 19;
            SpawnSelectTimeoutSecondsNUD.TextAlign = HorizontalAlignment.Center;
            SpawnSelectTimeoutSecondsNUD.ValueChanged += SpawnSelectTimeoutSecondsNUD_ValueChanged;
            //
            // BedRespawnCooldownSecondsNUDL
            //
            BedRespawnCooldownSecondsNUDL.AutoSize = true;
            BedRespawnCooldownSecondsNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            BedRespawnCooldownSecondsNUDL.Location = new Point(11, 86);
            BedRespawnCooldownSecondsNUDL.Margin = new Padding(4, 0, 4, 0);
            BedRespawnCooldownSecondsNUDL.Name = "BedRespawnCooldownSecondsNUDL";
            BedRespawnCooldownSecondsNUDL.TabIndex = 20;
            BedRespawnCooldownSecondsNUDL.Text = "Bed Respawn Cooldown (s)";
            //
            // BedRespawnCooldownSecondsNUD
            //
            BedRespawnCooldownSecondsNUD.BackColor = Color.FromArgb(56, 56, 56);
            BedRespawnCooldownSecondsNUD.ForeColor = Color.FromArgb(230, 230, 230);
            BedRespawnCooldownSecondsNUD.Location = new Point(190, 83);
            BedRespawnCooldownSecondsNUD.Margin = new Padding(4, 3, 4, 3);
            BedRespawnCooldownSecondsNUD.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            BedRespawnCooldownSecondsNUD.BorderStyle = BorderStyle.FixedSingle;
            BedRespawnCooldownSecondsNUD.Name = "BedRespawnCooldownSecondsNUD";
            BedRespawnCooldownSecondsNUD.Size = new Size(230, 23);
            BedRespawnCooldownSecondsNUD.TabIndex = 21;
            BedRespawnCooldownSecondsNUD.TextAlign = HorizontalAlignment.Center;
            BedRespawnCooldownSecondsNUD.ValueChanged += BedRespawnCooldownSecondsNUD_ValueChanged;
            //
            // HideCharacterWhileSelectingCBL
            //
            HideCharacterWhileSelectingCBL.AutoSize = true;
            HideCharacterWhileSelectingCBL.ForeColor = Color.FromArgb(230, 230, 230);
            HideCharacterWhileSelectingCBL.Location = new Point(11, 112);
            HideCharacterWhileSelectingCBL.Margin = new Padding(4, 0, 4, 0);
            HideCharacterWhileSelectingCBL.Name = "HideCharacterWhileSelectingCBL";
            HideCharacterWhileSelectingCBL.TabIndex = 22;
            HideCharacterWhileSelectingCBL.Text = "Hide Character While Selecting";
            //
            // HideCharacterWhileSelectingCB
            //
            HideCharacterWhileSelectingCB.AutoSize = true;
            HideCharacterWhileSelectingCB.Location = new Point(190, 112);
            HideCharacterWhileSelectingCB.Margin = new Padding(4, 3, 4, 3);
            HideCharacterWhileSelectingCB.Name = "HideCharacterWhileSelectingCB";
            HideCharacterWhileSelectingCB.Size = new Size(15, 14);
            HideCharacterWhileSelectingCB.TabIndex = 23;
            HideCharacterWhileSelectingCB.CheckedChanged += HideCharacterWhileSelectingCB_CheckedChanged;
            //
            // HoldXNUDL
            //
            HoldXNUDL.AutoSize = true;
            HoldXNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            HoldXNUDL.Location = new Point(11, 144);
            HoldXNUDL.Margin = new Padding(4, 0, 4, 0);
            HoldXNUDL.Name = "HoldXNUDL";
            HoldXNUDL.TabIndex = 24;
            HoldXNUDL.Text = "Hold Position X";
            //
            // HoldXNUD
            //
            HoldXNUD.BackColor = Color.FromArgb(56, 56, 56);
            HoldXNUD.DecimalPlaces = 3;
            HoldXNUD.ForeColor = Color.FromArgb(230, 230, 230);
            HoldXNUD.Location = new Point(190, 141);
            HoldXNUD.Margin = new Padding(4, 3, 4, 3);
            HoldXNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            HoldXNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            HoldXNUD.BorderStyle = BorderStyle.FixedSingle;
            HoldXNUD.Name = "HoldXNUD";
            HoldXNUD.Size = new Size(230, 23);
            HoldXNUD.TabIndex = 25;
            HoldXNUD.TextAlign = HorizontalAlignment.Center;
            HoldXNUD.ValueChanged += HoldXNUD_ValueChanged;
            //
            // HoldYNUDL
            //
            HoldYNUDL.AutoSize = true;
            HoldYNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            HoldYNUDL.Location = new Point(11, 173);
            HoldYNUDL.Margin = new Padding(4, 0, 4, 0);
            HoldYNUDL.Name = "HoldYNUDL";
            HoldYNUDL.TabIndex = 26;
            HoldYNUDL.Text = "Hold Position Y";
            //
            // HoldYNUD
            //
            HoldYNUD.BackColor = Color.FromArgb(56, 56, 56);
            HoldYNUD.DecimalPlaces = 3;
            HoldYNUD.ForeColor = Color.FromArgb(230, 230, 230);
            HoldYNUD.Location = new Point(190, 170);
            HoldYNUD.Margin = new Padding(4, 3, 4, 3);
            HoldYNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            HoldYNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            HoldYNUD.BorderStyle = BorderStyle.FixedSingle;
            HoldYNUD.Name = "HoldYNUD";
            HoldYNUD.Size = new Size(230, 23);
            HoldYNUD.TabIndex = 27;
            HoldYNUD.TextAlign = HorizontalAlignment.Center;
            HoldYNUD.ValueChanged += HoldYNUD_ValueChanged;
            //
            // HoldZNUDL
            //
            HoldZNUDL.AutoSize = true;
            HoldZNUDL.ForeColor = Color.FromArgb(230, 230, 230);
            HoldZNUDL.Location = new Point(11, 202);
            HoldZNUDL.Margin = new Padding(4, 0, 4, 0);
            HoldZNUDL.Name = "HoldZNUDL";
            HoldZNUDL.TabIndex = 28;
            HoldZNUDL.Text = "Hold Position Z";
            //
            // HoldZNUD
            //
            HoldZNUD.BackColor = Color.FromArgb(56, 56, 56);
            HoldZNUD.DecimalPlaces = 3;
            HoldZNUD.ForeColor = Color.FromArgb(230, 230, 230);
            HoldZNUD.Location = new Point(190, 199);
            HoldZNUD.Margin = new Padding(4, 3, 4, 3);
            HoldZNUD.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            HoldZNUD.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            HoldZNUD.BorderStyle = BorderStyle.FixedSingle;
            HoldZNUD.Name = "HoldZNUD";
            HoldZNUD.Size = new Size(230, 23);
            HoldZNUD.TabIndex = 29;
            HoldZNUD.TextAlign = HorizontalAlignment.Center;
            HoldZNUD.ValueChanged += HoldZNUD_ValueChanged;
            //
            // CapareBedSpawnGeneralControl
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            ForeColor = Color.FromArgb(230, 230, 230);
            Name = "CapareBedSpawnGeneralControl";
            Size = new Size(435, 534);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumberOfBedspawnAllowedNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)SpawnHeightOffsetNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)BedLifetimeSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)DestroyTimeSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)SpawnSelectTimeoutSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)BedRespawnCooldownSecondsNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)HoldXNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)HoldYNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)HoldZNUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Day2eEditor.DarkGroupBox groupBox1;
        private Label NumberOfBedspawnAllowedNUDL;
        private Day2eEditor.DarkNumericUpDown NumberOfBedspawnAllowedNUD;
        private Label UseRandomBedWhenMultipleCBL;
        private Day2eEditor.DarkCheckBox UseRandomBedWhenMultipleCB;
        private Label SpawnHeightOffsetNUDL;
        private Day2eEditor.DarkNumericUpDown SpawnHeightOffsetNUD;
        private Label BedLifetimeSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown BedLifetimeSecondsNUD;
        private Label RefreshLifetimeOnUseCBL;
        private Day2eEditor.DarkCheckBox RefreshLifetimeOnUseCB;
        private Label UseExpansionFlagRespawnCBL;
        private Day2eEditor.DarkCheckBox UseExpansionFlagRespawnCB;
        private Day2eEditor.DarkGroupBox groupBox2;
        private Label CanDestroyOtherBedsCBL;
        private Day2eEditor.DarkCheckBox CanDestroyOtherBedsCB;
        private Label DestroyTimeSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown DestroyTimeSecondsNUD;
        private Day2eEditor.DarkGroupBox groupBox3;
        private Label EnableSpawnSelectMenuCBL;
        private Day2eEditor.DarkCheckBox EnableSpawnSelectMenuCB;
        private Label SpawnSelectTimeoutSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown SpawnSelectTimeoutSecondsNUD;
        private Label BedRespawnCooldownSecondsNUDL;
        private Day2eEditor.DarkNumericUpDown BedRespawnCooldownSecondsNUD;
        private Label HideCharacterWhileSelectingCBL;
        private Day2eEditor.DarkCheckBox HideCharacterWhileSelectingCB;
        private Label HoldXNUDL;
        private Day2eEditor.DarkNumericUpDown HoldXNUD;
        private Label HoldYNUDL;
        private Day2eEditor.DarkNumericUpDown HoldYNUD;
        private Label HoldZNUDL;
        private Day2eEditor.DarkNumericUpDown HoldZNUD;
    }
}
