namespace AdvanceUI
{
    partial class FormDashboard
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.lblUserrole = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.pnlUserImg = new System.Windows.Forms.Panel();
            this.pnlUserManagement = new System.Windows.Forms.Panel();
            this.lblUserManagement = new System.Windows.Forms.Label();
            this.pnlInventory = new System.Windows.Forms.Panel();
            this.lblInventory = new System.Windows.Forms.Label();
            this.lblMainDesc = new System.Windows.Forms.Label();
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.pnlMainInventory = new System.Windows.Forms.Panel();
            this.lblInventoryIcon = new System.Windows.Forms.Label();
            this.lblUserIcon = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchIcon = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.pnlTotalStock = new System.Windows.Forms.Panel();
            this.pnlLowStock = new System.Windows.Forms.Panel();
            this.pnlOutStock = new System.Windows.Forms.Panel();
            this.pnlCategory = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.pnlUserManagement.SuspendLayout();
            this.pnlInventory.SuspendLayout();
            this.pnlMainInventory.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.White;
            this.pnlSidebar.Controls.Add(this.pnlUser);
            this.pnlSidebar.Controls.Add(this.pnlUserManagement);
            this.pnlSidebar.Controls.Add(this.pnlInventory);
            this.pnlSidebar.Controls.Add(this.lblMainDesc);
            this.pnlSidebar.Controls.Add(this.lblMainTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(15);
            this.pnlSidebar.Size = new System.Drawing.Size(230, 681);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // pnlUser
            // 
            this.pnlUser.Controls.Add(this.lblUserrole);
            this.pnlUser.Controls.Add(this.lblUsername);
            this.pnlUser.Controls.Add(this.pnlUserImg);
            this.pnlUser.Location = new System.Drawing.Point(0, 621);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(230, 60);
            this.pnlUser.TabIndex = 5;
            this.pnlUser.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlUser_Paint);
            // 
            // lblUserrole
            // 
            this.lblUserrole.AutoSize = true;
            this.lblUserrole.Font = new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserrole.Location = new System.Drawing.Point(54, 32);
            this.lblUserrole.Name = "lblUserrole";
            this.lblUserrole.Size = new System.Drawing.Size(31, 11);
            this.lblUserrole.TabIndex = 2;
            this.lblUserrole.Text = "ADMIN";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Black", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(54, 16);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(73, 13);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Adnyana123";
            // 
            // pnlUserImg
            // 
            this.pnlUserImg.BackColor = System.Drawing.Color.Silver;
            this.pnlUserImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUserImg.Location = new System.Drawing.Point(22, 16);
            this.pnlUserImg.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUserImg.Name = "pnlUserImg";
            this.pnlUserImg.Size = new System.Drawing.Size(29, 29);
            this.pnlUserImg.TabIndex = 0;
            // 
            // pnlUserManagement
            // 
            this.pnlUserManagement.Controls.Add(this.lblUserIcon);
            this.pnlUserManagement.Controls.Add(this.lblUserManagement);
            this.pnlUserManagement.Location = new System.Drawing.Point(9, 134);
            this.pnlUserManagement.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlUserManagement.Name = "pnlUserManagement";
            this.pnlUserManagement.Size = new System.Drawing.Size(206, 35);
            this.pnlUserManagement.TabIndex = 3;
            // 
            // lblUserManagement
            // 
            this.lblUserManagement.AutoSize = true;
            this.lblUserManagement.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserManagement.Location = new System.Drawing.Point(38, 9);
            this.lblUserManagement.Name = "lblUserManagement";
            this.lblUserManagement.Size = new System.Drawing.Size(120, 17);
            this.lblUserManagement.TabIndex = 1;
            this.lblUserManagement.Text = "User Management";
            // 
            // pnlInventory
            // 
            this.pnlInventory.Controls.Add(this.lblInventoryIcon);
            this.pnlInventory.Controls.Add(this.lblInventory);
            this.pnlInventory.Location = new System.Drawing.Point(9, 89);
            this.pnlInventory.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.pnlInventory.Name = "pnlInventory";
            this.pnlInventory.Size = new System.Drawing.Size(206, 35);
            this.pnlInventory.TabIndex = 2;
            this.pnlInventory.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInventory_Paint);
            // 
            // lblInventory
            // 
            this.lblInventory.AutoSize = true;
            this.lblInventory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInventory.Location = new System.Drawing.Point(38, 9);
            this.lblInventory.Name = "lblInventory";
            this.lblInventory.Size = new System.Drawing.Size(68, 17);
            this.lblInventory.TabIndex = 0;
            this.lblInventory.Text = "Inventory";
            // 
            // lblMainDesc
            // 
            this.lblMainDesc.AutoSize = true;
            this.lblMainDesc.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainDesc.Location = new System.Drawing.Point(16, 41);
            this.lblMainDesc.Name = "lblMainDesc";
            this.lblMainDesc.Size = new System.Drawing.Size(78, 13);
            this.lblMainDesc.TabIndex = 1;
            this.lblMainDesc.Text = "System Admin";
            // 
            // lblMainTitle
            // 
            this.lblMainTitle.AutoSize = true;
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainTitle.Location = new System.Drawing.Point(15, 23);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(141, 20);
            this.lblMainTitle.TabIndex = 0;
            this.lblMainTitle.Text = "AdvanceUI Design";
            // 
            // pnlMainInventory
            // 
            this.pnlMainInventory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMainInventory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlMainInventory.Controls.Add(this.pnlCategory);
            this.pnlMainInventory.Controls.Add(this.pnlOutStock);
            this.pnlMainInventory.Controls.Add(this.pnlLowStock);
            this.pnlMainInventory.Controls.Add(this.pnlTotalStock);
            this.pnlMainInventory.Controls.Add(this.lblSubTitle);
            this.pnlMainInventory.Controls.Add(this.lblTitle);
            this.pnlMainInventory.Controls.Add(this.pnlHeader);
            this.pnlMainInventory.Location = new System.Drawing.Point(230, 0);
            this.pnlMainInventory.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMainInventory.Name = "pnlMainInventory";
            this.pnlMainInventory.Size = new System.Drawing.Size(796, 681);
            this.pnlMainInventory.TabIndex = 1;
            // 
            // lblInventoryIcon
            // 
            this.lblInventoryIcon.AutoSize = true;
            this.lblInventoryIcon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInventoryIcon.Location = new System.Drawing.Point(10, 8);
            this.lblInventoryIcon.Name = "lblInventoryIcon";
            this.lblInventoryIcon.Size = new System.Drawing.Size(19, 19);
            this.lblInventoryIcon.TabIndex = 6;
            this.lblInventoryIcon.Text = "C";
            // 
            // lblUserIcon
            // 
            this.lblUserIcon.AutoSize = true;
            this.lblUserIcon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserIcon.Location = new System.Drawing.Point(10, 8);
            this.lblUserIcon.Name = "lblUserIcon";
            this.lblUserIcon.Size = new System.Drawing.Size(19, 19);
            this.lblUserIcon.TabIndex = 7;
            this.lblUserIcon.Text = "C";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.pnlSearch);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(796, 43);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlSearch.Controls.Add(this.lblSearchIcon);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Location = new System.Drawing.Point(36, 7);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(363, 28);
            this.pnlSearch.TabIndex = 1;
            this.pnlSearch.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSearch_Paint);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.txtSearch.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtSearch.Location = new System.Drawing.Point(34, 7);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(316, 15);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.Text = "Search item or anything";
            // 
            // lblSearchIcon
            // 
            this.lblSearchIcon.AutoSize = true;
            this.lblSearchIcon.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchIcon.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblSearchIcon.Location = new System.Drawing.Point(3, 5);
            this.lblSearchIcon.Name = "lblSearchIcon";
            this.lblSearchIcon.Size = new System.Drawing.Size(19, 19);
            this.lblSearchIcon.TabIndex = 7;
            this.lblSearchIcon.Text = "C";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(10, 63);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(10, 10, 3, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(290, 37);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "Inventory Dashboard";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTitle.Location = new System.Drawing.Point(14, 53);
            this.lblSubTitle.Margin = new System.Windows.Forms.Padding(10, 10, 3, 0);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(73, 17);
            this.lblSubTitle.TabIndex = 9;
            this.lblSubTitle.Text = "OVERVIEW";
            // 
            // pnlTotalStock
            // 
            this.pnlTotalStock.BackColor = System.Drawing.Color.White;
            this.pnlTotalStock.Location = new System.Drawing.Point(15, 115);
            this.pnlTotalStock.Margin = new System.Windows.Forms.Padding(15);
            this.pnlTotalStock.Name = "pnlTotalStock";
            this.pnlTotalStock.Size = new System.Drawing.Size(232, 83);
            this.pnlTotalStock.TabIndex = 10;
            this.pnlTotalStock.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTotalStock_Paint);
            // 
            // pnlLowStock
            // 
            this.pnlLowStock.BackColor = System.Drawing.Color.White;
            this.pnlLowStock.Location = new System.Drawing.Point(277, 115);
            this.pnlLowStock.Margin = new System.Windows.Forms.Padding(15);
            this.pnlLowStock.Name = "pnlLowStock";
            this.pnlLowStock.Size = new System.Drawing.Size(232, 83);
            this.pnlLowStock.TabIndex = 11;
            this.pnlLowStock.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLowStock_Paint);
            // 
            // pnlOutStock
            // 
            this.pnlOutStock.BackColor = System.Drawing.Color.White;
            this.pnlOutStock.Location = new System.Drawing.Point(539, 115);
            this.pnlOutStock.Margin = new System.Windows.Forms.Padding(15);
            this.pnlOutStock.Name = "pnlOutStock";
            this.pnlOutStock.Size = new System.Drawing.Size(232, 83);
            this.pnlOutStock.TabIndex = 12;
            this.pnlOutStock.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlOutStock_Paint);
            // 
            // pnlCategory
            // 
            this.pnlCategory.BackColor = System.Drawing.Color.White;
            this.pnlCategory.Location = new System.Drawing.Point(15, 216);
            this.pnlCategory.Name = "pnlCategory";
            this.pnlCategory.Size = new System.Drawing.Size(756, 44);
            this.pnlCategory.TabIndex = 13;
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1026, 681);
            this.Controls.Add(this.pnlMainInventory);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FormDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDashboard";
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.pnlUserManagement.ResumeLayout(false);
            this.pnlUserManagement.PerformLayout();
            this.pnlInventory.ResumeLayout(false);
            this.pnlInventory.PerformLayout();
            this.pnlMainInventory.ResumeLayout(false);
            this.pnlMainInventory.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMainInventory;
        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.Label lblMainDesc;
        private System.Windows.Forms.Panel pnlInventory;
        private System.Windows.Forms.Panel pnlUserManagement;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Label lblInventory;
        private System.Windows.Forms.Label lblUserManagement;
        private System.Windows.Forms.Panel pnlUserImg;
        private System.Windows.Forms.Label lblUserrole;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblUserIcon;
        private System.Windows.Forms.Label lblInventoryIcon;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlOutStock;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Panel pnlTotalStock;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Panel pnlCategory;
    }
}