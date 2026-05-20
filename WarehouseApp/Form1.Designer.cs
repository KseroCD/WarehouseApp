namespace WarehouseApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.comboCat = new System.Windows.Forms.ComboBox();
            this.list = new System.Windows.Forms.ListBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnLow = new System.Windows.Forms.Button();

            this.lblTotal = new System.Windows.Forms.Label();
            this.lblWarning = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            this.SuspendLayout();

            this.txtName.Location = new System.Drawing.Point(20, 20);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(160, 23);

            this.txtSearch.Location = new System.Drawing.Point(220, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 23);

            this.numQty.Location = new System.Drawing.Point(20, 60);
            this.numQty.Name = "numQty";
            this.numQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.comboCat.Location = new System.Drawing.Point(20, 100);
            this.comboCat.Name = "comboCat";
            this.comboCat.Size = new System.Drawing.Size(160, 23);

            this.list.Location = new System.Drawing.Point(220, 60);
            this.list.Name = "list";
            this.list.Size = new System.Drawing.Size(320, 200);

            this.btnAdd.Location = new System.Drawing.Point(20, 140);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(160, 30);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;

            this.btnPlus.Location = new System.Drawing.Point(560, 60);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(45, 30);
            this.btnPlus.Text = "+";
            this.btnPlus.UseVisualStyleBackColor = true;

            this.btnMinus.Location = new System.Drawing.Point(560, 100);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(45, 30);
            this.btnMinus.Text = "-";
            this.btnMinus.UseVisualStyleBackColor = true;

            this.btnLow.Location = new System.Drawing.Point(220, 270);
            this.btnLow.Name = "btnLow";
            this.btnLow.Size = new System.Drawing.Size(140, 30);
            this.btnLow.Text = "Дефицит (<3)";
            this.btnLow.UseVisualStyleBackColor = true;

            this.lblTotal.Location = new System.Drawing.Point(20, 200);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(200, 23);
            this.lblTotal.Text = "Всего: 0";

            this.lblWarning.Location = new System.Drawing.Point(20, 240);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(400, 23);

            this.ClientSize = new System.Drawing.Size(650, 330);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.comboCat);
            this.Controls.Add(this.list);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnPlus);
            this.Controls.Add(this.btnMinus);
            this.Controls.Add(this.btnLow);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblWarning);

            this.Name = "Form1";
            this.Text = "Склад товаров";

            this.Load += new System.EventHandler(this.Form1_Load);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnPlus.Click += new System.EventHandler(this.btnPlus_Click);
            this.btnMinus.Click += new System.EventHandler(this.btnMinus_Click);
            this.btnLow.Click += new System.EventHandler(this.btnLow_Click);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.ComboBox comboCat;
        private System.Windows.Forms.ListBox list;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnLow;

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblWarning;
    }
}