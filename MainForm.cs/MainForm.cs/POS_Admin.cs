using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainForm.cs
{
    public partial class POS_Admin : Form
    {
        string selectedPizzaName = "";
        double selectedPizzaPrice = 0;
        public POS_Admin()
        {
            InitializeComponent();
        }

        private void POS_Admin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbStockID.Text == "1")
            {
                txtName1.Text = "Pepperoni";
                txtPrice1.Text = "550.00";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Stock and Price Updated Successfully!", "Admin Update");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete this item?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                txtName1.Clear();
                txtPrice1.Clear();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
