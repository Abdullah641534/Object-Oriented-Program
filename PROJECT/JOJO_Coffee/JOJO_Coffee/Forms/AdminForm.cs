using JOJO_Coffee.Admin;
using JOJO_Coffee.Bill;
using JOJO_Coffee.Menu;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JOJO_Coffee.Forms
{
    public partial class AdminForm : Form
    {
        string menuFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "menu.txt");
        string salesFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sales.txt");
        private AdminService _adminService;
        private MenuService _menuService;
        private BillService _billService;
        public AdminForm()
        {
            InitializeComponent();
            _adminService = new AdminService(new AdminRepo());
            _menuService = new MenuService(new MenuRepo());
            _billService = new BillService(new BillRepo());
            this.KeyPreview = true;
            this.KeyDown -= AdminForm_KeyDown;
            this.KeyDown += AdminForm_KeyDown;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            var cellBack = System.Drawing.Color.FromArgb(66, 44, 34);
            var cellFore = System.Drawing.Color.FromArgb(250, 243, 224);
            var selBack = System.Drawing.Color.FromArgb(212, 163, 115);
            var selFore = System.Drawing.Color.FromArgb(44, 29, 22);

            adminMenuTable.DefaultCellStyle.BackColor = cellBack;
            adminMenuTable.DefaultCellStyle.ForeColor = cellFore;
            adminMenuTable.DefaultCellStyle.SelectionBackColor = selBack;
            adminMenuTable.DefaultCellStyle.SelectionForeColor = selFore;

            adminMenuTable.RowsDefaultCellStyle.BackColor = cellBack;
            adminMenuTable.RowsDefaultCellStyle.ForeColor = cellFore;
            adminMenuTable.RowsDefaultCellStyle.SelectionBackColor = selBack;
            adminMenuTable.RowsDefaultCellStyle.SelectionForeColor = selFore;

            foreach (DataGridViewColumn col in adminMenuTable.Columns)
            {
                col.DefaultCellStyle.BackColor = cellBack;
                col.DefaultCellStyle.ForeColor = cellFore;
            }

            adminMenuTable.EnableHeadersVisualStyles = false;
            adminMenuTable.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(44, 29, 22);
            adminMenuTable.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(212, 163, 115);
            SetAdminControlsEnabled(false);
            LoadMenuToTable();
            lblTotalSales.Text = "Total Sales: " + _billService.CurrentBill.TotalSales;
            if (File.Exists(menuFile))
            {
                string[] lines = File.ReadAllLines(menuFile);
                adminMenuTable.Rows.Clear();
                int id = 1;

                for (int i = 0; i + 1 < lines.Length; i += 2)
                {
                    adminMenuTable.Rows.Add(id++, lines[i], lines[i + 1]);
                }
            }

            if (File.Exists(salesFile))
            {
                lblTotalSales.Text = "Total Sales: " + File.ReadAllText(salesFile).Trim();
            }
        }
        private void SetAdminControlsEnabled(bool state)
        {
            adminMenuTable.Enabled = state;
            btnAddItem.Enabled = state;
            btnUpdatePrice.Enabled = state;
            btnDeleteItem.Enabled = state;
            btnTotalSales.Enabled = state;
            btnResetMenu.Enabled = state;
        }
        private void LoadMenuToTable()
        {
            adminMenuTable.Rows.Clear();
            var items = _menuService.GetAllItems();
            for (int i = 0; i < items.Count; i++)
            {
                adminMenuTable.Rows.Add(items[i].Id, items[i].ItemName, items[i].Price);
            }
        }

        private void adminMenuTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtItemId.Text = adminMenuTable.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtItemName.Text = adminMenuTable.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtItemPrice.Text = adminMenuTable.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtAdminPass.Text, out int pass) && _adminService.CheckLogin(txtAdminUser.Text, pass))
            {
                SetAdminControlsEnabled(true);
                MessageBox.Show("Admin Login Successful!");
            }
            else
            {
                MessageBox.Show("Invalid Login!");
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtItemName.Text) && int.TryParse(txtItemPrice.Text, out int price))
            {
                _menuService.AddItem(txtItemName.Text, price);
                LoadMenuToTable();
                MessageBox.Show("Item Added Successfully!");
                txtItemId.Focus();
                txtItemId.SelectAll();
                File.AppendAllText(menuFile, txtItemName.Text.Trim() + Environment.NewLine + txtItemPrice.Text.Trim() + Environment.NewLine);
            }
        }

        private void btnUpdatePrice_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtItemId.Text, out int id) && int.TryParse(txtItemPrice.Text, out int price))
            {
                _menuService.UpdatePrice(id, price);
                LoadMenuToTable();
                MessageBox.Show("Price Updated!");
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtItemId.Text, out int id))
            {
                _menuService.DeleteItem(id);
                LoadMenuToTable();
                MessageBox.Show("Item Deleted!");
            }
        }

        private void btnTotalSales_Click(object sender, EventArgs e)
        {
            lblTotalSales.Text = "Total Sales: " + _billService.CurrentBill.TotalSales;
            File.WriteAllText(salesFile, _billService.CurrentBill.TotalSales.ToString());
        }

        private void btnResetMenu_Click(object sender, EventArgs e)
        {
            _menuService.ResetMenu();
            LoadMenuToTable();
            MessageBox.Show("Menu Reset Done!");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void SaveTableToFile()
        {
            var lines = new System.Collections.Generic.List<string>();
            foreach (DataGridViewRow row in adminMenuTable.Rows)
            {
                if (!row.IsNewRow && row.Cells[1].Value != null && row.Cells[2].Value != null)
                {
                    lines.Add(row.Cells[1].Value.ToString());
                    lines.Add(row.Cells[2].Value.ToString());
                }
            }
            File.WriteAllLines(menuFile, lines);
        }

        private void AdminForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && (this.ActiveControl == txtAdminUser || this.ActiveControl == txtAdminPass))
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnLogin.PerformClick();
                return;
            }

            if (e.KeyCode == Keys.Enter && (this.ActiveControl == txtItemId || this.ActiveControl == txtItemName || this.ActiveControl == txtItemPrice))
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnAddItem.PerformClick();
                return;
            }

            if (this.ActiveControl is TextBox)
                return;

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnAddItem.PerformClick();
            }
            else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnAddItem.PerformClick();
            }
            else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnUpdatePrice.PerformClick();
            }
            else if (e.KeyCode == Keys.D4 || e.KeyCode == Keys.NumPad4)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnDeleteItem.PerformClick();
            }
            else if (e.KeyCode == Keys.D5 || e.KeyCode == Keys.NumPad5)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnTotalSales.PerformClick();
            }
            else if (e.KeyCode == Keys.D6 || e.KeyCode == Keys.NumPad6)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnResetMenu.PerformClick();
            }
            else if (e.KeyCode == Keys.D7 || e.KeyCode == Keys.NumPad7)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnLogout.PerformClick();
            }
        }
    }
}
