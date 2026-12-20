
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Space_Shooter
{
    public partial class Stage3 : Form
    {
        public string PlayerName;
        public int highestScore = 0;

        // Player
        int playerHealth = 100;
        int playerSpeed = 15;
        int score = 0;

        // Boss
        int bossHealth = 1000;
        int bossSpeed = 6;
        int bossDirection = 1;

        // Bullets
        List<PictureBox> playerBullets = new List<PictureBox>();
        List<PictureBox> enemyBullets = new List<PictureBox>();

        Dictionary<PictureBox, PointF> enemyBulletDirections =
            new Dictionary<PictureBox, PointF>();

        int bulletSpeed = 20;

        // Health Boost
        int healthBoosts = 3;
        Random random = new Random();

        // Game Status
        bool gameOver = false;
        bool stageCompleted = false;

        // Timers
        Timer bulletTimer = new Timer();
        Timer bossMovementTimer = new Timer();
        Timer bossBulletTimer = new Timer();
        Timer healthBoostTimer = new Timer();

        // Explosion Timer
        Timer explosionTimer = new Timer();
        int explosionTicks = 0;

        // CONSTRUCTOR
        public Stage3(string name)
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            PlayerName = name;

            lblDefeat.Visible = false;

            // Explosion
            picExplosionBoss.Visible = false;

            explosionTimer.Interval = 100;
            explosionTimer.Tick += ExplosionTimer_Tick;

            // Labels
            lblPlayerName.Text = "PLAYER: " + PlayerName;
            lblStage.Text = "STAGE 3";
            lblScore.Text = "SCORE: 0";
            lblPlayerHealth.Text = "PLAYER HEALTH: 100";
            lblEnemyHealth.Text = "BOSS HEALTH: 1000";

            // Buttons
            btnVictory.Visible = false;
            btnRestart.Visible = false;
            btnBack.Visible = false;

            btnVictory.Click -= btnVictory_Click;
            btnVictory.Click += btnVictory_Click;

            btnRestart.Click -= btnRestart_Click;
            btnRestart.Click += btnRestart_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            // Keyboard
            this.KeyPreview = true;
            this.KeyDown += Stage3_KeyDown;

            // Player Bullet Timer
            bulletTimer.Interval = 30;
            bulletTimer.Tick += BulletTimer_Tick;

            // Boss Movement Timer
            bossMovementTimer.Interval = 40;
            bossMovementTimer.Tick += BossMovementTimer_Tick;

            // Boss Bullet Timer
            bossBulletTimer.Interval = 2000;
            bossBulletTimer.Tick += BossBulletTimer_Tick;

            // Health Boost Timer
            healthBoostTimer.Interval = 12000;
            healthBoostTimer.Tick += HealthBoostTimer_Tick;

            // Start Timers
            bulletTimer.Start();
            bossMovementTimer.Start();
            bossBulletTimer.Start();
            healthBoostTimer.Start();
        }

        // PLAYER MOVEMENT
        private void Stage3_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            if (e.KeyCode == Keys.Left && picPlayer.Left > 0)
                picPlayer.Left -= playerSpeed;

            if (e.KeyCode == Keys.Right &&
                picPlayer.Right < this.ClientSize.Width)
                picPlayer.Left += playerSpeed;

            if (e.KeyCode == Keys.Up && picPlayer.Top > 0)
                picPlayer.Top -= playerSpeed;

            if (e.KeyCode == Keys.Down &&
                picPlayer.Bottom < this.ClientSize.Height)
                picPlayer.Top += playerSpeed;

            if (e.KeyCode == Keys.Space)
                FireBullet();
        }

        // PLAYER FIRE
        private void FireBullet()
        {
            if (playerBullets.Count >= 3)
                return;

            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(12, 25);
            bullet.Image = Properties.Resources.laser_bullet_reference;
            bullet.SizeMode = PictureBoxSizeMode.Zoom;
            bullet.BackColor = Color.Transparent;

            bullet.Location = new Point(
                picPlayer.Left + picPlayer.Width / 2 - 6,
                picPlayer.Top - 25
            );

            this.Controls.Add(bullet);
            bullet.BringToFront();

            playerBullets.Add(bullet);
        }

        // BOSS FIRE TOWARDS PLAYER
        private void BossFireBullet()
        {
            if (!picBoss.Visible || enemyBullets.Count >= 12)
                return;

            float bossX = picBoss.Left + picBoss.Width / 2f;
            float bossY = picBoss.Top + picBoss.Height / 2f;

            float playerX = picPlayer.Left + picPlayer.Width / 2f;
            float playerY = picPlayer.Top + picPlayer.Height / 2f;

            float dx = playerX - bossX;
            float dy = playerY - bossY;

            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance == 0)
                return;

            float speed = 8f;

            PointF direction = new PointF(
                dx / distance * speed,
                dy / distance * speed
            );

            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(14, 25);
            bullet.Image = Properties.Resources.laser_bullet_reference;
            bullet.SizeMode = PictureBoxSizeMode.Zoom;
            bullet.BackColor = Color.Transparent;

            bullet.Location = new Point(
                picBoss.Left + picBoss.Width / 2 - 7,
                picBoss.Bottom
            );

            this.Controls.Add(bullet);
            bullet.BringToFront();

            enemyBullets.Add(bullet);
            enemyBulletDirections.Add(bullet, direction);
        }

        // BOSS BULLET TIMER
        private void BossBulletTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            BossFireBullet();
        }

        // HEALTH BOOST APPEAR
        private void HealthBoostTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            if (healthBoosts <= 0)
            {
                healthBoostTimer.Stop();
                return;
            }

            if (!picHealthBoost.Visible)
            {
                int maxX = Math.Max(
                    51,
                    this.ClientSize.Width - picHealthBoost.Width
                );

                int x = random.Next(50, maxX);
                int y = random.Next(200, 400);

                picHealthBoost.Location = new Point(x, y);
                picHealthBoost.Visible = true;
                picHealthBoost.BringToFront();
            }
        }

        // BULLET MOVEMENT AND COLLISION
        private void BulletTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            // PLAYER BULLETS
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = playerBullets[i];

                bullet.Top -= bulletSpeed;

                if (picBoss.Visible &&
                    bullet.Bounds.IntersectsWith(picBoss.Bounds))
                {
                    bossHealth -= 20;
                    score += 10;

                    if (bossHealth < 0)
                        bossHealth = 0;

                    lblScore.Text = "SCORE: " + score;

                    lblEnemyHealth.Text =
                        "BOSS HEALTH: " + bossHealth;

                    RemoveBullet(bullet, playerBullets);

                    if (bossHealth <= 0)
                    {
                        ShowBossExplosion();
                        Victory();
                        return;
                    }

                    continue;
                }

                if (bullet.Bottom < 0)
                    RemoveBullet(bullet, playerBullets);
            }

            // BOSS BULLETS
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = enemyBullets[i];

                PointF direction;

                if (!enemyBulletDirections.TryGetValue(
                    bullet, out direction))
                {
                    RemoveBullet(bullet, enemyBullets);
                    continue;
                }

                bullet.Left += (int)Math.Round(direction.X);
                bullet.Top += (int)Math.Round(direction.Y);

                if (bullet.Bounds.IntersectsWith(picPlayer.Bounds))
                {
                    playerHealth -= 10;

                    RemoveBullet(bullet, enemyBullets);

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

                if (bullet.Right < 0 ||
                    bullet.Left > this.ClientSize.Width ||
                    bullet.Bottom < 0 ||
                    bullet.Top > this.ClientSize.Height)
                {
                    RemoveBullet(bullet, enemyBullets);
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

        // SHOW BOSS EXPLOSION + SPECIAL SOUND
        private void ShowBossExplosion()
        {
            // PLAY DIFFERENT BOSS EXPLOSION SOUND
            SoundManager.PlayBossExplosion();

            picExplosionBoss.Location = picBoss.Location;
            picExplosionBoss.Size = picBoss.Size;

            picExplosionBoss.Image = Properties.Resources.LastBlast;
            picExplosionBoss.SizeMode = PictureBoxSizeMode.Zoom;

            picBoss.Visible = false;

            picExplosionBoss.Visible = true;
            picExplosionBoss.BringToFront();

            explosionTicks = 0;
            explosionTimer.Start();
        }

        // EXPLOSION ANIMATION TIMER
        private void ExplosionTimer_Tick(object sender, EventArgs e)
        {
            explosionTicks++;

            if (explosionTicks >= 7)
            {
                picExplosionBoss.Visible = false;
                explosionTimer.Stop();
            }
        }

        // REMOVE BULLET
        private void RemoveBullet(
            PictureBox bullet,
            List<PictureBox> bulletList)
        {
            this.Controls.Remove(bullet);

            bulletList.Remove(bullet);

            if (enemyBulletDirections.ContainsKey(bullet))
                enemyBulletDirections.Remove(bullet);

            bullet.Dispose();
        }

        // BOSS MOVEMENT
        private void BossMovementTimer_Tick(
            object sender, EventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            picBoss.Left += bossSpeed * bossDirection;

            if (picBoss.Right >= this.ClientSize.Width ||
                picBoss.Left <= 0)
            {
                bossDirection *= -1;
            }
        }

        // SAVE PLAYER SCORE
        private void SavePlayerScore()
        {
            string oldScores = Properties.Settings.Default.AllScores;

            Properties.Settings.Default.AllScores =
                oldScores +
                "PLAYER: " + PlayerName +
                " | SCORE: " + score +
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

            lblDefeat.Text = "DEFEAT!";
            lblDefeat.ForeColor = Color.Red;
            lblDefeat.Visible = true;
            lblDefeat.BringToFront();

            btnVictory.Visible = false;
            btnRestart.Visible = true;
            btnBack.Visible = true;

            btnRestart.BringToFront();
            btnBack.BringToFront();
        }

        // VICTORY
        private void Victory()
        {
            if (stageCompleted || gameOver)
                return;

            stageCompleted = true;

            StopGameTimers();

            if (score > highestScore)
                highestScore = score;

            btnVictory.Visible = true;
            btnRestart.Visible = true;
            btnBack.Visible = true;

            btnVictory.BringToFront();
            btnRestart.BringToFront();
            btnBack.BringToFront();
        }

        // STOP GAME TIMERS
        private void StopGameTimers()
        {
            bulletTimer.Stop();
            bossMovementTimer.Stop();
            bossBulletTimer.Stop();
            healthBoostTimer.Stop();
        }

        // VICTORY BUTTON
        private void btnVictory_Click(object sender, EventArgs e)
        {
            ResultForm result = new ResultForm(
                PlayerName,
                score,
                highestScore,
                true
            );

            result.Show();

            this.Hide();
        }

        // RESTART BUTTON
        private void btnRestart_Click(object sender, EventArgs e)
        {
            Stage3 newGame = new Stage3(PlayerName);

            newGame.Show();

            this.Close();
        }

        // BACK TO MENU
        private void btnBack_Click(object sender, EventArgs e)
        {
            frmMainMenu menu = Application.OpenForms
                .OfType<frmMainMenu>()
                .FirstOrDefault();

            if (menu != null)
                menu.Show();
            else
                new frmMainMenu().Show();

            this.Close();
        }

        // FORM CLOSE
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopGameTimers();

            explosionTimer.Stop();
            explosionTimer.Dispose();

            bulletTimer.Dispose();
            bossMovementTimer.Dispose();
            bossBulletTimer.Dispose();
            healthBoostTimer.Dispose();

            base.OnFormClosed(e);
        }
    }
}
