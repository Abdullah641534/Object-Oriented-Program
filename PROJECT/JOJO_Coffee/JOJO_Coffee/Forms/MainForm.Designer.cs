namespace JOJO_Coffee
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnUserLogin = new Button();
            btnAdminLogin = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(212, 163, 115);
            label1.Location = new Point(120, 28);
            label1.Name = "label1";
            label1.Size = new Size(162, 32);
            label1.TabIndex = 0;
            label1.Text = "JOJO COFFEE";
            // 
            // btnUserLogin
            // 
            btnUserLogin.BackColor = Color.FromArgb(66, 44, 34);
            btnUserLogin.ForeColor = Color.FromArgb(250, 243, 224);
            btnUserLogin.Location = new Point(85, 90);
            btnUserLogin.Name = "btnUserLogin";
            btnUserLogin.Size = new Size(240, 40);
            btnUserLogin.TabIndex = 1;
            btnUserLogin.Text = "1. User Login";
            btnUserLogin.UseVisualStyleBackColor = false;
            btnUserLogin.Click += btnUserLogin_Click;
            // 
            // btnAdminLogin
            // 
            btnAdminLogin.BackColor = Color.FromArgb(212, 163, 115);
            btnAdminLogin.ForeColor = Color.FromArgb(44, 29, 22);
            btnAdminLogin.Location = new Point(85, 142);
            btnAdminLogin.Name = "btnAdminLogin";
            btnAdminLogin.Size = new Size(240, 40);
            btnAdminLogin.TabIndex = 2;
            btnAdminLogin.Text = "2. Admin Login";
            btnAdminLogin.UseVisualStyleBackColor = false;
            btnAdminLogin.Click += btnAdminLogin_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(166, 58, 58);
            btnExit.ForeColor = Color.FromArgb(250, 243, 224);
            btnExit.Location = new Point(85, 194);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(240, 40);
            btnExit.TabIndex = 3;
            btnExit.Text = "3. Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += this.btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 29, 22);
            ClientSize = new Size(404, 281);
            Controls.Add(btnExit);
            Controls.Add(btnAdminLogin);
            Controls.Add(btnUserLogin);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "JOJO COFFEE";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnUserLogin;
        private Button btnAdminLogin;
        private Button btnExit;
    }
}
