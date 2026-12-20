
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Space_Shooter
{
    public partial class Stage2 : Form
    {
        public string PlayerName;

        // Player
        int playerHealth = 100;
        int playerSpeed = 15;
        int score = 0;

        // Enemy health
        int enemy1Health = 100;
        int enemy2Health = 100;
        int enemy3Health = 100;
        int enemy4Health = 100;
        int enemy5Health = 100;

        // Bullets
        List<PictureBox> playerBullets = new List<PictureBox>();
        List<PictureBox> enemyBullets = new List<PictureBox>();

        Dictionary<PictureBox, PointF> enemyBulletDirections =
            new Dictionary<PictureBox, PointF>();

        int bulletSpeed = 20;

        // Enemy movement
        int enemyDirection = 1;
        int enemySpeed = 5;

        // Health Boost
        int healthBoosts = 5;
        Random random = new Random();

        // Stage
        bool stageCompleted = false;
        bool gameOver = false;
        bool scoreSaved = false;

        // Timers
        Timer bulletTimer = new Timer();
        Timer enemyMovementTimer = new Timer();
        Timer enemyBulletTimer = new Timer();
        Timer healthBoostTimer = new Timer();

        // Separate explosion countdowns
        Timer explosionTimer = new Timer();
        Dictionary<PictureBox, int> activeExplosions =
            new Dictionary<PictureBox, int>();

        // CONSTRUCTOR
        public Stage2(string name)
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint,
                true
            );

            this.UpdateStyles();

            PlayerName = name;

            // Labels
            lblPlayerName.Text = "PLAYER: " + PlayerName;
            lblStage.Text = "STAGE 2";
            lblScore.Text = "SCORE: 0";
            lblPlayerHealth.Text = "PLAYER HEALTH: 100";
            lblEnemyHealth.Text = "ENEMY HEALTH: 500";

            // Buttons
            btnNextStage.Visible = false;
            btnRestart.Visible = false;
            btnBack.Visible = false;

            // Explosions initially hidden
            picExplosion1.Visible = false;
            picExplosion2.Visible = false;
            picExplosion3.Visible = false;
            picExplosion4.Visible = false;
            picExplosion5.Visible = false;

            btnNextStage.Click += btnNextStage_Click;
            btnRestart.Click += btnRestart_Click;
            btnBack.Click += btnBack_Click;

            // Keyboard
            this.KeyPreview = true;
            this.KeyDown += Stage2_KeyDown;

            // Timers
            bulletTimer.Interval = 30;
            bulletTimer.Tick += BulletTimer_Tick;

            enemyMovementTimer.Interval = 40;
            enemyMovementTimer.Tick += EnemyMovementTimer_Tick;

            enemyBulletTimer.Interval = 3500;
            enemyBulletTimer.Tick += EnemyBulletTimer_Tick;

            healthBoostTimer.Interval = 12000;
            healthBoostTimer.Tick += HealthBoostTimer_Tick;

            // Explosion Timer
            explosionTimer.Interval = 100;
            explosionTimer.Tick += ExplosionTimer_Tick;

            // Start timers
            bulletTimer.Start();
            enemyMovementTimer.Start();
            enemyBulletTimer.Start();
            healthBoostTimer.Start();
        }

        // PLAYER MOVEMENT

        // PLAYER MOVEMENT
        private void Stage2_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            int newLeft = picPlayer.Left;
            int newTop = picPlayer.Top;

            if (e.KeyCode == Keys.Left)
                newLeft -= playerSpeed;

            if (e.KeyCode == Keys.Right)
                newLeft += playerSpeed;

            if (e.KeyCode == Keys.Up)
                newTop -= playerSpeed;

            if (e.KeyCode == Keys.Down)
                newTop += playerSpeed;

            // SCREEN BOUNDARIES CHECK
            if (newLeft < 0)
                newLeft = 0;

            if (newLeft + picPlayer.Width > this.ClientSize.Width)
                newLeft = this.ClientSize.Width - picPlayer.Width;

            if (newTop < 0)
                newTop = 0;

            if (newTop + picPlayer.Height > this.ClientSize.Height)
                newTop = this.ClientSize.Height - picPlayer.Height;

            // APPLY NEW POSITION
            picPlayer.Location = new Point(newLeft, newTop);

            // FIRE BULLET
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

        // ENEMY FIRE
        private void EnemyFireBullet(PictureBox enemy)
        {
            if (!enemy.Visible || enemyBullets.Count >= 8)
                return;

            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(12, 25);
            bullet.Image = Properties.Resources.laser_bullet_reference;
            bullet.SizeMode = PictureBoxSizeMode.Zoom;
            bullet.BackColor = Color.Transparent;

            bullet.Location = new Point(
                enemy.Left + enemy.Width / 2 - 6,
                enemy.Bottom
            );

            float enemyX = enemy.Left + enemy.Width / 2f;
            float enemyY = enemy.Top + enemy.Height / 2f;

            float playerX = picPlayer.Left + picPlayer.Width / 2f;
            float playerY = picPlayer.Top + picPlayer.Height / 2f;

            float dx = playerX - enemyX;
            float dy = playerY - enemyY;

            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance == 0)
                return;

            float speed = 8f;

            PointF direction = new PointF(
                dx / distance * speed,
                dy / distance * speed
            );

            this.Controls.Add(bullet);
            bullet.BringToFront();

            enemyBullets.Add(bullet);
            enemyBulletDirections.Add(bullet, direction);
        }

        // HEALTH BOOST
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
                int maxX = Math.Max(51,
                    this.ClientSize.Width - 50);

                int x = random.Next(50, maxX);
                int y = random.Next(150, 400);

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

                bool hit = HitEnemy(
                    bullet, picEnemy1, ref enemy1Health, picExplosion1);

                if (!hit)
                    hit = HitEnemy(
                        bullet, picEnemy2, ref enemy2Health, picExplosion2);

                if (!hit)
                    hit = HitEnemy(
                        bullet, picEnemy3, ref enemy3Health, picExplosion3);

                if (!hit)
                    hit = HitEnemy(
                        bullet, picEnemy4, ref enemy4Health, picExplosion4);

                if (!hit)
                    hit = HitEnemy(
                        bullet, picEnemy5, ref enemy5Health, picExplosion5);

                if (hit)
                {
                    score += 10;
                    lblScore.Text = "SCORE: " + score;

                    RemoveBullet(bullet, playerBullets);
                }
                else if (bullet.Bottom < 0)
                {
                    RemoveBullet(bullet, playerBullets);
                }
            }

            // ENEMY BULLETS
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

            // STAGE COMPLETE CHECK
            if (!picEnemy1.Visible &&
                !picEnemy2.Visible &&
                !picEnemy3.Visible &&
                !picEnemy4.Visible &&
                !picEnemy5.Visible)
            {
                StageComplete();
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

        // ENEMY HIT
        private bool HitEnemy(
            PictureBox bullet,
            PictureBox enemy,
            ref int health,
            PictureBox explosion)
        {
            if (enemy.Visible &&
                bullet.Bounds.IntersectsWith(enemy.Bounds))
            {
                health -= 20;

                if (health <= 0)
                {
                    health = 0;

                    // Show explosion at exact enemy location
                    ShowExplosion(enemy, explosion);

                    enemy.Visible = false;
                }

                int totalHealth =
                    enemy1Health +
                    enemy2Health +
                    enemy3Health +
                    enemy4Health +
                    enemy5Health;

                lblEnemyHealth.Text =
                    "ENEMY HEALTH: " + totalHealth;

                return true;
            }

            return false;
        }

        // SHOW EXPLOSION + SOUND
        private void ShowExplosion(
            PictureBox enemy,
            PictureBox explosion)
        {
            // PLAY EXPLOSION SOUND
            SoundManager.PlayExplosion();

            explosion.Location = enemy.Location;
            explosion.Size = enemy.Size;

            explosion.Image = Properties.Resources.Blast;
            explosion.SizeMode = PictureBoxSizeMode.Zoom;

            explosion.Visible = true;
            explosion.BringToFront();

            // Independent countdown for each explosion
            activeExplosions[explosion] = 0;

            if (!explosionTimer.Enabled)
                explosionTimer.Start();
        }

        // EXPLOSION TIMER
        private void ExplosionTimer_Tick(object sender, EventArgs e)
        {
            List<PictureBox> finishedExplosions =
                new List<PictureBox>();

            foreach (PictureBox explosion in
                activeExplosions.Keys.ToList())
            {
                activeExplosions[explosion]++;

                if (activeExplosions[explosion] >= 7)
                {
                    explosion.Visible = false;
                    finishedExplosions.Add(explosion);
                }
            }

            foreach (PictureBox explosion in finishedExplosions)
            {
                activeExplosions.Remove(explosion);
            }

            if (activeExplosions.Count == 0)
                explosionTimer.Stop();
        }

        // ENEMY MOVEMENT

        // ENEMY MOVEMENT
        private void EnemyMovementTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            int leftLimit = 0;
            int rightLimit = this.ClientSize.Width;

            // Check all visible enemies before moving
            bool hitBoundary = false;

            PictureBox[] enemies =
            {
        picEnemy1,
        picEnemy2,
        picEnemy3,
        picEnemy4,
        picEnemy5
    };

            foreach (PictureBox enemy in enemies)
            {
                if (!enemy.Visible)
                    continue;

                int nextLeft = enemy.Left + (enemySpeed * enemyDirection);

                if (nextLeft < leftLimit ||
                    nextLeft + enemy.Width > rightLimit)
                {
                    hitBoundary = true;
                    break;
                }
            }

            // Reverse direction at boundary
            if (hitBoundary)
                enemyDirection *= -1;

            // Move all visible enemies
            foreach (PictureBox enemy in enemies)
            {
                if (enemy.Visible)
                {
                    enemy.Left += enemySpeed * enemyDirection;
                }
            }
        }


        // ENEMY BULLET TIMER
        private void EnemyBulletTimer_Tick(
            object sender, EventArgs e)
        {
            if (gameOver || stageCompleted)
                return;

            EnemyFireBullet(picEnemy1);
            EnemyFireBullet(picEnemy2);
            EnemyFireBullet(picEnemy3);
            EnemyFireBullet(picEnemy4);
            EnemyFireBullet(picEnemy5);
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
                " | STAGE 2 SCORE: " + score +
                Environment.NewLine;

            if (score > Properties.Settings.Default.HighScore)
            {
                Properties.Settings.Default.HighScore = score;

                Properties.Settings.Default.HighScorePlayer =
                    PlayerName;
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

        // STAGE COMPLETE
        private void StageComplete()
        {
            if (stageCompleted || gameOver)
                return;

            stageCompleted = true;

            StopGameTimers();

            btnNextStage.Visible = true;
            btnNextStage.BringToFront();
        }

        // STOP ALL TIMERS
        private void StopGameTimers()
        {
            bulletTimer.Stop();
            enemyMovementTimer.Stop();
            enemyBulletTimer.Stop();
            healthBoostTimer.Stop();
        }

        // RESTART
        private void btnRestart_Click(object sender, EventArgs e)
        {
            Stage2 newGame = new Stage2(PlayerName);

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

        // NEXT STAGE
        private void btnNextStage_Click(object sender, EventArgs e)
        {
            Stage3 next = new Stage3(PlayerName);

            next.Show();

            this.Close();
        }

        // FORM CLOSE
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopGameTimers();

            explosionTimer.Stop();
            explosionTimer.Dispose();

            bulletTimer.Dispose();
            enemyMovementTimer.Dispose();
            enemyBulletTimer.Dispose();
            healthBoostTimer.Dispose();

            base.OnFormClosed(e);
        }
    }
}
