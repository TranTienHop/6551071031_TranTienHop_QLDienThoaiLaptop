namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Forms
{
    partial class FrmProductDetail
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblDialogSubtitle = new Label();
            lblDialogTitle = new Label();
            pnlBody = new Panel();
            grpCommercialInfo = new GroupBox();
            cboWarranty = new ComboBox();
            lblWarranty = new Label();
            txtSellingPrice = new TextBox();
            lblSellingPrice = new Label();
            txtImportPrice = new TextBox();
            lblImportPrice = new Label();
            grpDeviceConfig = new GroupBox();
            txtScreen = new TextBox();
            lblScreen = new Label();
            cboSsd = new ComboBox();
            lblSsd = new Label();
            cboRam = new ComboBox();
            lblRam = new Label();
            txtCpu = new TextBox();
            lblCpu = new Label();
            grpBasicInfo = new GroupBox();
            cboBrand = new ComboBox();
            lblBrand = new Label();
            cboDeviceType = new ComboBox();
            lblDeviceType = new Label();
            txtProductName = new TextBox();
            lblProductName = new Label();
            txtProductId = new TextBox();
            lblProductId = new Label();
            pnlFooter = new Panel();
            pnlFooterDivider = new Panel();
            btnCancel = new Button();
            btnReset = new Button();
            btnSave = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            grpCommercialInfo.SuspendLayout();
            grpDeviceConfig.SuspendLayout();
            grpBasicInfo.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(lblDialogSubtitle);
            pnlHeader.Controls.Add(lblDialogTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(740, 72);
            pnlHeader.TabIndex = 0;

            lblDialogTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblDialogTitle.ForeColor = Color.White;
            lblDialogTitle.Location = new Point(24, 12);
            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Size = new Size(500, 26);
            lblDialogTitle.TabIndex = 0;
            lblDialogTitle.Text = "THÔNG TIN CHI TIẾT SẢN PHẨM";

            lblDialogSubtitle.Font = new Font("Segoe UI", 9F);
            lblDialogSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblDialogSubtitle.Location = new Point(24, 40);
            lblDialogSubtitle.Name = "lblDialogSubtitle";
            lblDialogSubtitle.Size = new Size(680, 20);
            lblDialogSubtitle.TabIndex = 1;
            lblDialogSubtitle.Text = "Thêm mới hoặc cập nhật thông tin điện thoại & laptop (Tồn kho quản lý qua phiếu nhập/bán hàng)";

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(241, 245, 249);
            pnlBody.Controls.Add(grpCommercialInfo);
            pnlBody.Controls.Add(grpDeviceConfig);
            pnlBody.Controls.Add(grpBasicInfo);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 72);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(740, 444);
            pnlBody.TabIndex = 1;

            // grpBasicInfo
            grpBasicInfo.BackColor = Color.White;
            grpBasicInfo.Controls.Add(cboBrand);
            grpBasicInfo.Controls.Add(lblBrand);
            grpBasicInfo.Controls.Add(cboDeviceType);
            grpBasicInfo.Controls.Add(lblDeviceType);
            grpBasicInfo.Controls.Add(txtProductName);
            grpBasicInfo.Controls.Add(lblProductName);
            grpBasicInfo.Controls.Add(txtProductId);
            grpBasicInfo.Controls.Add(lblProductId);
            grpBasicInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpBasicInfo.ForeColor = Color.FromArgb(30, 58, 95);
            grpBasicInfo.Location = new Point(22, 16);
            grpBasicInfo.Name = "grpBasicInfo";
            grpBasicInfo.Size = new Size(696, 144);
            grpBasicInfo.TabIndex = 0;
            grpBasicInfo.TabStop = false;
            grpBasicInfo.Text = "  Thông tin cơ bản  ";

            lblProductId.AutoSize = true;
            lblProductId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductId.ForeColor = Color.FromArgb(51, 65, 85);
            lblProductId.Location = new Point(20, 26);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(89, 15);
            lblProductId.TabIndex = 0;
            lblProductId.Text = "Mã sản phẩm";

            txtProductId.Font = new Font("Segoe UI", 9.5F);
            txtProductId.Location = new Point(20, 48);
            txtProductId.Name = "txtProductId";
            txtProductId.PlaceholderText = "Ví dụ: SP009";
            txtProductId.Size = new Size(176, 24);
            txtProductId.TabIndex = 1;

            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductName.ForeColor = Color.FromArgb(51, 65, 85);
            lblProductName.Location = new Point(216, 26);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(92, 15);
            lblProductName.TabIndex = 2;
            lblProductName.Text = "Tên sản phẩm";

            txtProductName.Font = new Font("Segoe UI", 9.5F);
            txtProductName.Location = new Point(216, 48);
            txtProductName.Name = "txtProductName";
            txtProductName.PlaceholderText = "Ví dụ: iPhone 16 Pro Max 256GB Titan";
            txtProductName.Size = new Size(458, 24);
            txtProductName.TabIndex = 3;

            lblDeviceType.AutoSize = true;
            lblDeviceType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDeviceType.ForeColor = Color.FromArgb(51, 65, 85);
            lblDeviceType.Location = new Point(20, 80);
            lblDeviceType.Name = "lblDeviceType";
            lblDeviceType.Size = new Size(80, 15);
            lblDeviceType.TabIndex = 4;
            lblDeviceType.Text = "Loại thiết bị";

            cboDeviceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeviceType.Font = new Font("Segoe UI", 9.5F);
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Items.AddRange(new object[] { "Điện thoại", "Laptop" });
            cboDeviceType.Location = new Point(20, 102);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(318, 24);
            cboDeviceType.TabIndex = 5;

            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(51, 65, 85);
            lblBrand.Location = new Point(360, 80);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(92, 15);
            lblBrand.TabIndex = 6;
            lblBrand.Text = "Hãng sản xuất";

            cboBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBrand.Font = new Font("Segoe UI", 9.5F);
            cboBrand.FormattingEnabled = true;
            cboBrand.Items.AddRange(new object[] { "Apple", "Samsung", "Dell", "Asus", "Lenovo", "HP", "Xiaomi" });
            cboBrand.Location = new Point(360, 102);
            cboBrand.Name = "cboBrand";
            cboBrand.Size = new Size(314, 24);
            cboBrand.TabIndex = 7;

            // grpDeviceConfig
            grpDeviceConfig.BackColor = Color.White;
            grpDeviceConfig.Controls.Add(txtScreen);
            grpDeviceConfig.Controls.Add(lblScreen);
            grpDeviceConfig.Controls.Add(cboSsd);
            grpDeviceConfig.Controls.Add(lblSsd);
            grpDeviceConfig.Controls.Add(cboRam);
            grpDeviceConfig.Controls.Add(lblRam);
            grpDeviceConfig.Controls.Add(txtCpu);
            grpDeviceConfig.Controls.Add(lblCpu);
            grpDeviceConfig.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDeviceConfig.ForeColor = Color.FromArgb(30, 58, 95);
            grpDeviceConfig.Location = new Point(22, 174);
            grpDeviceConfig.Name = "grpDeviceConfig";
            grpDeviceConfig.Size = new Size(696, 138);
            grpDeviceConfig.TabIndex = 1;
            grpDeviceConfig.TabStop = false;
            grpDeviceConfig.Text = "  Cấu hình thiết bị  ";

            lblCpu.AutoSize = true;
            lblCpu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCpu.ForeColor = Color.FromArgb(51, 65, 85);
            lblCpu.Location = new Point(20, 24);
            lblCpu.Name = "lblCpu";
            lblCpu.Size = new Size(73, 15);
            lblCpu.TabIndex = 0;
            lblCpu.Text = "Vi xử lý CPU";

            txtCpu.Font = new Font("Segoe UI", 9.5F);
            txtCpu.Location = new Point(20, 44);
            txtCpu.Name = "txtCpu";
            txtCpu.PlaceholderText = "Ví dụ: Apple A18 Pro / Intel Core Ultra 7 155H";
            txtCpu.Size = new Size(654, 24);
            txtCpu.TabIndex = 1;

            lblRam.AutoSize = true;
            lblRam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRam.ForeColor = Color.FromArgb(51, 65, 85);
            lblRam.Location = new Point(20, 74);
            lblRam.Name = "lblRam";
            lblRam.Size = new Size(36, 15);
            lblRam.TabIndex = 2;
            lblRam.Text = "RAM";

            cboRam.Font = new Font("Segoe UI", 9.5F);
            cboRam.FormattingEnabled = true;
            cboRam.Items.AddRange(new object[] { "8 GB", "12 GB", "16 GB", "18 GB", "32 GB", "64 GB" });
            cboRam.Location = new Point(20, 96);
            cboRam.Name = "cboRam";
            cboRam.Size = new Size(150, 24);
            cboRam.TabIndex = 3;

            lblSsd.AutoSize = true;
            lblSsd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSsd.ForeColor = Color.FromArgb(51, 65, 85);
            lblSsd.Location = new Point(190, 74);
            lblSsd.Name = "lblSsd";
            lblSsd.Size = new Size(118, 15);
            lblSsd.TabIndex = 4;
            lblSsd.Text = "Ổ cứng / Bộ nhớ SSD";

            cboSsd.Font = new Font("Segoe UI", 9.5F);
            cboSsd.FormattingEnabled = true;
            cboSsd.Items.AddRange(new object[] { "128 GB", "256 GB", "512 GB", "1 TB", "2 TB" });
            cboSsd.Location = new Point(190, 96);
            cboSsd.Name = "cboSsd";
            cboSsd.Size = new Size(150, 24);
            cboSsd.TabIndex = 5;

            lblScreen.AutoSize = true;
            lblScreen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblScreen.ForeColor = Color.FromArgb(51, 65, 85);
            lblScreen.Location = new Point(360, 74);
            lblScreen.Name = "lblScreen";
            lblScreen.Size = new Size(66, 15);
            lblScreen.TabIndex = 6;
            lblScreen.Text = "Màn hình";

            txtScreen.Font = new Font("Segoe UI", 9.5F);
            txtScreen.Location = new Point(360, 96);
            txtScreen.Name = "txtScreen";
            txtScreen.PlaceholderText = "Ví dụ: 6.9 inch OLED 120Hz / 14.2 inch Liquid Retina";
            txtScreen.Size = new Size(314, 24);
            txtScreen.TabIndex = 7;

            // grpCommercialInfo
            grpCommercialInfo.BackColor = Color.White;
            grpCommercialInfo.Controls.Add(cboWarranty);
            grpCommercialInfo.Controls.Add(lblWarranty);
            grpCommercialInfo.Controls.Add(txtSellingPrice);
            grpCommercialInfo.Controls.Add(lblSellingPrice);
            grpCommercialInfo.Controls.Add(txtImportPrice);
            grpCommercialInfo.Controls.Add(lblImportPrice);
            grpCommercialInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCommercialInfo.ForeColor = Color.FromArgb(30, 58, 95);
            grpCommercialInfo.Location = new Point(22, 326);
            grpCommercialInfo.Name = "grpCommercialInfo";
            grpCommercialInfo.Size = new Size(696, 102);
            grpCommercialInfo.TabIndex = 2;
            grpCommercialInfo.TabStop = false;
            grpCommercialInfo.Text = "  Thông tin thương mại  ";

            lblImportPrice.AutoSize = true;
            lblImportPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblImportPrice.ForeColor = Color.FromArgb(51, 65, 85);
            lblImportPrice.Location = new Point(20, 32);
            lblImportPrice.Name = "lblImportPrice";
            lblImportPrice.Size = new Size(99, 15);
            lblImportPrice.TabIndex = 0;
            lblImportPrice.Text = "Giá nhập (VNĐ)";

            txtImportPrice.Font = new Font("Segoe UI", 9.5F);
            txtImportPrice.Location = new Point(20, 54);
            txtImportPrice.Name = "txtImportPrice";
            txtImportPrice.PlaceholderText = "Ví dụ: 29500000";
            txtImportPrice.Size = new Size(206, 24);
            txtImportPrice.TabIndex = 1;

            lblSellingPrice.AutoSize = true;
            lblSellingPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSellingPrice.ForeColor = Color.FromArgb(51, 65, 85);
            lblSellingPrice.Location = new Point(246, 32);
            lblSellingPrice.Name = "lblSellingPrice";
            lblSellingPrice.Size = new Size(92, 15);
            lblSellingPrice.TabIndex = 2;
            lblSellingPrice.Text = "Giá bán (VNĐ)";

            txtSellingPrice.Font = new Font("Segoe UI", 9.5F);
            txtSellingPrice.Location = new Point(246, 54);
            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.PlaceholderText = "Ví dụ: 32990000";
            txtSellingPrice.Size = new Size(206, 24);
            txtSellingPrice.TabIndex = 3;

            lblWarranty.AutoSize = true;
            lblWarranty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWarranty.ForeColor = Color.FromArgb(51, 65, 85);
            lblWarranty.Location = new Point(472, 32);
            lblWarranty.Name = "lblWarranty";
            lblWarranty.Size = new Size(118, 15);
            lblWarranty.TabIndex = 4;
            lblWarranty.Text = "Thời hạn bảo hành";

            cboWarranty.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWarranty.Font = new Font("Segoe UI", 9.5F);
            cboWarranty.FormattingEnabled = true;
            cboWarranty.Items.AddRange(new object[] { "12 tháng", "18 tháng", "24 tháng", "36 tháng" });
            cboWarranty.Location = new Point(472, 54);
            cboWarranty.Name = "cboWarranty";
            cboWarranty.Size = new Size(202, 24);
            cboWarranty.TabIndex = 5;

            // pnlFooter
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(pnlFooterDivider);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnReset);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 516);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(740, 64);
            pnlFooter.TabIndex = 2;

            pnlFooterDivider.BackColor = Color.FromArgb(226, 232, 240);
            pnlFooterDivider.Dock = DockStyle.Top;
            pnlFooterDivider.Location = new Point(0, 0);
            pnlFooterDivider.Name = "pnlFooterDivider";
            pnlFooterDivider.Size = new Size(740, 1);
            pnlFooterDivider.TabIndex = 3;

            btnSave.BackColor = Color.FromArgb(37, 99, 235);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(372, 13);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Lưu sản phẩm";
            btnSave.UseVisualStyleBackColor = false;

            btnReset.BackColor = Color.FromArgb(241, 245, 249);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnReset.FlatAppearance.BorderSize = 1;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReset.ForeColor = Color.FromArgb(30, 41, 59);
            btnReset.Location = new Point(500, 13);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(108, 38);
            btnReset.TabIndex = 1;
            btnReset.Text = "Làm mới";
            btnReset.UseVisualStyleBackColor = false;

            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(618, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = false;

            // FrmProductDetail
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(740, 580);
            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmProductDetail";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết sản phẩm - Điện thoại & Laptop";
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            grpCommercialInfo.ResumeLayout(false);
            grpCommercialInfo.PerformLayout();
            grpDeviceConfig.ResumeLayout(false);
            grpDeviceConfig.PerformLayout();
            grpBasicInfo.ResumeLayout(false);
            grpBasicInfo.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblDialogTitle;
        private Label lblDialogSubtitle;
        private Panel pnlBody;
        private GroupBox grpBasicInfo;
        private Label lblProductId;
        private TextBox txtProductId;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblDeviceType;
        private ComboBox cboDeviceType;
        private Label lblBrand;
        private ComboBox cboBrand;
        private GroupBox grpDeviceConfig;
        private Label lblCpu;
        private TextBox txtCpu;
        private Label lblRam;
        private ComboBox cboRam;
        private Label lblSsd;
        private ComboBox cboSsd;
        private Label lblScreen;
        private TextBox txtScreen;
        private GroupBox grpCommercialInfo;
        private Label lblImportPrice;
        private TextBox txtImportPrice;
        private Label lblSellingPrice;
        private TextBox txtSellingPrice;
        private Label lblWarranty;
        private ComboBox cboWarranty;
        private Panel pnlFooter;
        private Panel pnlFooterDivider;
        private Button btnSave;
        private Button btnReset;
        private Button btnCancel;
    }
}
