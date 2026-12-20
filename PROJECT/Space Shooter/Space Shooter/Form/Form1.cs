using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Space_Shooter
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();

            MusicManager.PlayMusic();

            btnScores.Click -= btnScores_Click;
            btnScores.Click += btnScores_Click;

            btnHighScore.Click -= btnHighScore_Click;
            btnHighScore.Click += btnHighScore_Click;

            btnExit.Click -= btnExit_Click;
            btnExit.Click += btnExit_Click;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            MusicManager.StopMusic();

            base.OnFormClosed(e);
        }

        private void btnInstructions_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "SPACE SHOOTER - INSTRUCTIONS\n\n" +
            "1. Enter your player name.\n" +
            "2. Click Start Game to play.\n" +
            "3. Use Arrow Keys to move your spaceship.\n" +
            "4. Press Spacebar to fire laser bullets.\n" +
            "5. Destroy all enemies to complete the stage.\n" +
            "6. Protect your spaceship from enemy attacks.\n" +
            "7. You have 3 health boosts in each stage.\n" +
            "8. Complete all 3 stages to win the game.",
            "GAME INSTRUCTIONS",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string playerName = txtPlayerName.Text.Trim();

            if (playerName == "")
            {
                MessageBox.Show(
                    "Please enter your name first!",
                    "Player Name Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPlayerName.Focus();
                return;
            }

            Stage1 stage = new Stage1(playerName);

            stage.Show();

            this.Hide();
        }

        private void btnScores_Click(object sender, EventArgs e)
        {
            string scores = Properties.Settings.Default.AllScores;

            if (string.IsNullOrWhiteSpace(scores))
            {
                MessageBox.Show(
                    "No scores available yet!",
                    "ALL SCORES",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show(
                    scores,
                    "ALL SCORES",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnHighScore_Click(object sender, EventArgs e)
        {
            int highScore = Properties.Settings.Default.HighScore;

            string highPlayer = Properties.Settings.Default.HighScorePlayer;

            MessageBox.Show(
                "PLAYER: " + highPlayer +
                "\nHIGHEST SCORE: " + highScore,
                "HIGH SCORE",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "EXIT GAME",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
