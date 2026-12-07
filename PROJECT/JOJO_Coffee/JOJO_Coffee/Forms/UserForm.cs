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
    public partial class UserForm : Form
    {
        string salesFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sales.txt");
        private MenuService _menuService;
        private BillService _billService;
        public UserForm()
        {
            InitializeComponent();
            _menuService = new MenuService(new MenuRepo());
            _billService = new BillService(new BillRepo());
            this.KeyPreview = true;
            this.KeyDown -= UserForm_KeyDown;
            this.KeyDown += UserForm_KeyDown;
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            menuTable.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(66, 44, 34);
            menuTable.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(250, 243, 224);

            menuTable.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(212, 163, 115);
            menuTable.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 29, 22);

            menuTable.EnableHeadersVisualStyles = false;
            menuTable.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(44, 29, 22);
            menuTable.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(212, 163, 115);

            LoadMenuToTable();
            RefreshBillLabels();
        }
        private void LoadMenuToTable()
        {
            menuTable.Rows.Clear();
            var items = _menuService.GetAllItems();
            for (int i = 0; i < items.Count; i++)
            {
                menuTable.Rows.Add(items[i].Id, items[i].ItemName, items[i].Price);
            }
        }

        private void menuTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                lblSelectedId.Text = menuTable.Rows[e.RowIndex].Cells[0].Value.ToString();
                lblSelectedName.Text = menuTable.Rows[e.RowIndex].Cells[1].Value.ToString();
                lblSelectedPrice.Text = menuTable.Rows[e.RowIndex].Cells[2].Value.ToString();
                CalculateSingleTotal();
            }
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            CalculateSingleTotal();
        }
        private void CalculateSingleTotal()
        {
            if (int.TryParse(lblSelectedPrice.Text, out int price) && int.TryParse(txtQty.Text, out int qty))
            {
                int singleTotal = price * qty;
                lblSingleTotal.Text = singleTotal.ToString();

                double previousSales = 0;
                if (File.Exists(salesFile))
                {
                    double.TryParse(File.ReadAllText(salesFile).Trim(), out previousSales);
                }

                File.WriteAllText(salesFile, (previousSales + singleTotal).ToString());
            }
            else
            {
                lblSingleTotal.Text = "0";
            }
        }

        private void btnOrderItem_Click(object sender, EventArgs e)
        {
            if (int.TryParse(lblSelectedId.Text, out int id) && int.TryParse(txtQty.Text, out int qty) && qty > 0)
            {
                MenuModel item = _menuService.GetItemById(id);
                if (item != null)
                {
                    _billService.AddToBill(item.Price, qty);
                    RefreshBillLabels();
                    MessageBox.Show("Item added to bill!");
                }
            }
            else
            {
                MessageBox.Show("Select an item and enter valid quantity!");
            }
            txtQty.Focus();
            txtQty.SelectAll();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            MenuModel item = _menuService.SearchItem(txtSearch.Text);
            if (item != null)
            {
                MessageBox.Show("Found: " + item.ItemName + " - Price: " + item.Price);
            }
            else
            {
                MessageBox.Show("Item not found!");
            }
        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {
            float discount = _billService.CurrentBill.CalculateDiscount();
            float final = _billService.CurrentBill.GetFinalBill();
            lblDiscount.Text = "Discount: " + discount;
            lblFinalBill.Text = "Final Bill: " + final;
        }

        private void btnClearBill_Click(object sender, EventArgs e)
        {
            _billService.ClearBill();
            RefreshBillLabels();
            MessageBox.Show("Bill Cleared!");
        }
        private void RefreshBillLabels()
        {
            lblTotalBill.Text = "Total Bill: " + _billService.CurrentBill.TotalAmount;
            lblDiscount.Text = "Discount: " + _billService.CurrentBill.CalculateDiscount();
            lblFinalBill.Text = "Final Bill: " + _billService.CurrentBill.GetFinalBill();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UserForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.ActiveControl == txtSearch)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnSearch.PerformClick();
                return;
            }

            if (e.KeyCode == Keys.Enter && this.ActiveControl == txtQty)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnOrderItem.PerformClick();
                return;
            }

            if (this.ActiveControl is TextBox)
                return;

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnOrderItem.PerformClick();
            }
            else if (e.KeyCode == Keys.D5 || e.KeyCode == Keys.NumPad5)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnDiscount.PerformClick();
            }
            else if (e.KeyCode == Keys.D6 || e.KeyCode == Keys.NumPad6)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnSearch.PerformClick();
            }
            else if (e.KeyCode == Keys.D7 || e.KeyCode == Keys.NumPad7)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnClearBill.PerformClick();
            }
            else if (e.KeyCode == Keys.D8 || e.KeyCode == Keys.NumPad8)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnLogout.PerformClick();
            }
        }
    }
}
