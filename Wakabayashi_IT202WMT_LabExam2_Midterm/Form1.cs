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
    public partial class Form1 : Form
    {
        POSCashier frmCashier;
        POSAdmin frmAdmin;
        public Form1()
        {
            InitializeComponent();
        }

        private void subPOSCashier_Click(object sender, EventArgs e)
        {
            if (frmCashier == null || frmCashier.IsDisposed)
            {
                frmCashier = new POSCashier();
                frmCashier.MdiParent = this;
                frmCashier.Show();
            }
            else
            {
                frmCashier.Activate();
                frmCashier.WindowState = FormWindowState.Normal;
            }
        }

        private void subPOSAdmin_Click(object sender, EventArgs e)
        {
            if (frmAdmin == null || frmAdmin.IsDisposed)
            {
                frmAdmin = new POSAdmin();
                frmAdmin.MdiParent = this;
                frmAdmin.cashierForm = frmCashier;
                frmAdmin.Show();
            }
            else
            {
                frmAdmin.Activate();
                frmAdmin.WindowState = FormWindowState.Normal;
            }
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void subTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void subTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void subCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade );
        }
    }
}
