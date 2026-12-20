
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Space_Shooter.Forms
{
    public partial class GameForm : Form
    {
        // Game variables
        int health = 100;
        int score = 0;

        int enemyHealth = 100;
        int enemyMaxHealth = 100;

        int enemyKills = 0;
        int stage = 1;

        int enemyMoveSpeed = 5;
        int enemyDirection = 1;
        int enemyBulletSpeed = 8;
        int bulletSpeed = 15;

        bool spacePressed = false;
        bool gameOver = false;
        bool scoreSaved = false;

        Random random = new Random();

        List<PictureBox> bullets = new List<PictureBox>();
        List<PictureBox> enemyBullets = new List<PictureBox>();

        // Extra controls
        Button btnRestart;
        Button btnExit;

        Label explosionLabel;
        Timer explosionTimer;

        // High score information
        int highestScore = 0;
        string highestPlayer = "None";

        string highScoreFile = Path.Combine(
            Application.LocalUserAppDataPath,
            "highscore.txt"
        );

        string allScoresFile = Path.Combine(
            Application.LocalUserAppDataPath,
            "allscores.txt"
        );

        public GameForm()
        {
            InitializeComponent();

            this.KeyPreview = true;

            this.KeyDown += GameForm_KeyDown;
            this.KeyUp += GameForm_KeyUp;

            // Explosion timer
            explosionTimer = new Timer();
            explosionTimer.Interval = 500;
            explosionTimer.Tick += ExplosionTimer_Tick;

            // Restart button
            btnRestart = new Button();
            btnRestart.Text = "RESTART";
            btnRestart.Size = new Size(150, 45);
            btnRestart.Location = new Point(300, 350);
            btnRestart.BackColor = Color.LimeGreen;
            btnRestart.ForeColor = Color.White;
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.FlatAppearance.BorderSize = 0;
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Font = new Font("Arial", 14, FontStyle.Bold);
            btnRestart.Visible = false;
            btnRestart.Click += (s, e) => RestartGame();

            this.Controls.Add(btnRestart);

            // Exit button
            btnExit = new Button();
            btnExit.Text = "EXIT";
            btnExit.Size = new Size(150, 45);
            btnExit.Location = new Point(450, 350);
            btnExit.BackColor = Color.DarkRed;
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Font = new Font("Arial", 14, FontStyle.Bold);
            btnExit.Click += (s, e) =>
            {
                Application.Exit();
            };

            this.Controls.Add(btnExit);

            // Load saved high score
            LoadHighScore();

            UpdateEnemyPower();
            RespawnEnemy();

            gameTimer.Start();
            enemyShootTimer.Start();
        }

        // Player movement and shooting
        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver)
                return;

            int speed = 10;

            if (e.KeyCode == Keys.Left && picPlayer.Left > 0)
                picPlayer.Left -= speed;

            if (e.KeyCode == Keys.Right &&
                picPlayer.Right < this.ClientSize.Width)
                picPlayer.Left += speed;

            if (e.KeyCode == Keys.Up && picPlayer.Top > 40)
                picPlayer.Top -= speed;

            if (e.KeyCode == Keys.Down &&
                picPlayer.Bottom < this.ClientSize.Height)
                picPlayer.Top += speed;

            if (e.KeyCode == Keys.Space)
            {
                spacePressed = true;

                if (!shootTimer.Enabled)
                    shootTimer.Start();
            }
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                spacePressed = false;
                shootTimer.Stop();
            }
        }

        // Create player bullets
        private void shootTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || !spacePressed)
                return;

            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(8, 20);
            bullet.BackColor = Color.Cyan;

            bullet.Location = new Point(
                picPlayer.Left + picPlayer.Width / 2 - 4,
                picPlayer.Top - 20
            );

            this.Controls.Add(bullet);
            bullet.BringToFront();

            bullets.Add(bullet);
        }

        // Create enemy bullets
        private void EnemyShoot()
        {
            PictureBox bullet = new PictureBox();

            bullet.Size = new Size(8, 20);
            bullet.BackColor = Color.Red;

            bullet.Location = new Point(
                picEnemy.Left + picEnemy.Width / 2 - 4,
                picEnemy.Bottom
            );

            this.Controls.Add(bullet);
            bullet.BringToFront();

            enemyBullets.Add(bullet);
        }

        private void enemyShootTimer_Tick(object sender, EventArgs e)
        {
            if (!gameOver)
                EnemyShoot();
        }

        // Enemy movement
        private void MoveEnemy()
        {
            picEnemy.Left += enemyMoveSpeed * enemyDirection;

            if (picEnemy.Right >= this.ClientSize.Width)
                enemyDirection = -1;

            if (picEnemy.Left <= 0)
                enemyDirection = 1;
        }

        // Enemy random position
        private void RespawnEnemy()
        {
            int maxX = this.ClientSize.Width - picEnemy.Width;

            picEnemy.Left = random.Next(0, maxX + 1);
            picEnemy.Top = 60;
        }

        // Main game timer
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            MoveEnemy();

            // Player bullets
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = bullets[i];

                bullet.Top -= bulletSpeed;

                if (bullet.Bounds.IntersectsWith(picEnemy.Bounds))
                {
                    this.Controls.Remove(bullet);
                    bullet.Dispose();
                    bullets.RemoveAt(i);

                    enemyHealth -= 20;

                    if (enemyHealth <= 0)
                    {
                        enemyHealth = 0;
                        UpdateEnemyPower();
                        EnemyDestroyed();
                    }
                    else
                    {
                        UpdateEnemyPower();
                    }

                    continue;
                }

                if (bullet.Bottom < 0)
                {
                    this.Controls.Remove(bullet);
                    bullet.Dispose();
                    bullets.RemoveAt(i);
                }
            }

            // Enemy bullets
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                PictureBox bullet = enemyBullets[i];

                bullet.Top += enemyBulletSpeed;

                if (bullet.Bounds.IntersectsWith(picPlayer.Bounds))
                {
                    this.Controls.Remove(bullet);
                    bullet.Dispose();
                    enemyBullets.RemoveAt(i);

                    health -= 10;

                    if (health < 0)
                        health = 0;

                    lblHealth.Text = "HEALTH: " + health;

                    if (health == 0)
                        GameOver();

                    continue;
                }

                if (bullet.Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(bullet);
                    bullet.Dispose();
                    enemyBullets.RemoveAt(i);
                }
            }
        }

        // Enemy power label
        private void UpdateEnemyPower()
        {
            lblEnemyPower.Text = "ENEMY POWER: " + enemyHealth;
        }

        // Explosion effect
        private void ShowExplosion()
        {
            if (explosionLabel != null)
            {
                explosionTimer.Stop();
                this.Controls.Remove(explosionLabel);
                explosionLabel.Dispose();
            }

            explosionLabel = new Label();

            explosionLabel.Text = "BOOM!";
            explosionLabel.Font = new Font(
                "Arial", 22, FontStyle.Bold
            );

            explosionLabel.ForeColor = Color.OrangeRed;
            explosionLabel.BackColor = Color.Transparent;
            explosionLabel.AutoSize = true;

            explosionLabel.Location = new Point(
                picEnemy.Left,
                picEnemy.Top
            );

            this.Controls.Add(explosionLabel);
            explosionLabel.BringToFront();

            explosionTimer.Start();
        }

        private void ExplosionTimer_Tick(object sender, EventArgs e)
        {
            explosionTimer.Stop();

            if (explosionLabel != null)
            {
                this.Controls.Remove(explosionLabel);
                explosionLabel.Dispose();
                explosionLabel = null;
            }
        }

        // Enemy destroyed
        private void EnemyDestroyed()
        {
            ShowExplosion();

            enemyKills++;

            score += 10;
            lblScore.Text = "SCORE: " + score;

            // All 3 stages completed
            if (enemyKills >= 15)
            {
                gameOver = true;

                gameTimer.Stop();
                shootTimer.Stop();
                enemyShootTimer.Stop();

                SaveScore();

                MessageBox.Show(
                    "YOU WIN! ALL STAGES COMPLETED!"
                );

                btnRestart.Text = "PLAY AGAIN";
                btnRestart.Visible = true;
                btnRestart.BringToFront();

                return;
            }

            // Stage 2
            if (enemyKills == 5)
            {
                stage = 2;
                enemyMaxHealth = 150;
                enemyMoveSpeed = 7;
                enemyBulletSpeed = 10;
            }

            // Stage 3
            else if (enemyKills == 10)
            {
                stage = 3;
                enemyMaxHealth = 200;
                enemyMoveSpeed = 9;
                enemyBulletSpeed = 12;
            }

            enemyHealth = enemyMaxHealth;

            lblStage.Text = "STAGE: " + stage;

            UpdateEnemyPower();
            RespawnEnemy();
        }

        // Game over
        private void GameOver()
        {
            if (gameOver)
                return;

            gameOver = true;

            gameTimer.Stop();
            shootTimer.Stop();
            enemyShootTimer.Stop();

            spacePressed = false;

            SaveScore();

            MessageBox.Show("GAME OVER!");

            btnRestart.Text = "RESTART";
            btnRestart.Visible = true;
            btnRestart.BringToFront();
        }

        // Save game score
        private void SaveScore()
        {
            if (scoreSaved)
                return;

            scoreSaved = true;

            string playerName = txtPlayerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(playerName))
                playerName = "Player";

            playerName = playerName.Replace("|", "");

            Directory.CreateDirectory(
                Application.LocalUserAppDataPath
            );

            File.AppendAllText(
                allScoresFile,
                playerName + " | " + score +
                Environment.NewLine
            );

            if (score > highestScore)
            {
                highestScore = score;
                highestPlayer = playerName;

                File.WriteAllLines(
                    highScoreFile,
                    new string[]
                    {
                        highestPlayer,
                        highestScore.ToString()
                    }
                );
            }

            LoadHighScore();
        }

        // Load highest score
        private void LoadHighScore()
        {
            if (File.Exists(highScoreFile))
            {
                string[] data = File.ReadAllLines(highScoreFile);

                if (data.Length >= 2)
                {
                    highestPlayer = data[0];

                    int.TryParse(
                        data[1],
                        out highestScore
                    );
                }
            }

            lblHighScore.Text =
                "HIGH SCORE: " + highestScore +
                " (" + highestPlayer + ")";
        }

        // Restart game
        private void RestartGame()
        {
            // Remove player bullets
            foreach (PictureBox bullet in bullets)
            {
                this.Controls.Remove(bullet);
                bullet.Dispose();
            }

            bullets.Clear();

            // Remove enemy bullets
            foreach (PictureBox bullet in enemyBullets)
            {
                this.Controls.Remove(bullet);
                bullet.Dispose();
            }

            enemyBullets.Clear();

            // Remove explosion
            explosionTimer.Stop();

            if (explosionLabel != null)
            {
                this.Controls.Remove(explosionLabel);
                explosionLabel.Dispose();
                explosionLabel = null;
            }

            // Reset game values
            health = 100;
            score = 0;

            stage = 1;
            enemyKills = 0;

            enemyHealth = 100;
            enemyMaxHealth = 100;

            enemyMoveSpeed = 5;
            enemyBulletSpeed = 8;
            enemyDirection = 1;

            spacePressed = false;
            gameOver = false;
            scoreSaved = false;

            // Reset labels
            lblHealth.Text = "HEALTH: 100";
            lblScore.Text = "SCORE: 0";
            lblStage.Text = "STAGE: 1";

            UpdateEnemyPower();

            // Reset positions
            picPlayer.Location = new Point(420, 520);
            RespawnEnemy();

            // Hide restart button
            btnRestart.Visible = false;

            // Start timers
            shootTimer.Stop();
            gameTimer.Start();
            enemyShootTimer.Start();

            this.Focus();
        }
    }
}
