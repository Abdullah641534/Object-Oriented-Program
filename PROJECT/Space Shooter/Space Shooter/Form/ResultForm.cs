
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Space_Shooter
{
    public partial class ResultForm : Form
    {
        public string playerName;
        public int finalScore;
        public int highestScore;
        public bool isWinner;
        int titleSize = 20;
        bool growing = true;
        int displayedScore = 0;
        int displayedHighScore = 0;
        public ResultForm(string name, int score, int highScore, bool winner)
        {
            InitializeComponent();

            playerName = name;
            finalScore = score;
            highestScore = highScore;
            isWinner = winner;

            // Player Information
            lblPlayerName.Text = "PLAYER: " + playerName;
            lblFinalScore.Text = "FINAL SCORE: 0";

            // Result Message
            if (isWinner)
            {
                lblResultTitle.Text = "VICTORY!";
                lblResultTitle.ForeColor = Color.Cyan;
                lblMessage.Text = "ALL STAGES COMPLETED!";
            }
            else
            {
                lblResultTitle.Text = "GAME OVER!";
                lblResultTitle.ForeColor = Color.Red;
                lblMessage.Text = "BETTER LUCK NEXT TIME!";
            }

            // Connect Button Events
            btnPlayAgain.Click -= btnPlayAgain_Click;
            btnPlayAgain.Click += btnPlayAgain_Click;

            btnMainMenu.Click -= btnMainMenu_Click;
            btnMainMenu.Click += btnMainMenu_Click;

            btnExit.Click -= btnExit_Click;
            btnExit.Click += btnExit_Click;

            lblResultTitle.Font = new Font("Arial", titleSize, FontStyle.Bold);

            resultTimer.Interval = 30;
            resultTimer.Tick += resultTimer_Tick;
            resultTimer.Start();

            // SAVE HIGHEST SCORE AND PLAYER NAME
            if (finalScore > Properties.Settings.Default.HighScore)
            {
                Properties.Settings.Default.HighScore = finalScore;

                Properties.Settings.Default.HighScorePlayer = playerName;

                Properties.Settings.Default.Save();
            }

            highestScore = Properties.Settings.Default.HighScore;

            // SAVE ALL SCORES
            string oldScores = Properties.Settings.Default.AllScores;

            Properties.Settings.Default.AllScores =
                oldScores + "PLAYER: " + playerName +
                " | SCORE: " + finalScore + Environment.NewLine;

            Properties.Settings.Default.Save();
        }

        private void resultTimer_Tick(object sender, EventArgs e)
        {
            if (growing)
            {
                titleSize += 1;

                if (titleSize >= 32)
                    growing = false;
            }
            else
            {
                titleSize -= 1;

                if (titleSize <= 20)
                    growing = true;
            }

            lblResultTitle.Font = new Font(
                "Arial",
                titleSize,
                FontStyle.Bold
            );

            if (displayedScore < finalScore)
            {
                displayedScore += 10;

                if (displayedScore > finalScore)
                    displayedScore = finalScore;

                lblFinalScore.Text = "FINAL SCORE: " + displayedScore;
            }

            if (displayedHighScore < highestScore)
            {
                displayedHighScore += 10;

                if (displayedHighScore > highestScore)
                    displayedHighScore = highestScore;

                lblHighScore.Text = "HIGH SCORE: " + displayedHighScore;
            }
        }

        // PLAY AGAIN BUTTON
        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            frmMainMenu menu = Application.OpenForms
                .OfType<frmMainMenu>()
                .FirstOrDefault();

            if (menu != null)
            {
                menu.Show();
            }
            else
            {
                menu = new frmMainMenu();
                menu.Show();
            }

            this.Close();
        }

        // MAIN MENU BUTTON
        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu menu = Application.OpenForms
                .OfType<frmMainMenu>()
                .FirstOrDefault();

            if (menu != null)
            {
                menu.Show();
            }
            else
            {
                menu = new frmMainMenu();
                menu.Show();
            }

            this.Close();
        }

        // EXIT BUTTON
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
