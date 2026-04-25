using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wakabayashi_IT202WMT_LabExam2_Midterm
{
    public partial class POSCashier : Form
    {
        int totalQuantity = 0;
        double totalDiscount = 0;
        double totalDiscountedGiven = 0;
        int sessionQuantity = 0;
        double sessionDiscount = 0;
        double sessionDiscountedTotal = 0;
        public POSCashier()
        {
            InitializeComponent();
        }
        public void LoadProductToCashier(string name, string price, Image productImg)
        {
            txtItemName.Text = name;
            txtPrice.Text = price;
            txtQuantity.Focus();
        }
        public void AddItemToGallery(string name, string price, Image img)
        {
            Panel card = new Panel { Size = new Size(120, 150), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(5) };

            PictureBox pb = new PictureBox { Image = img, SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(100, 80), Location = new Point(10, 5), Enabled = false };

            Label lblN = new Label { Text = name, Location = new Point(5, 90), AutoSize = true, Font = new Font("Arial", 8, FontStyle.Bold) };
            Label lblP = new Label { Text = "₱" + price, Location = new Point(5, 115), ForeColor = Color.Green };

            card.Click += (s, e) => LoadProductToCashier(name, price, img);

            card.Controls.Add(pb);
            card.Controls.Add(lblN);
            card.Controls.Add(lblP);

            flpItemDisplay.Controls.Add(card);
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int quantity = Convert.ToInt32(txtQuantity.Text);
                double price = Convert.ToDouble(txtPrice.Text);
                double discount_amount = Convert.ToDouble(txtDiscountAmount.Text);
                double discounted_amount = Convert.ToDouble(txtDiscounted.Text);

                sessionQuantity += quantity;
                sessionDiscount += discount_amount;
                sessionDiscountedTotal += discounted_amount;

                txtTotalQuantity.Text = sessionQuantity.ToString();
                txtTotalDiscount.Text = sessionDiscount.ToString("N2");
                txtTotalDiscountedGiven.Text = sessionDiscountedTotal.ToString("N2");

            }
            catch (Exception)
            {
                MessageBox.Show("Please ensure Name, Quantity, and Price are filled correctly.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtItemName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            txtDiscountAmount.Clear();
            txtDiscounted.Clear();

            rbNoDiscount.Checked = true;

            txtItemName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            bool isCurrentOrderEmpty = string.IsNullOrWhiteSpace(txtItemName.Text) &&
                               string.IsNullOrWhiteSpace(txtQuantity.Text);

            if (!isCurrentOrderEmpty)
            {
                txtItemName.Clear();
                txtQuantity.Clear();
                txtPrice.Clear();
                txtDiscountAmount.Clear();
                txtDiscounted.Clear();
                rbNoDiscount.Checked = true;

            }
            else
            {
                sessionQuantity = 0;
                sessionDiscount = 0;
                sessionDiscountedTotal = 0;

                txtTotalQuantity.Clear();
                txtTotalDiscount.Clear();
                txtTotalDiscountedGiven.Clear();

                txtCashRendered.Clear();
                txtChange.Clear();

                MessageBox.Show("Session totals have been reset.", "Full Reset");
            }

            txtItemName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            try
            {
                double totalAmount = Convert.ToDouble(txtTotalDiscountedGiven.Text);
                double cashReceived = Convert.ToDouble(txtCashRendered.Text);

                if (cashReceived >= totalAmount)
                {
                    double change = cashReceived - totalAmount;
                    txtChange.Text = change.ToString("N2");
                }
                else
                {
                    txtChange.Text = "0.00";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter a valid amount in Cash Rendered.");
                txtCashRendered.Focus();
            }
        }
        private void rbNoDiscount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoDiscount.Checked)
            {
                int quantity;
                double price;

                if (int.TryParse(txtQuantity.Text, out quantity) && double.TryParse(txtPrice.Text, out price))
                {
                    double discount_amount = 0;
                    double discounted_amount = quantity * price;

                    txtDiscountAmount.Text = discount_amount.ToString("N2");
                    txtDiscounted.Text = discounted_amount.ToString("N2");
                }
                else
                {
                    txtDiscountAmount.Text = "0.00";
                    txtDiscounted.Text = "0.00";
                }
            }
            rbSCDiscount.Checked = false;
            rbDiscountCard.Checked = false;
            rbEmployeeDiscount.Checked = false;
        }

        private void rbSCDiscount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSCDiscount.Checked)
            {
                int quantity;
                double price;

                if (int.TryParse(txtQuantity.Text, out quantity) && double.TryParse(txtPrice.Text, out price))
                {
                    double total_amount = quantity * price;
                    double discount_amount = total_amount * 0.30;
                    double discounted_amount = total_amount - discount_amount;

                    txtDiscountAmount.Text = discount_amount.ToString("N2");
                    txtDiscounted.Text = discounted_amount.ToString("N2");
                }
                else
                {
                    txtDiscountAmount.Text = "0.00";
                    txtDiscounted.Text = "0.00";
                }
            }
            rbNoDiscount.Checked = false;
            rbDiscountCard.Checked = false;
            rbEmployeeDiscount.Checked = false;
        }

        private void rbDiscountCard_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDiscountCard.Checked)
            {
                int quantity;
                double price;

                if (int.TryParse(txtQuantity.Text, out quantity) && double.TryParse(txtPrice.Text, out price))
                {
                    double total_amount = quantity * price;
                    double discount_amount = total_amount * 0.10;
                    double discounted_amount = total_amount - discount_amount;

                    txtDiscountAmount.Text = discount_amount.ToString("N2");
                    txtDiscounted.Text = discounted_amount.ToString("N2");
                }
                else
                {
                    txtDiscountAmount.Text = "0.00";
                    txtDiscounted.Text = "0.00";
                }
            }
            rbNoDiscount.Checked = false;
            rbSCDiscount.Checked = false;
            rbEmployeeDiscount.Checked = false;
        }

        private void rbEmployeeDiscount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEmployeeDiscount.Checked)
            {
                int quantity;
                double price;

                if (int.TryParse(txtQuantity.Text, out quantity) && double.TryParse(txtPrice.Text, out price))
                {
                    double total_amount = quantity * price;
                    double discount_amount = total_amount * 0.15;
                    double discounted_amount = total_amount - discount_amount;

                    txtDiscountAmount.Text = discount_amount.ToString("N2");
                    txtDiscounted.Text = discounted_amount.ToString("N2");
                }
                else
                {
                    txtDiscountAmount.Text = "0.00";
                    txtDiscounted.Text = "0.00";
                }
            }
            rbNoDiscount.Checked = false;
            rbDiscountCard.Checked = false;
            rbSCDiscount.Checked = false;
        }
        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            txtCashRendered.Text += btn.Text;
        }
    }
}
