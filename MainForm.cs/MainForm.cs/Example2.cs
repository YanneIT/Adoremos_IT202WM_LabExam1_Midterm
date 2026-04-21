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
    public partial class Example2 : Form
    {
        double runningTotalQty = 0;
        double runningTotalDiscount = 0;
        double runningTotalAmount = 0;
        public Example2()
        {
            InitializeComponent();
        }

        private void Example2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double quantity = Convert.ToDouble(txtQuantity.Text);
                double price = Convert.ToDouble(txtPrice.Text);
                double subtotal = quantity * price;
                double discountRate = 0;

                if (rbSenior.Checked) discountRate = 0.20; 
                else if (rbDiscCard.Checked) discountRate = 0.10; 
                else if (rbEmployee.Checked) discountRate = 0.15; 
                else discountRate = 0;

                double discountAmount = subtotal * discountRate;
                double discountedAmount = subtotal - discountAmount;

                txtDiscountAmount.Text = discountAmount.ToString("N2");
                txtDiscountedAmount.Text = discountedAmount.ToString("N2");

                runningTotalQty += quantity;
                runningTotalDiscount += discountAmount;
                runningTotalAmount += discountedAmount;

                txtTotalQuantity.Text = runningTotalQty.ToString();
                txtTotalDiscountGiven.Text = runningTotalDiscount.ToString("N2");
                txtTotalDiscountedAmount.Text = runningTotalAmount.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "1";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "2";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "3";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "4";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "5";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "6";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "7";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "8";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            txtCashRender.Text += "9";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                double cash = Convert.ToDouble(txtCashRender.Text);
                double totalToPay = Convert.ToDouble(txtTotalDiscountedAmount.Text);

                if (cash >= totalToPay)
                {
                    double change = cash - totalToPay;
                    txtChange.Text = change.ToString("N2");
                }
                else
                {
                    MessageBox.Show("Insufficient Cash!");
                }
            }
            catch { MessageBox.Show("Enter cash amount first."); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtItemName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            txtDiscountAmount.Clear();
            txtDiscountedAmount.Clear();
            rbNoDiscount.Checked = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
            txtTotalQuantity.Clear();
            txtTotalDiscountGiven.Clear();
            txtTotalDiscountedAmount.Clear();
            txtCashRender.Clear();
            txtChange.Clear();
            runningTotalQty = 0;
            runningTotalDiscount = 0;
            runningTotalAmount = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCashRender_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
