namespace Snake.Forms
{
    partial class Params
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Params));
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.numSpeed = new System.Windows.Forms.NumericUpDown();
            this.numAcceleration = new System.Windows.Forms.NumericUpDown();
            this.numGridSize = new System.Windows.Forms.NumericUpDown();
            this.button2 = new System.Windows.Forms.Button();
            this.chkWallsKill = new System.Windows.Forms.CheckBox();
            this.numMusicVolume = new System.Windows.Forms.NumericUpDown();
            this.numSfxVolume = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAcceleration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGridSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMusicVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSfxVolume)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::Snake.Properties.Resources.images__3__Photoroom;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(358, 530);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 87);
            this.button1.TabIndex = 0;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 34);
            this.label1.TabIndex = 1;
            this.label1.Text = "Скорость";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(341, 34);
            this.label2.TabIndex = 2;
            this.label2.Text = "Коэффициент ускорения:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(12, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(191, 34);
            this.label3.TabIndex = 3;
            this.label3.Text = "Размер сетки";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(12, 191);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(261, 34);
            this.label4.TabIndex = 4;
            this.label4.Text = "Границы убивают?";
            // 
            // numSpeed
            // 
            this.numSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.numSpeed.ForeColor = System.Drawing.Color.White;
            this.numSpeed.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numSpeed.Location = new System.Drawing.Point(394, 23);
            this.numSpeed.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numSpeed.Minimum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.numSpeed.Name = "numSpeed";
            this.numSpeed.Size = new System.Drawing.Size(147, 38);
            this.numSpeed.TabIndex = 5;
            this.numSpeed.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // numAcceleration
            // 
            this.numAcceleration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.numAcceleration.DecimalPlaces = 2;
            this.numAcceleration.ForeColor = System.Drawing.Color.White;
            this.numAcceleration.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numAcceleration.Location = new System.Drawing.Point(394, 77);
            this.numAcceleration.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            131072});
            this.numAcceleration.Minimum = new decimal(new int[] {
            80,
            0,
            0,
            131072});
            this.numAcceleration.Name = "numAcceleration";
            this.numAcceleration.Size = new System.Drawing.Size(147, 38);
            this.numAcceleration.TabIndex = 5;
            this.numAcceleration.Value = new decimal(new int[] {
            96,
            0,
            0,
            131072});
            // 
            // numGridSize
            // 
            this.numGridSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.numGridSize.ForeColor = System.Drawing.Color.White;
            this.numGridSize.Location = new System.Drawing.Point(394, 131);
            this.numGridSize.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.numGridSize.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numGridSize.Name = "numGridSize";
            this.numGridSize.Size = new System.Drawing.Size(147, 38);
            this.numGridSize.TabIndex = 5;
            this.numGridSize.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.BackgroundImage = global::Snake.Properties.Resources.images__3__Photoroom;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(465, 540);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 87);
            this.button2.TabIndex = 6;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // chkWallsKill
            // 
            this.chkWallsKill.AutoSize = true;
            this.chkWallsKill.BackColor = System.Drawing.Color.Transparent;
            this.chkWallsKill.Checked = true;
            this.chkWallsKill.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWallsKill.Location = new System.Drawing.Point(526, 202);
            this.chkWallsKill.Name = "chkWallsKill";
            this.chkWallsKill.Size = new System.Drawing.Size(15, 14);
            this.chkWallsKill.TabIndex = 7;
            this.chkWallsKill.UseVisualStyleBackColor = false;
            // 
            // numMusicVolume
            // 
            this.numMusicVolume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.numMusicVolume.ForeColor = System.Drawing.Color.White;
            this.numMusicVolume.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numMusicVolume.Location = new System.Drawing.Point(394, 260);
            this.numMusicVolume.Name = "numMusicVolume";
            this.numMusicVolume.Size = new System.Drawing.Size(147, 38);
            this.numMusicVolume.TabIndex = 5;
            this.numMusicVolume.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // numSfxVolume
            // 
            this.numSfxVolume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.numSfxVolume.ForeColor = System.Drawing.Color.White;
            this.numSfxVolume.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numSfxVolume.Location = new System.Drawing.Point(394, 318);
            this.numSfxVolume.Name = "numSfxVolume";
            this.numSfxVolume.Size = new System.Drawing.Size(147, 38);
            this.numSfxVolume.TabIndex = 5;
            this.numSfxVolume.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(12, 264);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(254, 34);
            this.label5.TabIndex = 4;
            this.label5.Text = "Громкость музыки";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(12, 322);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(279, 34);
            this.label6.TabIndex = 4;
            this.label6.Text = "Громкость эффектов";
            // 
            // Params
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 34F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(138)))), ((int)(((byte)(15)))));
            this.BackgroundImage = global::Snake.Properties.Resources.fon;
            this.ClientSize = new System.Drawing.Size(553, 654);
            this.Controls.Add(this.chkWallsKill);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.numSfxVolume);
            this.Controls.Add(this.numMusicVolume);
            this.Controls.Add(this.numGridSize);
            this.Controls.Add(this.numAcceleration);
            this.Controls.Add(this.numSpeed);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Font = new System.Drawing.Font("Franklin Gothic Medium", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(8);
            this.MaximizeBox = false;
            this.Name = "Params";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Параметры";
            this.Load += new System.EventHandler(this.Params_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAcceleration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGridSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMusicVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSfxVolume)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numSpeed;
        private System.Windows.Forms.NumericUpDown numAcceleration;
        private System.Windows.Forms.NumericUpDown numGridSize;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.CheckBox chkWallsKill;
        private System.Windows.Forms.NumericUpDown numMusicVolume;
        private System.Windows.Forms.NumericUpDown numSfxVolume;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}