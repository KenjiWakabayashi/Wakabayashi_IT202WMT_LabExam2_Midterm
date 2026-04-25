namespace Wakabayashi_IT202WMT_LabExam2_Midterm
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.pOINTOFSALEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.subPOSCashier = new System.Windows.Forms.ToolStripMenuItem();
            this.subPOSAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.msWindows = new System.Windows.Forms.ToolStripMenuItem();
            this.subTileVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.subTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.subCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem,
            this.cutToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(123, 100);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.copyToolStripMenuItem.Text = "Copy";
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.pasteToolStripMenuItem.Text = "Paste";
            // 
            // cutToolStripMenuItem
            // 
            this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            this.cutToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.cutToolStripMenuItem.Text = "Cut";
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.deleteToolStripMenuItem.Text = "Delete";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pOINTOFSALEToolStripMenuItem,
            this.msWindows});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1282, 28);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // pOINTOFSALEToolStripMenuItem
            // 
            this.pOINTOFSALEToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.subPOSCashier,
            this.subPOSAdmin,
            this.logoutToolStripMenuItem});
            this.pOINTOFSALEToolStripMenuItem.Name = "pOINTOFSALEToolStripMenuItem";
            this.pOINTOFSALEToolStripMenuItem.Size = new System.Drawing.Size(124, 24);
            this.pOINTOFSALEToolStripMenuItem.Text = "POINT OF SALE";
            // 
            // subPOSCashier
            // 
            this.subPOSCashier.Name = "subPOSCashier";
            this.subPOSCashier.Size = new System.Drawing.Size(224, 26);
            this.subPOSCashier.Text = "POS Cashier";
            this.subPOSCashier.Click += new System.EventHandler(this.subPOSCashier_Click);
            // 
            // subPOSAdmin
            // 
            this.subPOSAdmin.Name = "subPOSAdmin";
            this.subPOSAdmin.Size = new System.Drawing.Size(224, 26);
            this.subPOSAdmin.Text = "POS Admin";
            this.subPOSAdmin.Click += new System.EventHandler(this.subPOSAdmin_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // msWindows
            // 
            this.msWindows.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.subTileVertical,
            this.subTileHorizontal,
            this.subCascade});
            this.msWindows.Name = "msWindows";
            this.msWindows.Size = new System.Drawing.Size(84, 24);
            this.msWindows.Text = "Windows";
            // 
            // subTileVertical
            // 
            this.subTileVertical.Name = "subTileVertical";
            this.subTileVertical.Size = new System.Drawing.Size(224, 26);
            this.subTileVertical.Text = "Tile Vertical";
            this.subTileVertical.Click += new System.EventHandler(this.subTileVertical_Click);
            // 
            // subTileHorizontal
            // 
            this.subTileHorizontal.Name = "subTileHorizontal";
            this.subTileHorizontal.Size = new System.Drawing.Size(224, 26);
            this.subTileHorizontal.Text = "Tile Horizontal";
            this.subTileHorizontal.Click += new System.EventHandler(this.subTileHorizontal_Click);
            // 
            // subCascade
            // 
            this.subCascade.Name = "subCascade";
            this.subCascade.Size = new System.Drawing.Size(224, 26);
            this.subCascade.Text = "Cascade";
            this.subCascade.Click += new System.EventHandler(this.subCascade_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1282, 753);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.Text = "Point of Sale Application";
            this.contextMenuStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem pOINTOFSALEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem subPOSCashier;
        private System.Windows.Forms.ToolStripMenuItem subPOSAdmin;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem msWindows;
        private System.Windows.Forms.ToolStripMenuItem subTileVertical;
        private System.Windows.Forms.ToolStripMenuItem subTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem subCascade;
    }
}

