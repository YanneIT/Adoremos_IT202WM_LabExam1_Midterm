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
    public partial class Example1 : Form
    {
        double pizzaPrice = 0;
        double bundlePrice = 0;
        public Example1()
        {
            InitializeComponent();
        }

        private void Example1_Load(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            txtPrice.Text = "550.00";
            pizzaPrice = 550.00;
            picOrderImage.Image = picPizza1.Image;
            txtQuantity.Focus();
        }
        private void CalculateBundles()
        {
            bundlePrice = 0;

            // Food Bundles A
            if (chkFriedChicken10.Checked) bundlePrice += 450.00;
            if (chkFriesLarge.Checked) bundlePrice += 120.00;
            if (chkCoke15.Checked) bundlePrice += 80.00;
            if (chkSpecialA.Checked) bundlePrice += 200.00;

            // Food Bundles B
            if (chkFriedChicken6.Checked) bundlePrice += 300.00;
            if (chkPesto.Checked) bundlePrice += 250.00;
            if (chkCokeB.Checked) bundlePrice += 80.00;
            if (chkSpecialB.Checked) bundlePrice += 200.00;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                CalculateBundles();

                double qty = Convert.ToDouble(txtQuantity.Text);
                double discountRate = 0;

                double subtotal = (pizzaPrice * qty) + bundlePrice;

                double finalAmount = subtotal;

                txtDiscountedAmount.Text = finalAmount.ToString("N2");
                txtTotalQuantity.Text = qty.ToString();
            }
            catch
            {
                MessageBox.Show("Please enter a valid quantity.");
            }
        }

        private void txtCashGiven_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double total = Convert.ToDouble(txtDiscountedAmount.Text);
                double cash = Convert.ToDouble(txtCashGiven.Text);

                if (cash >= total)
                {
                    txtChange.Text = (cash - total).ToString("N2");
                }
            }
            catch { /* Ignore errors while typing */ }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Clear Textboxes
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDiscountAmount.Clear();
            txtDiscountedAmount.Clear();
            txtTotalQuantity.Clear();
            txtCashGiven.Clear();
            txtChange.Clear();
            picOrderImage.Image = null;

            // Uncheck all Checkboxes
            foreach (Control c in this.Controls)
            {
                if (c is CheckBox) ((CheckBox)c).Checked = false;
                if (c is GroupBox)
                {
                    foreach (Control gc in c.Controls)
                    {
                        if (gc is CheckBox) ((CheckBox)gc).Checked = false;
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDiscountAmount.Clear();
            txtDiscountedAmount.Clear();

            if (picOrderImage.Image != null)
            {
                picOrderImage.Image = null;
            }
            chkFriedChicken10.Checked = false;
            chkFriesLarge.Checked = false;
            chkCoke15.Checked = false;
            chkSpecialA.Checked = false;

            chkFriedChicken6.Checked = false;
            chkPesto.Checked = false;
            chkCokeB.Checked = false;
            chkSpecialB.Checked = false;

            pizzaPrice = 0;
            bundlePrice = 0;

            txtQuantity.Focus();
            foreach (Control c in this.Controls)
            {
                if (c is CheckBox)
                {
                    ((CheckBox)c).Checked = false;
                }
                if (c is GroupBox)
                {
                    foreach (Control gc in c.Controls)
                    {
                        if (gc is CheckBox) ((CheckBox)gc).Checked = false;
                    }
                }

            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "600.00";
            pizzaPrice = 600.00;
            picOrderImage.Image = picPizza2.Image;
            txtQuantity.Focus();
        }

        private void picPizza3_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "500.00";
            pizzaPrice = 500.00;
            picOrderImage.Image = picPizza3.Image;
            txtQuantity.Focus();
        }

        private void picPizza4_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "500.00";
            pizzaPrice = 500.00;
            picOrderImage.Image = picPizza3.Image;
            txtQuantity.Focus();
        }

        private void picPizza5_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "700.00";
            pizzaPrice = 700.00;
            picOrderImage.Image = picPizza5.Image;
            txtQuantity.Focus();
        }

        private void picPizza6_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "600.00";
            pizzaPrice = 600.00;
            picOrderImage.Image = picPizza6.Image;
            txtQuantity.Focus();
        }

        private void picPizza7_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "550.00";
            pizzaPrice = 550.00;
            picOrderImage.Image = picPizza7.Image;
            txtQuantity.Focus();
        }

        private void picPizza8_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "700.00";
            pizzaPrice = 700.00;
            picOrderImage.Image = picPizza8.Image;
            txtQuantity.Focus();
        }

        private void picPizza9_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "500.00";
            pizzaPrice = 500.00;
            picOrderImage.Image = picPizza9.Image;
            txtQuantity.Focus();
        }

        private void picPizza10_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "700.00";
            pizzaPrice = 700.00;
            picOrderImage.Image = picPizza10.Image;
            txtQuantity.Focus();
        }

        private void picPizza11_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "500.00";
            pizzaPrice = 500.00;
            picOrderImage.Image = picPizza11.Image;
            txtQuantity.Focus();
        }

        private void picPizza12_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "700.00";
            pizzaPrice = 700.00;
            picOrderImage.Image = picPizza12.Image;
            txtQuantity.Focus();
        }

        private void picPizza13_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "600.00";
            pizzaPrice = 600.00;
            picOrderImage.Image = picPizza13.Image;
            txtQuantity.Focus();
        }

        private void picPizza14_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "700.00";
            pizzaPrice = 700.00;
            picOrderImage.Image = picPizza14.Image;
            txtQuantity.Focus();
        }

        private void picPizza15_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "550.00";
            pizzaPrice = 550.00;
            picOrderImage.Image = picPizza15.Image;
            txtQuantity.Focus();
        }

        private void picPizza16_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "700.00";
            pizzaPrice = 700.00;
            picOrderImage.Image = picPizza16.Image;
            txtQuantity.Focus();
        }

        private void picPizza17_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "550.00";
            pizzaPrice = 550.00;
            picOrderImage.Image = picPizza17.Image;
            txtQuantity.Focus();
        }

        private void picPizza18_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "600.00";
            pizzaPrice = 600.00;
            picOrderImage.Image = picPizza18.Image;
            txtQuantity.Focus();
        }

        private void picPizza19_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "700.00";
            pizzaPrice = 700.00;
            picOrderImage.Image = picPizza19.Image;
            txtQuantity.Focus();
        }

        private void picPizza20_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "600.00";
            pizzaPrice = 600.00;
            picOrderImage.Image = picPizza20.Image;
            txtQuantity.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string receipt = "--- 4JEE FOODS ORDER ---\n";
            receipt += "Price: " + txtPrice.Text + "\n";
            receipt += "Total Qty: " + txtTotalQuantity.Text + "\n";
            receipt += "Total Amount: " + txtDiscountedAmount.Text + "\n";
            receipt += "------------------------\n";
            receipt += "Thank you for ordering!";

            MessageBox.Show(receipt, "Transaction Summary");
        }

        private void rbBundleA_CheckedChanged_1(object sender, EventArgs e)
        {
            if (rbBundleA.Checked)
            {
                grpBundleA.Enabled = true;  // Enable the top group
                grpBundleB.Enabled = false; // Disable the bottom group
                                            // Uncheck everything in B so it doesn't add to the price
                chkFriedChicken6.Checked = false;
                chkPesto.Checked = false;
                chkCokeB.Checked = false;
                chkSpecialB.Checked = false;
            }
        }

        private void rbBundleB_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBundleB.Checked)
            {
                grpBundleA.Enabled = false; // Lock Group A
                grpBundleB.Enabled = true;  // Unlock Group B

                // Uncheck everything in A so the price doesn't stack incorrectly
                chkFriedChicken10.Checked = false;
                chkFriesLarge.Checked = false;
                chkCoke15.Checked = false;
                chkSpecialA.Checked = false;
            }
        }
    }
}