namespace FanstasyCharacterCreator2
{
    partial class FantasyCharacterCreator2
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCharacterName = new System.Windows.Forms.Label();
            this.lblCharacterClass = new System.Windows.Forms.Label();
            this.lblCharacterLevel = new System.Windows.Forms.Label();
            this.btnGenerateStats = new System.Windows.Forms.Button();
            this.btnDescribeCharacter = new System.Windows.Forms.Button();
            this.cmbRace = new System.Windows.Forms.ComboBox();
            this.picCharacter = new System.Windows.Forms.PictureBox();
            this.numLevel = new System.Windows.Forms.NumericUpDown();
            this.txtCharacterName = new System.Windows.Forms.TextBox();
            this.lblCharacterRace = new System.Windows.Forms.Label();
            this.txtCharacterClass = new System.Windows.Forms.TextBox();
            this.lblCharacterInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picCharacter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLevel)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCharacterName
            // 
            this.lblCharacterName.AutoSize = true;
            this.lblCharacterName.Location = new System.Drawing.Point(255, 31);
            this.lblCharacterName.Name = "lblCharacterName";
            this.lblCharacterName.Size = new System.Drawing.Size(47, 16);
            this.lblCharacterName.TabIndex = 0;
            this.lblCharacterName.Text = "Name:";
            // 
            // lblCharacterClass
            // 
            this.lblCharacterClass.AutoSize = true;
            this.lblCharacterClass.Location = new System.Drawing.Point(258, 66);
            this.lblCharacterClass.Name = "lblCharacterClass";
            this.lblCharacterClass.Size = new System.Drawing.Size(44, 16);
            this.lblCharacterClass.TabIndex = 1;
            this.lblCharacterClass.Text = "Class:";
            // 
            // lblCharacterLevel
            // 
            this.lblCharacterLevel.AutoSize = true;
            this.lblCharacterLevel.Location = new System.Drawing.Point(194, 149);
            this.lblCharacterLevel.Name = "lblCharacterLevel";
            this.lblCharacterLevel.Size = new System.Drawing.Size(104, 16);
            this.lblCharacterLevel.TabIndex = 2;
            this.lblCharacterLevel.Text = "Character Level:";
            // 
            // btnGenerateStats
            // 
            this.btnGenerateStats.Location = new System.Drawing.Point(261, 215);
            this.btnGenerateStats.Name = "btnGenerateStats";
            this.btnGenerateStats.Size = new System.Drawing.Size(91, 53);
            this.btnGenerateStats.TabIndex = 3;
            this.btnGenerateStats.Text = "Generate Stats";
            this.btnGenerateStats.UseVisualStyleBackColor = true;
            this.btnGenerateStats.Click += new System.EventHandler(this.btnGenerateStats_Click);
            // 
            // btnDescribeCharacter
            // 
            this.btnDescribeCharacter.Location = new System.Drawing.Point(372, 215);
            this.btnDescribeCharacter.Name = "btnDescribeCharacter";
            this.btnDescribeCharacter.Size = new System.Drawing.Size(95, 53);
            this.btnDescribeCharacter.TabIndex = 4;
            this.btnDescribeCharacter.Text = "Character Description:";
            this.btnDescribeCharacter.UseVisualStyleBackColor = true;
            this.btnDescribeCharacter.Click += new System.EventHandler(this.btnDescribeCharacter_Click);
            // 
            // cmbRace
            // 
            this.cmbRace.FormattingEnabled = true;
            this.cmbRace.Items.AddRange(new object[] {
            "Human",
            "Dwarf",
            "Elf",
            "Undead",
            "Beast Folk"});
            this.cmbRace.Location = new System.Drawing.Point(336, 103);
            this.cmbRace.Name = "cmbRace";
            this.cmbRace.Size = new System.Drawing.Size(121, 24);
            this.cmbRace.TabIndex = 5;
            // 
            // picCharacter
            // 
            this.picCharacter.Location = new System.Drawing.Point(502, 162);
            this.picCharacter.Name = "picCharacter";
            this.picCharacter.Size = new System.Drawing.Size(178, 221);
            this.picCharacter.TabIndex = 6;
            this.picCharacter.TabStop = false;
            // 
            // numLevel
            // 
            this.numLevel.Location = new System.Drawing.Point(336, 149);
            this.numLevel.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numLevel.Name = "numLevel";
            this.numLevel.Size = new System.Drawing.Size(120, 22);
            this.numLevel.TabIndex = 7;
            // 
            // txtCharacterName
            // 
            this.txtCharacterName.Location = new System.Drawing.Point(336, 24);
            this.txtCharacterName.Name = "txtCharacterName";
            this.txtCharacterName.Size = new System.Drawing.Size(100, 22);
            this.txtCharacterName.TabIndex = 8;
            // 
            // lblCharacterRace
            // 
            this.lblCharacterRace.AutoSize = true;
            this.lblCharacterRace.Location = new System.Drawing.Point(258, 110);
            this.lblCharacterRace.Name = "lblCharacterRace";
            this.lblCharacterRace.Size = new System.Drawing.Size(43, 16);
            this.lblCharacterRace.TabIndex = 9;
            this.lblCharacterRace.Text = "Race:";
            // 
            // txtCharacterClass
            // 
            this.txtCharacterClass.Location = new System.Drawing.Point(336, 59);
            this.txtCharacterClass.Name = "txtCharacterClass";
            this.txtCharacterClass.Size = new System.Drawing.Size(100, 22);
            this.txtCharacterClass.TabIndex = 10;
            // 
            // lblCharacterInfo
            // 
            this.lblCharacterInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblCharacterInfo.Location = new System.Drawing.Point(233, 287);
            this.lblCharacterInfo.Name = "lblCharacterInfo";
            this.lblCharacterInfo.Size = new System.Drawing.Size(212, 117);
            this.lblCharacterInfo.TabIndex = 12;
            this.lblCharacterInfo.Text = "Character Info:";
            // 
            // FantasyCharacterCreator2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblCharacterInfo);
            this.Controls.Add(this.txtCharacterClass);
            this.Controls.Add(this.lblCharacterRace);
            this.Controls.Add(this.txtCharacterName);
            this.Controls.Add(this.numLevel);
            this.Controls.Add(this.picCharacter);
            this.Controls.Add(this.cmbRace);
            this.Controls.Add(this.btnDescribeCharacter);
            this.Controls.Add(this.btnGenerateStats);
            this.Controls.Add(this.lblCharacterLevel);
            this.Controls.Add(this.lblCharacterClass);
            this.Controls.Add(this.lblCharacterName);
            this.Name = "FantasyCharacterCreator2";
            this.Text = "FantasyCharacterCreator2";
            this.Click += new System.EventHandler(this.btnGenerateStats_Click);
            ((System.ComponentModel.ISupportInitialize)(this.picCharacter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLevel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCharacterName;
        private System.Windows.Forms.Label lblCharacterClass;
        private System.Windows.Forms.Label lblCharacterLevel;
        private System.Windows.Forms.Button btnGenerateStats;
        private System.Windows.Forms.Button btnDescribeCharacter;
        private System.Windows.Forms.ComboBox cmbRace;
        private System.Windows.Forms.PictureBox picCharacter;
        private System.Windows.Forms.NumericUpDown numLevel;
        private System.Windows.Forms.TextBox txtCharacterName;
        private System.Windows.Forms.Label lblCharacterRace;
        private System.Windows.Forms.TextBox txtCharacterClass;
        private System.Windows.Forms.Label lblCharacterInfo;
    }
}

