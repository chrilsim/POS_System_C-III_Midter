namespace POS_System_C_III_Midter
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelPOS = new System.Windows.Forms.Label();
            this.labelAll_Click = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panelShow = new System.Windows.Forms.Panel();
            this.buttonLogOut = new System.Windows.Forms.Button();
            this.buttonCustomer = new System.Windows.Forms.Button();
            this.buttonSaleDetail = new System.Windows.Forms.Button();
            this.buttonSale = new System.Windows.Forms.Button();
            this.buttonSupplier = new System.Windows.Forms.Button();
            this.buttonAddStock = new System.Windows.Forms.Button();
            this.buttonCategory = new System.Windows.Forms.Button();
            this.buttonProduct = new System.Windows.Forms.Button();
            this.buttonRole = new System.Windows.Forms.Button();
            this.buttonUserRole = new System.Windows.Forms.Button();
            this.buttonUser = new System.Windows.Forms.Button();
            this.buttonProfill = new System.Windows.Forms.Button();
            this.pictureBoxAll_Click = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAll_Click)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Controls.Add(this.buttonProfill);
            this.panel1.Controls.Add(this.labelPOS);
            this.panel1.Controls.Add(this.labelAll_Click);
            this.panel1.Controls.Add(this.pictureBoxAll_Click);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(1260, 70);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // labelPOS
            // 
            this.labelPOS.AutoSize = true;
            this.labelPOS.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPOS.ForeColor = System.Drawing.Color.White;
            this.labelPOS.Location = new System.Drawing.Point(850, 22);
            this.labelPOS.Name = "labelPOS";
            this.labelPOS.Size = new System.Drawing.Size(125, 24);
            this.labelPOS.TabIndex = 16;
            this.labelPOS.Text = "POS System";
            // 
            // labelAll_Click
            // 
            this.labelAll_Click.AutoSize = true;
            this.labelAll_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAll_Click.ForeColor = System.Drawing.Color.White;
            this.labelAll_Click.Location = new System.Drawing.Point(295, 22);
            this.labelAll_Click.Name = "labelAll_Click";
            this.labelAll_Click.Size = new System.Drawing.Size(53, 24);
            this.labelAll_Click.TabIndex = 15;
            this.labelAll_Click.Text = "User";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Navy;
            this.panel2.Controls.Add(this.buttonLogOut);
            this.panel2.Controls.Add(this.buttonCustomer);
            this.panel2.Controls.Add(this.buttonSaleDetail);
            this.panel2.Controls.Add(this.buttonSale);
            this.panel2.Controls.Add(this.buttonSupplier);
            this.panel2.Controls.Add(this.buttonAddStock);
            this.panel2.Controls.Add(this.buttonCategory);
            this.panel2.Controls.Add(this.buttonProduct);
            this.panel2.Controls.Add(this.buttonRole);
            this.panel2.Controls.Add(this.buttonUserRole);
            this.panel2.Controls.Add(this.buttonUser);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 70);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.panel2.Size = new System.Drawing.Size(240, 735);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(10, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(220, 26);
            this.panel3.TabIndex = 0;
            // 
            // panelShow
            // 
            this.panelShow.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panelShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelShow.Location = new System.Drawing.Point(240, 70);
            this.panelShow.Name = "panelShow";
            this.panelShow.Size = new System.Drawing.Size(1020, 735);
            this.panelShow.TabIndex = 2;
            // 
            // buttonLogOut
            // 
            this.buttonLogOut.BackColor = System.Drawing.Color.Navy;
            this.buttonLogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonLogOut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonLogOut.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonLogOut.FlatAppearance.BorderSize = 0;
            this.buttonLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLogOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLogOut.ForeColor = System.Drawing.Color.White;
            this.buttonLogOut.Image = global::POS_System_C_III_Midter.Properties.Resources.LogOut__2_;
            this.buttonLogOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonLogOut.Location = new System.Drawing.Point(10, 685);
            this.buttonLogOut.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonLogOut.Name = "buttonLogOut";
            this.buttonLogOut.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonLogOut.Size = new System.Drawing.Size(220, 50);
            this.buttonLogOut.TabIndex = 12;
            this.buttonLogOut.Text = "Log Out";
            this.buttonLogOut.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonLogOut.UseVisualStyleBackColor = false;
            this.buttonLogOut.Click += new System.EventHandler(this.buttonLogOut_Click);
            // 
            // buttonCustomer
            // 
            this.buttonCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonCustomer.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonCustomer.FlatAppearance.BorderSize = 0;
            this.buttonCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCustomer.ForeColor = System.Drawing.Color.White;
            this.buttonCustomer.Image = ((System.Drawing.Image)(resources.GetObject("buttonCustomer.Image")));
            this.buttonCustomer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonCustomer.Location = new System.Drawing.Point(10, 476);
            this.buttonCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonCustomer.Name = "buttonCustomer";
            this.buttonCustomer.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonCustomer.Size = new System.Drawing.Size(220, 50);
            this.buttonCustomer.TabIndex = 11;
            this.buttonCustomer.Text = " Customer";
            this.buttonCustomer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonCustomer.UseVisualStyleBackColor = false;
            this.buttonCustomer.Click += new System.EventHandler(this.buttonCustomer_Click);
            // 
            // buttonSaleDetail
            // 
            this.buttonSaleDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonSaleDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSaleDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonSaleDetail.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonSaleDetail.FlatAppearance.BorderSize = 0;
            this.buttonSaleDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSaleDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSaleDetail.ForeColor = System.Drawing.Color.White;
            this.buttonSaleDetail.Image = ((System.Drawing.Image)(resources.GetObject("buttonSaleDetail.Image")));
            this.buttonSaleDetail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonSaleDetail.Location = new System.Drawing.Point(10, 426);
            this.buttonSaleDetail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonSaleDetail.Name = "buttonSaleDetail";
            this.buttonSaleDetail.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonSaleDetail.Size = new System.Drawing.Size(220, 50);
            this.buttonSaleDetail.TabIndex = 10;
            this.buttonSaleDetail.Text = " SaleDetail";
            this.buttonSaleDetail.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonSaleDetail.UseVisualStyleBackColor = false;
            this.buttonSaleDetail.Click += new System.EventHandler(this.buttonSaleDetail_Click);
            // 
            // buttonSale
            // 
            this.buttonSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonSale.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSale.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonSale.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonSale.FlatAppearance.BorderSize = 0;
            this.buttonSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSale.ForeColor = System.Drawing.Color.White;
            this.buttonSale.Image = ((System.Drawing.Image)(resources.GetObject("buttonSale.Image")));
            this.buttonSale.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonSale.Location = new System.Drawing.Point(10, 376);
            this.buttonSale.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonSale.Name = "buttonSale";
            this.buttonSale.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonSale.Size = new System.Drawing.Size(220, 50);
            this.buttonSale.TabIndex = 9;
            this.buttonSale.Text = " Sale";
            this.buttonSale.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonSale.UseVisualStyleBackColor = false;
            this.buttonSale.Click += new System.EventHandler(this.buttonSale_Click);
            // 
            // buttonSupplier
            // 
            this.buttonSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonSupplier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSupplier.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonSupplier.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonSupplier.FlatAppearance.BorderSize = 0;
            this.buttonSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSupplier.ForeColor = System.Drawing.Color.White;
            this.buttonSupplier.Image = ((System.Drawing.Image)(resources.GetObject("buttonSupplier.Image")));
            this.buttonSupplier.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonSupplier.Location = new System.Drawing.Point(10, 326);
            this.buttonSupplier.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonSupplier.Name = "buttonSupplier";
            this.buttonSupplier.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonSupplier.Size = new System.Drawing.Size(220, 50);
            this.buttonSupplier.TabIndex = 8;
            this.buttonSupplier.Text = " Supplier";
            this.buttonSupplier.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonSupplier.UseVisualStyleBackColor = false;
            this.buttonSupplier.Click += new System.EventHandler(this.buttonSupplier_Click);
            // 
            // buttonAddStock
            // 
            this.buttonAddStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonAddStock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAddStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonAddStock.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonAddStock.FlatAppearance.BorderSize = 0;
            this.buttonAddStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAddStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAddStock.ForeColor = System.Drawing.Color.White;
            this.buttonAddStock.Image = ((System.Drawing.Image)(resources.GetObject("buttonAddStock.Image")));
            this.buttonAddStock.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonAddStock.Location = new System.Drawing.Point(10, 276);
            this.buttonAddStock.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonAddStock.Name = "buttonAddStock";
            this.buttonAddStock.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonAddStock.Size = new System.Drawing.Size(220, 50);
            this.buttonAddStock.TabIndex = 7;
            this.buttonAddStock.Text = " Add Stock";
            this.buttonAddStock.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonAddStock.UseVisualStyleBackColor = false;
            this.buttonAddStock.Click += new System.EventHandler(this.buttonAddStock_Click);
            // 
            // buttonCategory
            // 
            this.buttonCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonCategory.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonCategory.FlatAppearance.BorderSize = 0;
            this.buttonCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCategory.ForeColor = System.Drawing.Color.White;
            this.buttonCategory.Image = ((System.Drawing.Image)(resources.GetObject("buttonCategory.Image")));
            this.buttonCategory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonCategory.Location = new System.Drawing.Point(10, 226);
            this.buttonCategory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonCategory.Name = "buttonCategory";
            this.buttonCategory.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonCategory.Size = new System.Drawing.Size(220, 50);
            this.buttonCategory.TabIndex = 6;
            this.buttonCategory.Text = " Category";
            this.buttonCategory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonCategory.UseVisualStyleBackColor = false;
            this.buttonCategory.Click += new System.EventHandler(this.buttonCategory_Click);
            // 
            // buttonProduct
            // 
            this.buttonProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonProduct.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonProduct.FlatAppearance.BorderSize = 0;
            this.buttonProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonProduct.ForeColor = System.Drawing.Color.White;
            this.buttonProduct.Image = ((System.Drawing.Image)(resources.GetObject("buttonProduct.Image")));
            this.buttonProduct.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonProduct.Location = new System.Drawing.Point(10, 176);
            this.buttonProduct.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonProduct.Name = "buttonProduct";
            this.buttonProduct.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonProduct.Size = new System.Drawing.Size(220, 50);
            this.buttonProduct.TabIndex = 5;
            this.buttonProduct.Text = " Product";
            this.buttonProduct.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonProduct.UseVisualStyleBackColor = false;
            this.buttonProduct.Click += new System.EventHandler(this.buttonProduct_Click);
            // 
            // buttonRole
            // 
            this.buttonRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonRole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonRole.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonRole.FlatAppearance.BorderSize = 0;
            this.buttonRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRole.ForeColor = System.Drawing.Color.White;
            this.buttonRole.Image = ((System.Drawing.Image)(resources.GetObject("buttonRole.Image")));
            this.buttonRole.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonRole.Location = new System.Drawing.Point(10, 126);
            this.buttonRole.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonRole.Name = "buttonRole";
            this.buttonRole.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonRole.Size = new System.Drawing.Size(220, 50);
            this.buttonRole.TabIndex = 4;
            this.buttonRole.Text = " Role";
            this.buttonRole.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonRole.UseVisualStyleBackColor = false;
            this.buttonRole.Click += new System.EventHandler(this.buttonRole_Click);
            // 
            // buttonUserRole
            // 
            this.buttonUserRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonUserRole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonUserRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonUserRole.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonUserRole.FlatAppearance.BorderSize = 0;
            this.buttonUserRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUserRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUserRole.ForeColor = System.Drawing.Color.White;
            this.buttonUserRole.Image = ((System.Drawing.Image)(resources.GetObject("buttonUserRole.Image")));
            this.buttonUserRole.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonUserRole.Location = new System.Drawing.Point(10, 76);
            this.buttonUserRole.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.buttonUserRole.Name = "buttonUserRole";
            this.buttonUserRole.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonUserRole.Size = new System.Drawing.Size(220, 50);
            this.buttonUserRole.TabIndex = 3;
            this.buttonUserRole.Text = " User Role";
            this.buttonUserRole.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonUserRole.UseVisualStyleBackColor = false;
            this.buttonUserRole.Click += new System.EventHandler(this.buttonUserRole_Click);
            // 
            // buttonUser
            // 
            this.buttonUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.buttonUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonUser.FlatAppearance.BorderColor = System.Drawing.Color.OldLace;
            this.buttonUser.FlatAppearance.BorderSize = 0;
            this.buttonUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUser.ForeColor = System.Drawing.Color.White;
            this.buttonUser.Image = ((System.Drawing.Image)(resources.GetObject("buttonUser.Image")));
            this.buttonUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonUser.Location = new System.Drawing.Point(10, 26);
            this.buttonUser.Margin = new System.Windows.Forms.Padding(0);
            this.buttonUser.Name = "buttonUser";
            this.buttonUser.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.buttonUser.Size = new System.Drawing.Size(220, 50);
            this.buttonUser.TabIndex = 2;
            this.buttonUser.Text = " User";
            this.buttonUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonUser.UseVisualStyleBackColor = false;
            this.buttonUser.Click += new System.EventHandler(this.buttonUser_Click);
            // 
            // buttonProfill
            // 
            this.buttonProfill.BackColor = System.Drawing.Color.Navy;
            this.buttonProfill.Dock = System.Windows.Forms.DockStyle.Right;
            this.buttonProfill.FlatAppearance.BorderSize = 0;
            this.buttonProfill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonProfill.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonProfill.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.buttonProfill.Image = ((System.Drawing.Image)(resources.GetObject("buttonProfill.Image")));
            this.buttonProfill.Location = new System.Drawing.Point(1105, 10);
            this.buttonProfill.Name = "buttonProfill";
            this.buttonProfill.Size = new System.Drawing.Size(145, 50);
            this.buttonProfill.TabIndex = 1;
            this.buttonProfill.Text = " Admin";
            this.buttonProfill.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonProfill.UseVisualStyleBackColor = false;
            this.buttonProfill.Click += new System.EventHandler(this.buttonProfill_Click);
            // 
            // pictureBoxAll_Click
            // 
            this.pictureBoxAll_Click.Image = global::POS_System_C_III_Midter.Properties.Resources.person_30dp_FFFFFF_FILL0_wght400_GRAD0_opsz24;
            this.pictureBoxAll_Click.Location = new System.Drawing.Point(257, 17);
            this.pictureBoxAll_Click.Name = "pictureBoxAll_Click";
            this.pictureBoxAll_Click.Size = new System.Drawing.Size(32, 32);
            this.pictureBoxAll_Click.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxAll_Click.TabIndex = 14;
            this.pictureBoxAll_Click.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(236, 58);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1260, 805);
            this.Controls.Add(this.panelShow);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAll_Click)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonUser;
        private System.Windows.Forms.Button buttonUserRole;
        private System.Windows.Forms.Button buttonRole;
        private System.Windows.Forms.Button buttonProduct;
        private System.Windows.Forms.Button buttonCategory;
        private System.Windows.Forms.Button buttonAddStock;
        private System.Windows.Forms.Button buttonSupplier;
        private System.Windows.Forms.Button buttonSale;
        private System.Windows.Forms.Button buttonSaleDetail;
        private System.Windows.Forms.Button buttonCustomer;
        private System.Windows.Forms.Button buttonLogOut;
        private System.Windows.Forms.Panel panelShow;
        private System.Windows.Forms.PictureBox pictureBoxAll_Click;
        private System.Windows.Forms.Label labelAll_Click;
        private System.Windows.Forms.Label labelPOS;
        private System.Windows.Forms.Button buttonProfill;
    }
}

