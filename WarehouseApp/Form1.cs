using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WarehouseApp
{
    public partial class Form1 : Form
    {
        List<StockItem> items = new List<StockItem>();
        List<StockItem> filtered = new List<StockItem>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboCat.Items.AddRange(new string[] { "Еда", "Одежда", "Техника", "Быт" });
            comboCat.SelectedIndex = 0;

            ApplyFilter();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            items.Add(new StockItem
            {
                Name = txtName.Text,
                Quantity = (int)numQty.Value,
                Category = comboCat.Text
            });

            ApplyFilter();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        void ApplyFilter()
        {
            string s = txtSearch.Text.ToLower();

            filtered = items
                .Where(x => (x.Name ?? "").ToLower().Contains(s))
                .ToList();

            RefreshList();
        }

        void RefreshList()
        {
            list.Items.Clear();

            foreach (var i in filtered)
                list.Items.Add(i);

            lblTotal.Text = "Всего: " + items.Sum(x => x.Quantity);
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (list.SelectedIndex < 0) return;

            var item = filtered[list.SelectedIndex];
            item.Quantity++;

            ApplyFilter();
            Check(item);
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (list.SelectedIndex < 0) return;

            var item = filtered[list.SelectedIndex];

            if (item.Quantity > 0)
                item.Quantity--;

            ApplyFilter();
            Check(item);
        }

        private void btnLow_Click(object sender, EventArgs e)
        {
            filtered = items.Where(x => x.Quantity < 3).ToList();
            RefreshList();
        }

        void Check(StockItem item)
        {
            if (item.Quantity < 5)
            {
                lblWarning.Text = "СРОЧНО ТРЕБУЕТСЯ ЗАКУПКА!";
                lblWarning.ForeColor = Color.Red;
            }
            else
            {
                lblWarning.Text = "";
            }
        }
    }
}