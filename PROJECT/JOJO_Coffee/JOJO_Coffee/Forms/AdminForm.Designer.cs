namespace JOJO_Coffee.Forms
{
    partial class AdminForm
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
            label1 = new Label();
            txtAdminUser = new TextBox();
            txtAdminPass = new TextBox();
            btnLogin = new Button();
            adminMenuTable = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            txtItemId = new TextBox();
            txtItemName = new TextBox();
            txtItemPrice = new TextBox();
            btnAddItem = new Button();
            btnLogout = new Button();
            btnResetMenu = new Button();
            btnTotalSales = new Button();
            btnDeleteItem = new Button();
            btnUpdatePrice = new Button();
            labelID = new Label();
            LabelName = new Label();
            labelPrice = new Label();
            lblTotalSales = new TextBox();
            ((System.ComponentModel.ISupportInitialize)adminMenuTable).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(212, 163, 115);
            label1.Location = new Point(20, 15);
            label1.Name = "label1";
            label1.Size = new Size(230, 25);
            label1.TabIndex = 0;
            label1.Text = "=== ADMIN PANEL ===";
            // 
            // txtAdminUser
            // 
            txtAdminUser.BackColor = Color.FromArgb(66, 44, 34);
            txtAdminUser.ForeColor = Color.FromArgb(250, 243, 224);
            txtAdminUser.Location = new Point(20, 55);
            txtAdminUser.Name = "txtAdminUser";
            txtAdminUser.Size = new Size(140, 23);
            txtAdminUser.TabIndex = 1;
            // 
            // txtAdminPass
            // 
            txtAdminPass.BackColor = Color.FromArgb(66, 44, 34);
            txtAdminPass.ForeColor = Color.FromArgb(250, 243, 224);
            txtAdminPass.Location = new Point(175, 55);
            txtAdminPass.Name = "txtAdminPass";
            txtAdminPass.PasswordChar = '*';
            txtAdminPass.Size = new Size(140, 23);
            txtAdminPass.TabIndex = 2;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(212, 163, 115);
            btnLogin.ForeColor = Color.FromArgb(44, 29, 22);
            btnLogin.Location = new Point(330, 54);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(110, 30);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // adminMenuTable
            // 
            adminMenuTable.AllowUserToAddRows = false;
            adminMenuTable.BackgroundColor = Color.FromArgb(66, 44, 34);
            adminMenuTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            adminMenuTable.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colPrice });
            adminMenuTable.GridColor = Color.FromArgb(212, 163, 115);
            adminMenuTable.Location = new Point(20, 100);
            adminMenuTable.MultiSelect = false;
            adminMenuTable.Name = "adminMenuTable";
            adminMenuTable.RowHeadersVisible = false;
            adminMenuTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            adminMenuTable.Size = new Size(302, 340);
            adminMenuTable.TabIndex = 4;
            adminMenuTable.CellClick += adminMenuTable_CellClick;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.Name = "colId";
            // 
            // colName
            // 
            colName.HeaderText = "Item Name";
            colName.Name = "colName";
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.Name = "colPrice";
            // 
            // txtItemId
            // 
            txtItemId.BackColor = Color.FromArgb(66, 44, 34);
            txtItemId.ForeColor = Color.FromArgb(250, 243, 224);
            txtItemId.Location = new Point(405, 105);
            txtItemId.Name = "txtItemId";
            txtItemId.Size = new Size(80, 23);
            txtItemId.TabIndex = 5;
            // 
            // txtItemName
            // 
            txtItemName.BackColor = Color.FromArgb(66, 44, 34);
            txtItemName.ForeColor = Color.FromArgb(250, 243, 224);
            txtItemName.Location = new Point(405, 145);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(175, 23);
            txtItemName.TabIndex = 6;
            // 
            // txtItemPrice
            // 
            txtItemPrice.BackColor = Color.FromArgb(66, 44, 34);
            txtItemPrice.ForeColor = Color.FromArgb(250, 243, 224);
            txtItemPrice.Location = new Point(405, 185);
            txtItemPrice.Name = "txtItemPrice";
            txtItemPrice.Size = new Size(175, 23);
            txtItemPrice.TabIndex = 7;
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = Color.FromArgb(107, 142, 78);
            btnAddItem.Cursor = Cursors.Hand;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Location = new Point(605, 102);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(180, 34);
            btnAddItem.TabIndex = 8;
            btnAddItem.Text = "2. Add Item";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(166, 58, 58);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(605, 404);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(180, 36);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "7. Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnResetMenu
            // 
            btnResetMenu.BackColor = Color.FromArgb(66, 44, 34);
            btnResetMenu.Cursor = Cursors.Hand;
            btnResetMenu.FlatStyle = FlatStyle.Flat;
            btnResetMenu.Location = new Point(605, 270);
            btnResetMenu.Name = "btnResetMenu";
            btnResetMenu.Size = new Size(180, 34);
            btnResetMenu.TabIndex = 10;
            btnResetMenu.Text = "6. Reset Menu";
            btnResetMenu.UseVisualStyleBackColor = false;
            btnResetMenu.Click += btnResetMenu_Click;
            // 
            // btnTotalSales
            // 
            btnTotalSales.BackColor = Color.FromArgb(66, 44, 34);
            btnTotalSales.Cursor = Cursors.Hand;
            btnTotalSales.FlatStyle = FlatStyle.Flat;
            btnTotalSales.ForeColor = Color.FromArgb(212, 163, 115);
            btnTotalSales.Location = new Point(605, 228);
            btnTotalSales.Name = "btnTotalSales";
            btnTotalSales.Size = new Size(180, 34);
            btnTotalSales.TabIndex = 11;
            btnTotalSales.Text = "5. Total Sales";
            btnTotalSales.UseVisualStyleBackColor = false;
            btnTotalSales.Click += btnTotalSales_Click;
            // 
            // btnDeleteItem
            // 
            btnDeleteItem.BackColor = Color.FromArgb(166, 58, 58);
            btnDeleteItem.Cursor = Cursors.Hand;
            btnDeleteItem.FlatStyle = FlatStyle.Flat;
            btnDeleteItem.Location = new Point(605, 186);
            btnDeleteItem.Name = "btnDeleteItem";
            btnDeleteItem.Size = new Size(180, 34);
            btnDeleteItem.TabIndex = 12;
            btnDeleteItem.Text = "4. Delete Item";
            btnDeleteItem.UseVisualStyleBackColor = false;
            btnDeleteItem.Click += btnDeleteItem_Click;
            // 
            // btnUpdatePrice
            // 
            btnUpdatePrice.BackColor = Color.FromArgb(212, 163, 115);
            btnUpdatePrice.Cursor = Cursors.Hand;
            btnUpdatePrice.FlatStyle = FlatStyle.Flat;
            btnUpdatePrice.ForeColor = Color.FromArgb(44, 29, 22);
            btnUpdatePrice.Location = new Point(605, 144);
            btnUpdatePrice.Name = "btnUpdatePrice";
            btnUpdatePrice.Size = new Size(180, 34);
            btnUpdatePrice.TabIndex = 13;
            btnUpdatePrice.Text = "3. Update Price";
            btnUpdatePrice.UseVisualStyleBackColor = false;
            btnUpdatePrice.Click += btnUpdatePrice_Click;
            // 
            // labelID
            // 
            labelID.AutoSize = true;
            labelID.Location = new Point(381, 113);
            labelID.Name = "labelID";
            labelID.Size = new Size(18, 15);
            labelID.TabIndex = 14;
            labelID.Text = "ID";
            // 
            // LabelName
            // 
            LabelName.AutoSize = true;
            LabelName.Location = new Point(360, 153);
            LabelName.Name = "LabelName";
            LabelName.Size = new Size(39, 15);
            LabelName.TabIndex = 15;
            LabelName.Text = "Name";
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(366, 193);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(33, 15);
            labelPrice.TabIndex = 16;
            labelPrice.Text = "Price";
            // 
            // lblTotalSales
            // 
            lblTotalSales.BackColor = Color.FromArgb(66, 44, 34);
            lblTotalSales.ForeColor = Color.FromArgb(250, 243, 224);
            lblTotalSales.Location = new Point(405, 239);
            lblTotalSales.Name = "lblTotalSales";
            lblTotalSales.Size = new Size(175, 23);
            lblTotalSales.TabIndex = 17;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 29, 22);
            ClientSize = new Size(804, 461);
            Controls.Add(lblTotalSales);
            Controls.Add(labelPrice);
            Controls.Add(LabelName);
            Controls.Add(labelID);
            Controls.Add(btnUpdatePrice);
            Controls.Add(btnDeleteItem);
            Controls.Add(btnTotalSales);
            Controls.Add(btnResetMenu);
            Controls.Add(btnLogout);
            Controls.Add(btnAddItem);
            Controls.Add(txtItemPrice);
            Controls.Add(txtItemName);
            Controls.Add(txtItemId);
            Controls.Add(adminMenuTable);
            Controls.Add(btnLogin);
            Controls.Add(txtAdminPass);
            Controls.Add(txtAdminUser);
            Controls.Add(label1);
            ForeColor = Color.FromArgb(250, 243, 224);
            KeyPreview = true;
            Name = "AdminForm";
            Text = "Admin Panel";
            Load += AdminForm_Load;
            KeyDown += AdminForm_KeyDown;
            ((System.ComponentModel.ISupportInitialize)adminMenuTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAdminUser;
        private TextBox txtAdminPass;
        private Button btnLogin;
        private DataGridView adminMenuTable;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPrice;
        private TextBox txtItemId;
        private TextBox txtItemName;
        private TextBox txtItemPrice;
        private Button btnAddItem;
        private Button btnLogout;
        private Button btnResetMenu;
        private Button btnTotalSales;
        private Button btnDeleteItem;
        private Button btnUpdatePrice;
        private Label labelID;
        private Label LabelName;
        private Label labelPrice;
        private TextBox lblTotalSales;
    }
}