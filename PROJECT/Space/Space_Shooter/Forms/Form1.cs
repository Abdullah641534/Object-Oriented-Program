using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Space_Shooter.Forms;
using System.Windows.Forms;

namespace Space_Shooter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            GameForm game = new GameForm();
            game.Show();
            this.Hide();
        }

        private void btnInstructions_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "SPACE SHOOTER GAME\n\n" +
            "1. Use Arrow Keys to Move.\n" +
            "2. Press Space to Shoot.\n" +
            "3. Destroy Enemy Ships.\n" +
            "4. Complete All 3 Stages.\n\n" +
            "Good Luck!",
            "Game Instructions"
            );
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
