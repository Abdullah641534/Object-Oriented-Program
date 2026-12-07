namespace JOJO_Coffee.Forms
{
    partial class UserForm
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
            menuTable = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            lblSelectedId = new Label();
            lblSelectedName = new Label();
            lblSelectedPrice = new Label();
            lblSingleTotal = new Label();
            txtQty = new TextBox();
            txtSearch = new TextBox();
            lblTotalBill = new Label();
            lblDiscount = new Label();
            lblFinalBill = new Label();
            btnDiscount = new Button();
            btnLogout = new Button();
            btnOrderItem = new Button();
            btnClearBill = new Button();
            btnSearch = new Button();
            label1 = new Label();
            labelid = new Label();
            labelprice = new Label();
            labeltotal = new Label();
            ((System.ComponentModel.ISupportInitialize)menuTable).BeginInit();
            SuspendLayout();
            // 
            // menuTable
            // 
            menuTable.AllowUserToAddRows = false;
            menuTable.BackgroundColor = Color.FromArgb(66, 44, 34);
            menuTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            menuTable.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colPrice });
            menuTable.GridColor = Color.FromArgb(212, 163, 115);
            menuTable.Location = new Point(20, 50);
            menuTable.MultiSelect = false;
            menuTable.Name = "menuTable";
            menuTable.RowHeadersVisible = false;
            menuTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            menuTable.Size = new Size(300, 380);
            menuTable.TabIndex = 0;
            menuTable.CellClick += menuTable_CellClick;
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
            // lblSelectedId
            // 
            lblSelectedId.AutoSize = true;
            lblSelectedId.ForeColor = Color.FromArgb(212, 163, 115);
            lblSelectedId.Location = new Point(430, 55);
            lblSelectedId.Name = "lblSelectedId";
            lblSelectedId.Size = new Size(13, 15);
            lblSelectedId.TabIndex = 1;
            lblSelectedId.Text = "0";
            // 
            // lblSelectedName
            // 
            lblSelectedName.AutoSize = true;
            lblSelectedName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectedName.Location = new Point(430, 85);
            lblSelectedName.Name = "lblSelectedName";
            lblSelectedName.Size = new Size(108, 20);
            lblSelectedName.TabIndex = 2;
            lblSelectedName.Text = "Select an Item";
            // 
            // lblSelectedPrice
            // 
            lblSelectedPrice.AutoSize = true;
            lblSelectedPrice.Location = new Point(430, 115);
            lblSelectedPrice.Name = "lblSelectedPrice";
            lblSelectedPrice.Size = new Size(13, 15);
            lblSelectedPrice.TabIndex = 3;
            lblSelectedPrice.Text = "0";
            // 
            // lblSingleTotal
            // 
            lblSingleTotal.AutoSize = true;
            lblSingleTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSingleTotal.ForeColor = Color.FromArgb(212, 163, 115);
            lblSingleTotal.Location = new Point(430, 185);
            lblSingleTotal.Name = "lblSingleTotal";
            lblSingleTotal.Size = new Size(15, 17);
            lblSingleTotal.TabIndex = 4;
            lblSingleTotal.Text = "0";
            // 
            // txtQty
            // 
            txtQty.BackColor = Color.FromArgb(66, 44, 34);
            txtQty.ForeColor = Color.FromArgb(250, 243, 224);
            txtQty.Location = new Point(430, 148);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(90, 23);
            txtQty.TabIndex = 5;
            txtQty.Text = "1";
            txtQty.TextChanged += txtQty_TextChanged;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(66, 44, 34);
            txtSearch.ForeColor = Color.FromArgb(250, 243, 224);
            txtSearch.Location = new Point(340, 225);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(180, 23);
            txtSearch.TabIndex = 6;
            // 
            // lblTotalBill
            // 
            lblTotalBill.AutoSize = true;
            lblTotalBill.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBill.Location = new Point(340, 275);
            lblTotalBill.Name = "lblTotalBill";
            lblTotalBill.Size = new Size(78, 17);
            lblTotalBill.TabIndex = 7;
            lblTotalBill.Text = "Total Bill: 0";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.ForeColor = Color.FromArgb(212, 163, 115);
            lblDiscount.Location = new Point(505, 305);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(66, 15);
            lblDiscount.TabIndex = 8;
            lblDiscount.Text = "Discount: 0";
            // 
            // lblFinalBill
            // 
            lblFinalBill.AutoSize = true;
            lblFinalBill.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFinalBill.Location = new Point(505, 327);
            lblFinalBill.Name = "lblFinalBill";
            lblFinalBill.Size = new Size(77, 17);
            lblFinalBill.TabIndex = 9;
            lblFinalBill.Text = "Final Bill: 0";
            // 
            // btnDiscount
            // 
            btnDiscount.BackColor = Color.FromArgb(212, 163, 115);
            btnDiscount.Cursor = Cursors.Hand;
            btnDiscount.FlatStyle = FlatStyle.Flat;
            btnDiscount.ForeColor = Color.FromArgb(44, 29, 22);
            btnDiscount.Location = new Point(340, 305);
            btnDiscount.Name = "btnDiscount";
            btnDiscount.Size = new Size(150, 34);
            btnDiscount.TabIndex = 10;
            btnDiscount.Text = "5. Discount";
            btnDiscount.UseVisualStyleBackColor = false;
            btnDiscount.Click += btnDiscount_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(166, 58, 58);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(540, 396);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(170, 34);
            btnLogout.TabIndex = 11;
            btnLogout.Text = "8. Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnOrderItem
            // 
            btnOrderItem.BackColor = Color.FromArgb(107, 142, 78);
            btnOrderItem.Cursor = Cursors.Hand;
            btnOrderItem.FlatStyle = FlatStyle.Flat;
            btnOrderItem.Location = new Point(540, 146);
            btnOrderItem.Name = "btnOrderItem";
            btnOrderItem.Size = new Size(170, 34);
            btnOrderItem.TabIndex = 12;
            btnOrderItem.Text = "2. Order Item";
            btnOrderItem.UseVisualStyleBackColor = false;
            btnOrderItem.Click += btnOrderItem_Click;
            // 
            // btnClearBill
            // 
            btnClearBill.BackColor = Color.FromArgb(107, 142, 78);
            btnClearBill.Cursor = Cursors.Hand;
            btnClearBill.FlatStyle = FlatStyle.Flat;
            btnClearBill.Location = new Point(340, 355);
            btnClearBill.Name = "btnClearBill";
            btnClearBill.Size = new Size(150, 34);
            btnClearBill.TabIndex = 13;
            btnClearBill.Text = "7. Clear Bill";
            btnClearBill.UseVisualStyleBackColor = false;
            btnClearBill.Click += btnClearBill_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(66, 44, 34);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.FromArgb(212, 163, 115);
            btnSearch.Location = new Point(540, 223);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(170, 34);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "6. Search Item";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(212, 163, 115);
            label1.Location = new Point(46, 9);
            label1.Name = "label1";
            label1.Size = new Size(211, 25);
            label1.TabIndex = 15;
            label1.Text = "=== USER PANEL ===";
            // 
            // labelid
            // 
            labelid.AutoSize = true;
            labelid.Location = new Point(406, 55);
            labelid.Name = "labelid";
            labelid.Size = new Size(18, 15);
            labelid.TabIndex = 16;
            labelid.Text = "ID";
            // 
            // labelprice
            // 
            labelprice.AutoSize = true;
            labelprice.Location = new Point(391, 115);
            labelprice.Name = "labelprice";
            labelprice.Size = new Size(33, 15);
            labelprice.TabIndex = 17;
            labelprice.Text = "Price";
            // 
            // labeltotal
            // 
            labeltotal.AutoSize = true;
            labeltotal.Location = new Point(392, 187);
            labeltotal.Name = "labeltotal";
            labeltotal.Size = new Size(32, 15);
            labeltotal.TabIndex = 18;
            labeltotal.Text = "Total";
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(44, 29, 22);
            ClientSize = new Size(744, 441);
            Controls.Add(labeltotal);
            Controls.Add(labelprice);
            Controls.Add(labelid);
            Controls.Add(label1);
            Controls.Add(btnSearch);
            Controls.Add(btnClearBill);
            Controls.Add(btnOrderItem);
            Controls.Add(btnLogout);
            Controls.Add(btnDiscount);
            Controls.Add(lblFinalBill);
            Controls.Add(lblDiscount);
            Controls.Add(lblTotalBill);
            Controls.Add(txtSearch);
            Controls.Add(txtQty);
            Controls.Add(lblSingleTotal);
            Controls.Add(lblSelectedPrice);
            Controls.Add(lblSelectedName);
            Controls.Add(lblSelectedId);
            Controls.Add(menuTable);
            ForeColor = Color.FromArgb(250, 243, 224);
            KeyPreview = true;
            Name = "UserForm";
            Text = "UserForm";
            Load += UserForm_Load;
            KeyDown += UserForm_KeyDown;
            ((System.ComponentModel.ISupportInitialize)menuTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView menuTable;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPrice;
        private Label lblSelectedId;
        private Label lblSelectedName;
        private Label lblSelectedPrice;
        private Label lblSingleTotal;
        private TextBox txtQty;
        private TextBox txtSearch;
        private Label lblTotalBill;
        private Label lblDiscount;
        private Label lblFinalBill;
        private Button btnDiscount;
        private Button btnLogout;
        private Button btnOrderItem;
        private Button btnClearBill;
        private Button btnSearch;
        private Label label1;
        private Label labelid;
        private Label labelprice;
        private Label labeltotal;
    }
}