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
    public partial class POSAdmin : Form
    {   
        public POSCashier cashierForm;
        Panel selectedPanel = null;
        public POSAdmin()
        {
            InitializeComponent();
        }
        
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (var stream = new System.IO.FileStream(openFileDialog1.FileName, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                {
                    pictureBox.Image = new Bitmap(stream);
                }
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please browse an image and enter a name first!");
                return;
            }

            Panel productCard = new Panel();
            productCard.Size = new Size(160, 200);
            productCard.BorderStyle = BorderStyle.FixedSingle;
            productCard.Margin = new Padding(10);

            PictureBox cardPic = new PictureBox();
            cardPic.Image = pictureBox.Image;
            cardPic.SizeMode = PictureBoxSizeMode.Zoom;
            cardPic.Size = new Size(140, 100);
            cardPic.Location = new Point(10, 10);

            Label cardName = new Label();
            cardName.Text = txtName.Text;
            cardName.Location = new Point(10, 120);
            cardName.Font = new Font("Arial", 10, FontStyle.Bold);
            cardName.AutoSize = true;

            Label cardPrice = new Label();
            cardPrice.Text = "₱" + txtPrice.Text;
            cardPrice.Location = new Point(10, 145);
            cardPrice.ForeColor = Color.DarkGreen;

            cardPic.Enabled = false;
            cardName.Enabled = false;
            cardPrice.Enabled = false;

            productCard.Controls.Add(cardPic);
            productCard.Controls.Add(cardName);
            productCard.Controls.Add(cardPrice);

            productCard.Click += (s, ev) => {
                selectedPanel = productCard;
                productCard.BackColor = Color.LightBlue;

                string name = cardName.Text;
                string price = cardPrice.Text.Replace("₱", "");
                Image img = cardPic.Image;

                if (cashierForm != null)
                {
                    cashierForm.LoadProductToCashier(name, price, img);
                    cashierForm.AddItemToGallery(name, price, img);
                }
            };

            flowLayoutPanel1.Controls.Add(productCard);
            btnNewCancel_Click(null, null);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPanel != null)
            {
                PictureBox pic = (PictureBox)selectedPanel.Controls[0];
                Label name = (Label)selectedPanel.Controls[1];
                Label price = (Label)selectedPanel.Controls[2];

                pic.Image = pictureBox.Image;
                name.Text = txtName.Text;
                price.Text = "₱" + txtPrice.Text;

                MessageBox.Show("Product updated successfully!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPanel != null)
            {
                flowLayoutPanel1.Controls.Remove(selectedPanel);
                selectedPanel = null;
                btnNewCancel_Click(null, null);
            }
            else
            {
                MessageBox.Show("Please click on a product card first to select it.");
            }
        }

        private void btnNewCancel_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPrice.Clear();
            pictureBox.Image = null;

            if (selectedPanel != null) selectedPanel.BackColor = Color.Transparent;
            selectedPanel = null;

            txtName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
