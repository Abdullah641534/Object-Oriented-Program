namespace Space_Shooter.Forms
{
    partial class GameForm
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
            this.components = new System.ComponentModel.Container();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblHealth = new System.Windows.Forms.Label();
            this.lblStage = new System.Windows.Forms.Label();
            this.picPlayer = new System.Windows.Forms.PictureBox();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.picEnemy = new System.Windows.Forms.PictureBox();
            this.picBullet = new System.Windows.Forms.PictureBox();
            this.shootTimer = new System.Windows.Forms.Timer(this.components);
            this.enemyShootTimer = new System.Windows.Forms.Timer(this.components);
            this.lblEnemyPower = new System.Windows.Forms.Label();
            this.txtPlayerName = new System.Windows.Forms.TextBox();
            this.lblHighScore = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEnemy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBullet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblScore
            // 
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.Font = new System.Drawing.Font("Arial Black", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(20, 15);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(150, 35);
            this.lblScore.TabIndex = 0;
            this.lblScore.Text = "SCORE: 0";
            this.lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHealth
            // 
            this.lblHealth.BackColor = System.Drawing.Color.Transparent;
            this.lblHealth.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHealth.ForeColor = System.Drawing.Color.Lime;
            this.lblHealth.Location = new System.Drawing.Point(350, 15);
            this.lblHealth.Name = "lblHealth";
            this.lblHealth.Size = new System.Drawing.Size(200, 35);
            this.lblHealth.TabIndex = 1;
            this.lblHealth.Text = "HEALTH: 100";
            this.lblHealth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStage
            // 
            this.lblStage.BackColor = System.Drawing.Color.Transparent;
            this.lblStage.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStage.ForeColor = System.Drawing.Color.Cyan;
            this.lblStage.Location = new System.Drawing.Point(720, 15);
            this.lblStage.Name = "lblStage";
            this.lblStage.Size = new System.Drawing.Size(150, 35);
            this.lblStage.TabIndex = 2;
            this.lblStage.Text = "STAGE: 1";
            this.lblStage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // picPlayer
            // 
            this.picPlayer.BackColor = System.Drawing.Color.Transparent;
            this.picPlayer.Image = global::Space_Shooter.Properties.Resources.Player_Ship;
            this.picPlayer.Location = new System.Drawing.Point(420, 520);
            this.picPlayer.Name = "picPlayer";
            this.picPlayer.Size = new System.Drawing.Size(60, 60);
            this.picPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlayer.TabIndex = 3;
            this.picPlayer.TabStop = false;
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // picEnemy
            // 
            this.picEnemy.BackColor = System.Drawing.Color.Transparent;
            this.picEnemy.Image = global::Space_Shooter.Properties.Resources.Enemy_Ship;
            this.picEnemy.Location = new System.Drawing.Point(420, 100);
            this.picEnemy.Name = "picEnemy";
            this.picEnemy.Size = new System.Drawing.Size(55, 55);
            this.picEnemy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEnemy.TabIndex = 4;
            this.picEnemy.TabStop = false;
            // 
            // picBullet
            // 
            this.picBullet.BackColor = System.Drawing.Color.Cyan;
            this.picBullet.Location = new System.Drawing.Point(446, 490);
            this.picBullet.Name = "picBullet";
            this.picBullet.Size = new System.Drawing.Size(8, 20);
            this.picBullet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBullet.TabIndex = 5;
            this.picBullet.TabStop = false;
            this.picBullet.Visible = false;
            // 
            // shootTimer
            // 
            this.shootTimer.Interval = 300;
            this.shootTimer.Tick += new System.EventHandler(this.shootTimer_Tick);
            // 
            // enemyShootTimer
            // 
            this.enemyShootTimer.Interval = 1200;
            this.enemyShootTimer.Tick += new System.EventHandler(this.enemyShootTimer_Tick);
            // 
            // lblEnemyPower
            // 
            this.lblEnemyPower.BackColor = System.Drawing.Color.Transparent;
            this.lblEnemyPower.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnemyPower.ForeColor = System.Drawing.Color.Red;
            this.lblEnemyPower.Location = new System.Drawing.Point(350, 50);
            this.lblEnemyPower.Name = "lblEnemyPower";
            this.lblEnemyPower.Size = new System.Drawing.Size(220, 30);
            this.lblEnemyPower.TabIndex = 6;
            this.lblEnemyPower.Text = "ENEMY POWER: 100";
            this.lblEnemyPower.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtPlayerName
            // 
            this.txtPlayerName.BackColor = System.Drawing.Color.Black;
            this.txtPlayerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlayerName.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlayerName.ForeColor = System.Drawing.Color.White;
            this.txtPlayerName.Location = new System.Drawing.Point(154, 15);
            this.txtPlayerName.Name = "txtPlayerName";
            this.txtPlayerName.Size = new System.Drawing.Size(200, 27);
            this.txtPlayerName.TabIndex = 7;
            this.txtPlayerName.Text = "Enter Player Name";
            this.txtPlayerName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblHighScore
            // 
            this.lblHighScore.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighScore.ForeColor = System.Drawing.Color.Yellow;
            this.lblHighScore.Location = new System.Drawing.Point(537, 12);
            this.lblHighScore.Name = "lblHighScore";
            this.lblHighScore.Size = new System.Drawing.Size(200, 30);
            this.lblHighScore.TabIndex = 8;
            this.lblHighScore.Text = "HIGH SCORE: 0";
            this.lblHighScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = global::Space_Shooter.Properties.Resources.Neon_Galactic_Space_Shooter_Background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(884, 611);
            this.Controls.Add(this.lblHighScore);
            this.Controls.Add(this.txtPlayerName);
            this.Controls.Add(this.lblEnemyPower);
            this.Controls.Add(this.picBullet);
            this.Controls.Add(this.picEnemy);
            this.Controls.Add(this.picPlayer);
            this.Controls.Add(this.lblStage);
            this.Controls.Add(this.lblHealth);
            this.Controls.Add(this.lblScore);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SPACE SHOOTER";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEnemy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBullet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblHealth;
        private System.Windows.Forms.Label lblStage;
        private System.Windows.Forms.PictureBox picPlayer;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.PictureBox picEnemy;
        private System.Windows.Forms.PictureBox picBullet;
        private System.Windows.Forms.Timer shootTimer;
        private System.Windows.Forms.Timer enemyShootTimer;
        private System.Windows.Forms.Label lblEnemyPower;
        private System.Windows.Forms.TextBox txtPlayerName;
        private System.Windows.Forms.Label lblHighScore;
    }
}