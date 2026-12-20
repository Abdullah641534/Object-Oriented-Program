
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Space_Shooter
{
    public partial class Stage1 : Form
    {
        Timer healthBoostTimer = new Timer();
        Timer enemyMovementTimer = new Timer();
        Timer bulletTimer = new Timer();
        Timer enemyBulletTimer = new Timer();
        Timer enemyShipTimer = new Timer();

        // Explosion timer
        Timer explosionTimer = new Timer();
        int explosionTicks = 0;

        int enemy1Direction = 1;
        int enemy2Direction = -1;
        int enemySpeed = 5;
        int maxPlayerBullets = 5;

        Dictionary<PictureBox, PointF> enemyBulletDirections =
            new Dictionary<PictureBox, PointF>();

        List<PictureBox> playerBullets = new List<PictureBox>();
        List<PictureBox> enemyBullets = new List<PictureBox>();

        int enemy1Health = 100;
        int enemy2Health = 100;
        int playerHealth = 100;

        int score = 0;
        int healthBoosts = 3;

        bool gameOver = false;
        bool scoreSaved = false;

        public string PlayerName;

        public Stage1(string name)
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            PlayerName = name;

            btnNextStage.Visible = false;
            btnRestart.Visible = false;
            btnBack.Visible = false;

            // Explosion initially hidden
            picExplosion1.Visible = false;
            picExplosion2.Visible = false;

            btnNextStage.Click += btnNextStage_Click;
            btnRestart.Click += btnRestart_Click;
            btnBack.Click += btnBack_Click;

            lblPlayerName.Text = "PLAYER: " + PlayerName;

            this.KeyPreview = true;
            this.KeyDown += Stage1_KeyDown;

            lblEnemyHealth.Text = "ENEMY HEALTH: 200";
            lblPlayerHealth.Text = "PLAYER HEALTH: 100";

            // Bullet Timer
            bulletTimer.Interval = 20;
            bulletTimer.Tick += BulletTimer_Tick;
            bulletTimer.Start();

            // Enemy Bullet Timer
            enemyBulletTimer.Interval = 5000;
            enemyBulletTimer.Tick += EnemyBulletTimer_Tick;
            enemyBulletTimer.Start();

            // Enemy Movement Timer
            enemyMovementTimer.Interval = 20;
            enemyMovementTimer.Tick += EnemyMovementTimer_Tick;
            enemyMovementTimer.Start();

            // Enemy Ship Timer
            enemyShipTimer.Interval = 30;
            enemyShipTimer.Tick += EnemyShipTimer_Tick;
            enemyShipTimer.Start();

            // Health Boost Timer
            healthBoostTimer.Interval = 10000;
            healthBoostTimer.Tick += HealthBoostTimer_Tick;
            healthBoostTimer.Start();

            // Explosion Timer
            explosionTimer.Interval = 100;
            explosionTimer.Tick += ExplosionTimer_Tick;
        }

        // PLAYER MOVEMENT
        private void Stage1_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver)
                return;

            int speed = 15;

            if (e.KeyCode == Keys.Left && picPlayer.Left > 0)
                picPlayer.Left -= speed;

            if (e.KeyCode == Keys.Right &&
                picPlayer.Right < this.ClientSize.Width)
                picPlayer.Left += speed;

            if (e.KeyCode == Keys.Up && picPlayer.Top > 100)
                picPlayer.Top -= speed;

            if (e.KeyCode == Keys.Down &&
                picPlayer.Bottom < this.ClientSize.Height)
                picPlayer.Top += speed;

            if (e.KeyCode == Keys.Space)
                FireBullet();
        }

        // PLAYER LASER
        private void FireBullet()
        {
            if (playerBullets.Count >= maxPlayerBullets)
                return;

            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(8, 8);
            bullet.Image = Properties.Resources.laser_bullet_reference;
            bullet.SizeMode = PictureBoxSizeMode.Zoom;
            bullet.BackColor = Color.Transparent;

            bullet.Location = new Point(
                picPlayer.Left + (picPlayer.Width / 2) - 6,
                picPlayer.Top - 30
            );

            this.Controls.Add(bullet);
            bullet.BringToFront();

            playerBullets.Add(bullet);
        }

        // PLAYER BULLET MOVEMENT AND COLLISION
        private void BulletTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = playerBullets[i];

                bullet.Top -= 20;

                if (bullet.Bottom < 0)
                {
                    this.Controls.Remove(bullet);
                    playerBullets.RemoveAt(i);
                    bullet.Dispose();
                    continue;
                }

                // ENEMY 1 COLLISION
                if (picEnemy1.Visible &&
                    bullet.Bounds.IntersectsWith(picEnemy1.Bounds))
                {
                    enemy1Health -= 20;
                    score += 10;

                    this.Controls.Remove(bullet);
                    playerBullets.RemoveAt(i);
                    bullet.Dispose();

                    if (enemy1Health <= 0)
                    {
                        enemy1Health = 0;

                        // ENEMY 1 EXPLOSION
                        ShowExplosion(picEnemy1, picExplosion1);

                        picEnemy1.Visible = false;
                    }

                    UpdateEnemyHealth();
                    continue;
                }

                // ENEMY 2 COLLISION
                if (picEnemy2.Visible &&
                    bullet.Bounds.IntersectsWith(picEnemy2.Bounds))
                {
                    enemy2Health -= 20;
                    score += 10;

                    this.Controls.Remove(bullet);
                    playerBullets.RemoveAt(i);
                    bullet.Dispose();

                    if (enemy2Health <= 0)
                    {
                        enemy2Health = 0;

                        // ENEMY 2 EXPLOSION
                        ShowExplosion(picEnemy2, picExplosion2);

                        picEnemy2.Visible = false;
                    }

                    UpdateEnemyHealth();
                }
            }
        }

        // SHOW EXPLOSION + SOUND
        private void ShowExplosion(PictureBox enemy, PictureBox explosion)
        {
            // PLAY EXPLOSION SOUND
            SoundManager.PlayExplosion();

            explosion.Location = enemy.Location;
            explosion.Size = enemy.Size;

            explosion.Image = Properties.Resources.Blast;
            explosion.SizeMode = PictureBoxSizeMode.Zoom;

            explosion.Visible = true;
            explosion.BringToFront();

            // Reset explosion timer
            explosionTicks = 0;

            explosionTimer.Stop();
            explosionTimer.Start();
        }

        // HIDE EXPLOSION AFTER TIME
        private void ExplosionTimer_Tick(object sender, EventArgs e)
        {
            explosionTicks++;

            if (explosionTicks >= 7)
            {
                picExplosion1.Visible = false;
                picExplosion2.Visible = false;

                explosionTimer.Stop();
                explosionTicks = 0;
            }
        }

        // UPDATE ENEMY HEALTH
        private void UpdateEnemyHealth()
        {
            int totalHealth = enemy1Health + enemy2Health;

            lblEnemyHealth.Text = "ENEMY HEALTH: " + totalHealth;

            if (enemy1Health <= 0 && enemy2Health <= 0)
            {
                StopGameTimers();

                btnNextStage.Visible = true;
                btnNextStage.BringToFront();
            }
        }

        // CREATE ENEMY BULLET
        private void EnemyFireBullet(PictureBox enemy)
        {
            if (enemyBullets.Count >= 10 || !enemy.Visible || gameOver)
                return;

            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(12, 25);
            bullet.Image = Properties.Resources.laser_bullet_reference;
            bullet.SizeMode = PictureBoxSizeMode.Zoom;
            bullet.BackColor = Color.Transparent;

            bullet.Location = new Point(
                enemy.Left + enemy.Width / 2 - 6,
                enemy.Top + enemy.Height / 2
            );

            float playerX = picPlayer.Left + picPlayer.Width / 2;
            float playerY = picPlayer.Top + picPlayer.Height / 2;

            float enemyX = enemy.Left + enemy.Width / 2;
            float enemyY = enemy.Top + enemy.Height / 2;

            float dx = playerX - enemyX;
            float dy = playerY - enemyY;

            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance == 0)
                return;

            float speed = 10;

            PointF direction = new PointF(
                dx / distance * speed,
                dy / distance * speed
            );

            this.Controls.Add(bullet);
            bullet.BringToFront();

            enemyBullets.Add(bullet);
            enemyBulletDirections.Add(bullet, direction);
        }

        // ENEMY FIRE
        private void EnemyBulletTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            EnemyFireBullet(picEnemy1);
            EnemyFireBullet(picEnemy2);
        }

        // ENEMY BULLET MOVEMENT
        private void EnemyMovementTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = enemyBullets[i];

                PointF direction = enemyBulletDirections[bullet];

                bullet.Left += (int)Math.Round(direction.X);
                bullet.Top += (int)Math.Round(direction.Y);

                // PLAYER COLLISION
                if (bullet.Bounds.IntersectsWith(picPlayer.Bounds))
                {
                    playerHealth -= 10;

                    this.Controls.Remove(bullet);
                    enemyBullets.RemoveAt(i);
                    enemyBulletDirections.Remove(bullet);
                    bullet.Dispose();

                    if (playerHealth <= 0)
                    {
                        playerHealth = 0;

                        lblPlayerHealth.Text = "PLAYER HEALTH: 0";

                        GameOver();
                        return;
                    }

                    lblPlayerHealth.Text =
                        "PLAYER HEALTH: " + playerHealth;

                    continue;
                }

                // DELETE BULLET OUTSIDE SCREEN
                if (bullet.Right < 0 ||
                    bullet.Left > this.ClientSize.Width ||
                    bullet.Bottom < 0 ||
                    bullet.Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(bullet);
                    enemyBullets.RemoveAt(i);
                    enemyBulletDirections.Remove(bullet);
                    bullet.Dispose();
                }
            }

            // HEALTH BOOST COLLECTION
            if (picHealthBoost.Visible &&
                picPlayer.Bounds.IntersectsWith(picHealthBoost.Bounds))
            {
                playerHealth += 20;

                if (playerHealth > 100)
                    playerHealth = 100;

                healthBoosts--;

                lblPlayerHealth.Text =
                    "PLAYER HEALTH: " + playerHealth;

                picHealthBoost.Visible = false;

                if (healthBoosts <= 0)
                    healthBoostTimer.Stop();
            }
        }

        // ENEMY MOVEMENT
        private void EnemyShipTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            if (picEnemy1.Visible)
            {
                picEnemy1.Left += enemySpeed * enemy1Direction;

                if (picEnemy1.Left <= 0)
                    enemy1Direction = 1;

                if (picEnemy1.Right >= this.ClientSize.Width)
                    enemy1Direction = -1;
            }

            if (picEnemy2.Visible)
            {
                picEnemy2.Left += enemySpeed * enemy2Direction;

                if (picEnemy2.Left <= 0)
                    enemy2Direction = 1;

                if (picEnemy2.Right >= this.ClientSize.Width)
                    enemy2Direction = -1;
            }
        }

        // HEALTH BOOST TIMER
        private void HealthBoostTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            if (healthBoosts > 0)
            {
                Random random = new Random();

                picHealthBoost.Location = new Point(
                    random.Next(50, this.ClientSize.Width - 90),
                    random.Next(150, this.ClientSize.Height - 150)
                );

                picHealthBoost.Visible = true;
                picHealthBoost.BringToFront();

                healthBoostTimer.Stop();
            }
        }

        // SAVE PLAYER SCORE
        private void SavePlayerScore()
        {
            if (scoreSaved)
                return;

            scoreSaved = true;

            string oldScores =
                Properties.Settings.Default.AllScores;

            Properties.Settings.Default.AllScores =
                oldScores +
                "PLAYER: " + PlayerName +
                " | STAGE 1 SCORE: " + score +
                Environment.NewLine;

            if (score > Properties.Settings.Default.HighScore)
            {
                Properties.Settings.Default.HighScore = score;

                Properties.Settings.Default.HighScorePlayer = PlayerName;
            }

            Properties.Settings.Default.Save();
        }

        // GAME OVER
        private void GameOver()
        {
            if (gameOver)
                return;

            gameOver = true;

            StopGameTimers();

            SavePlayerScore();

            btnNextStage.Visible = false;
            btnRestart.Visible = true;
            btnBack.Visible = true;

            btnRestart.BringToFront();
            btnBack.BringToFront();
        }

        // STOP ALL TIMERS
        private void StopGameTimers()
        {
            bulletTimer.Stop();
            enemyBulletTimer.Stop();
            enemyMovementTimer.Stop();
            enemyShipTimer.Stop();
            healthBoostTimer.Stop();
        }

        // FORM CLOSE
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopGameTimers();

            explosionTimer.Stop();
            explosionTimer.Dispose();

            bulletTimer.Dispose();
            enemyBulletTimer.Dispose();
            enemyMovementTimer.Dispose();
            enemyShipTimer.Dispose();
            healthBoostTimer.Dispose();

            base.OnFormClosed(e);
        }

        // RESTART
        private void btnRestart_Click(object sender, EventArgs e)
        {
            Stage1 newGame = new Stage1(PlayerName);
            newGame.Show();
            this.Close();
        }

        // NEXT STAGE
        private void btnNextStage_Click(object sender, EventArgs e)
        {
            Stage2 next = new Stage2(PlayerName);
            next.Show();
            this.Close();
        }

        // BACK TO MENU
        private void btnBack_Click(object sender, EventArgs e)
        {
            frmMainMenu menu = new frmMainMenu();
            menu.Show();
            this.Close();
        }
    }
}
