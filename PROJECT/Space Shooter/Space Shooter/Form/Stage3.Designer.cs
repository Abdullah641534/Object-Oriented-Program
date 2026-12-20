namespace Space_Shooter
{
    partial class Stage3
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
            this.lblStage = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblPlayerHealth = new System.Windows.Forms.Label();
            this.lblPlayerName = new System.Windows.Forms.Label();
            this.lblEnemyHealth = new System.Windows.Forms.Label();
            this.picPlayer = new System.Windows.Forms.PictureBox();
            this.picBoss = new System.Windows.Forms.PictureBox();
            this.picHealthBoost = new System.Windows.Forms.PictureBox();
            this.btnVictory = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblDefeat = new System.Windows.Forms.Button();
            this.picExplosionBoss = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoss)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHealthBoost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picExplosionBoss)).BeginInit();
            this.SuspendLayout();
            // 
            // lblStage
            // 
            this.lblStage.AutoSize = true;
            this.lblStage.BackColor = System.Drawing.Color.Transparent;
            this.lblStage.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStage.ForeColor = System.Drawing.Color.Yellow;
            this.lblStage.Location = new System.Drawing.Point(420, 20);
            this.lblStage.Name = "lblStage";
            this.lblStage.Size = new System.Drawing.Size(98, 24);
            this.lblStage.TabIndex = 0;
            this.lblStage.Text = "STAGE 3";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(30, 25);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(86, 19);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "SCORE: 0";
            // 
            // lblPlayerHealth
            // 
            this.lblPlayerHealth.AutoSize = true;
            this.lblPlayerHealth.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayerHealth.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayerHealth.ForeColor = System.Drawing.Color.Lime;
            this.lblPlayerHealth.Location = new System.Drawing.Point(30, 65);
            this.lblPlayerHealth.Name = "lblPlayerHealth";
            this.lblPlayerHealth.Size = new System.Drawing.Size(161, 18);
            this.lblPlayerHealth.TabIndex = 2;
            this.lblPlayerHealth.Text = "PLAYER HEALTH: 100";
            // 
            // lblPlayerName
            // 
            this.lblPlayerName.AutoSize = true;
            this.lblPlayerName.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayerName.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayerName.ForeColor = System.Drawing.Color.White;
            this.lblPlayerName.Location = new System.Drawing.Point(400, 65);
            this.lblPlayerName.Name = "lblPlayerName";
            this.lblPlayerName.Size = new System.Drawing.Size(114, 18);
            this.lblPlayerName.TabIndex = 3;
            this.lblPlayerName.Text = "PLAYER: Name";
            // 
            // lblEnemyHealth
            // 
            this.lblEnemyHealth.AutoSize = true;
            this.lblEnemyHealth.BackColor = System.Drawing.Color.Transparent;
            this.lblEnemyHealth.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnemyHealth.ForeColor = System.Drawing.Color.Red;
            this.lblEnemyHealth.Location = new System.Drawing.Point(750, 65);
            this.lblEnemyHealth.Name = "lblEnemyHealth";
            this.lblEnemyHealth.Size = new System.Drawing.Size(154, 18);
            this.lblEnemyHealth.TabIndex = 4;
            this.lblEnemyHealth.Text = "BOSS HEALTH: 1000";
            // 
            // picPlayer
            // 
            this.picPlayer.BackColor = System.Drawing.Color.Transparent;
            this.picPlayer.Image = global::Space_Shooter.Properties.Resources.Last_Player;
            this.picPlayer.Location = new System.Drawing.Point(450, 500);
            this.picPlayer.Name = "picPlayer";
            this.picPlayer.Size = new System.Drawing.Size(100, 100);
            this.picPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlayer.TabIndex = 5;
            this.picPlayer.TabStop = false;
            // 
            // picBoss
            // 
            this.picBoss.BackColor = System.Drawing.Color.Transparent;
            this.picBoss.Image = global::Space_Shooter.Properties.Resources.Last_Enemy;
            this.picBoss.Location = new System.Drawing.Point(400, 120);
            this.picBoss.Name = "picBoss";
            this.picBoss.Size = new System.Drawing.Size(180, 130);
            this.picBoss.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBoss.TabIndex = 6;
            this.picBoss.TabStop = false;
            // 
            // picHealthBoost
            // 
            this.picHealthBoost.BackColor = System.Drawing.Color.Transparent;
            this.picHealthBoost.Image = global::Space_Shooter.Properties.Resources.Gemini_Generated_Image_48156d0bd3168ab4;
            this.picHealthBoost.Location = new System.Drawing.Point(470, 300);
            this.picHealthBoost.Name = "picHealthBoost";
            this.picHealthBoost.Size = new System.Drawing.Size(40, 40);
            this.picHealthBoost.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHealthBoost.TabIndex = 7;
            this.picHealthBoost.TabStop = false;
            this.picHealthBoost.Visible = false;
            // 
            // btnVictory
            // 
            this.btnVictory.BackColor = System.Drawing.Color.DarkBlue;
            this.btnVictory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVictory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVictory.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVictory.ForeColor = System.Drawing.Color.Cyan;
            this.btnVictory.Location = new System.Drawing.Point(375, 350);
            this.btnVictory.Name = "btnVictory";
            this.btnVictory.Size = new System.Drawing.Size(250, 45);
            this.btnVictory.TabIndex = 8;
            this.btnVictory.Text = "VICTORY!";
            this.btnVictory.UseVisualStyleBackColor = false;
            this.btnVictory.Visible = false;
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.DarkGreen;
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.Location = new System.Drawing.Point(375, 420);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(250, 45);
            this.btnRestart.TabIndex = 9;
            this.btnRestart.Text = "RESTART";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Visible = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.DarkRed;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(375, 490);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(250, 45);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "BACK TO MENU";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Visible = false;
            // 
            // lblDefeat
            // 
            this.lblDefeat.BackColor = System.Drawing.Color.Transparent;
            this.lblDefeat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDefeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDefeat.Font = new System.Drawing.Font("Arial", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDefeat.ForeColor = System.Drawing.Color.Red;
            this.lblDefeat.Location = new System.Drawing.Point(342, 244);
            this.lblDefeat.Name = "lblDefeat";
            this.lblDefeat.Size = new System.Drawing.Size(300, 70);
            this.lblDefeat.TabIndex = 11;
            this.lblDefeat.Text = "DEFEAT!";
            this.lblDefeat.UseVisualStyleBackColor = false;
            this.lblDefeat.Visible = false;
            // 
            // picExplosionBoss
            // 
            this.picExplosionBoss.BackColor = System.Drawing.Color.Transparent;
            this.picExplosionBoss.Image = global::Space_Shooter.Properties.Resources.LastBlast;
            this.picExplosionBoss.Location = new System.Drawing.Point(400, 120);
            this.picExplosionBoss.Name = "picExplosionBoss";
            this.picExplosionBoss.Size = new System.Drawing.Size(180, 130);
            this.picExplosionBoss.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picExplosionBoss.TabIndex = 22;
            this.picExplosionBoss.TabStop = false;
            this.picExplosionBoss.Visible = false;
            // 
            // Stage3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = global::Space_Shooter.Properties.Resources.LastBack;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.picExplosionBoss);
            this.Controls.Add(this.lblDefeat);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.btnVictory);
            this.Controls.Add(this.picHealthBoost);
            this.Controls.Add(this.picBoss);
            this.Controls.Add(this.picPlayer);
            this.Controls.Add(this.lblEnemyHealth);
            this.Controls.Add(this.lblPlayerName);
            this.Controls.Add(this.lblPlayerHealth);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblStage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Stage3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SPACE SHOOTER - STAGE 3";
            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBoss)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHealthBoost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picExplosionBoss)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStage;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblPlayerHealth;
        private System.Windows.Forms.Label lblPlayerName;
        private System.Windows.Forms.Label lblEnemyHealth;
        private System.Windows.Forms.PictureBox picPlayer;
        private System.Windows.Forms.PictureBox picBoss;
        private System.Windows.Forms.PictureBox picHealthBoost;
        private System.Windows.Forms.Button btnVictory;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button lblDefeat;
        private System.Windows.Forms.PictureBox picExplosionBoss;
    }
}