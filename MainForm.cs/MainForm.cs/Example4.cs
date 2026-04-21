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
    public partial class Example4 : Form
    {
        double currentPrice = 0;
        public Example4()
        {
            InitializeComponent();
        }

        private void Example4_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 1";
            txtPrice.Text = "550.00";
            currentPrice = 550.00;
            txtItemName.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text) || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please select an item and enter a quantity.");
                return; 
            }

            try
            {
                double qty = Convert.ToDouble(txtQuantity.Text);
                double price = Convert.ToDouble(txtPrice.Text);
                double amountPaid = qty * price;

                txtAmountPaid.Text = amountPaid.ToString("N2");

                if (!string.IsNullOrWhiteSpace(txtCashGiven.Text))
                {
                    double cash = Convert.ToDouble(txtCashGiven.Text);
                    txtChange.Text = (cash - amountPaid).ToString("N2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: Please enter valid numbers for Quantity and Cash.");
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double amountToPay = Convert.ToDouble(txtAmountPaid.Text);
                double cash = Convert.ToDouble(txtCashGiven.Text);

                if (cash >= amountToPay)
                {
                    double change = cash - amountToPay;
                    txtChange.Text = change.ToString("N2");
                }
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers for amount paid and cash given.");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtItemName.Clear();
            txtItemName.Clear();
            txtAmountPaid.Clear();
            txtCashGiven.Clear();
            txtPrice.Clear();
            txtChange.Clear();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 2";
            txtPrice.Text = "600.00";
            currentPrice = 600.00;
            txtQuantity.Focus();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 3";
            txtPrice.Text = "500.00";
            currentPrice = 500.00;
            txtQuantity.Focus();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 4";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 5";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 6";
            txtPrice.Text = "600.00";
            currentPrice = 600.00;
            txtQuantity.Focus();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 7";
            txtPrice.Text = "550.00";
            currentPrice = 550.00;
            txtQuantity.Focus();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 8";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 9";
            txtPrice.Text = "500.00";
            currentPrice = 500.00;
            txtQuantity.Focus();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 10";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 11";
            txtPrice.Text = "500.00";
            currentPrice = 500.00;
            txtQuantity.Focus();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 12";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 13";
            txtPrice.Text = "600.00";
            currentPrice = 600.00;
            txtQuantity.Focus();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 14";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void txtCashRendered_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 15";
            txtPrice.Text = "550.00";
            currentPrice = 550.00;
            txtQuantity.Focus();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 16";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 17";
            txtPrice.Text = "550.00";
            currentPrice = 550.00;
            txtQuantity.Focus();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 18";
            txtPrice.Text = "600.00";
            currentPrice = 600.00;
            txtQuantity.Focus();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 19";
            txtPrice.Text = "700.00";
            currentPrice = 700.00;
            txtQuantity.Focus();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            txtItemName.Text = "Pizza 20";
            txtPrice.Text = "600.00";
            currentPrice = 600.00;
            txtQuantity.Focus();
        }
    }
}
