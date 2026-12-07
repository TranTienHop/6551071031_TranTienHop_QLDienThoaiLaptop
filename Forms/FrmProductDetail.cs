using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Forms
{
    public partial class FrmProductDetail : Form
    {
        private readonly string[]? _editingProduct;
        private readonly ICollection<string> _existingIds;

        public string[]? ProductValues { get; private set; }

        public FrmProductDetail() : this(null, Array.Empty<string>())
        {
        }

        /// <param name="product">Values in UcProductList grid column order; null to add a new product.</param>
        public FrmProductDetail(string[]? product, ICollection<string> existingIds)
        {
            InitializeComponent();
            _editingProduct = product;
            _existingIds = existingIds;
            InitializeDefaultSelections();
            RegisterEvents();

            if (product != null)
            {
                lblDialogTitle.Text = "CẬP NHẬT THÔNG TIN SẢN PHẨM";
                btnSave.Text = "Cập nhật";
                txtProductId.ReadOnly = true;
                FillProduct(product);
            }
        }

        private void InitializeDefaultSelections()
        {
            cboDeviceType.SelectedIndex = 0;
            cboBrand.SelectedIndex = 0;
            cboRam.SelectedIndex = 1;
            cboSsd.SelectedIndex = 1;
            cboWarranty.SelectedIndex = 0;
        }

        private void RegisterEvents()
        {
            CancelButton = btnCancel;
            btnSave.Click += BtnSave_Click;
            btnReset.Click += BtnReset_Click;
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            txtImportPrice.KeyPress += MoneyHelper.AllowDigitsOnly;
            txtSellingPrice.KeyPress += MoneyHelper.AllowDigitsOnly;
            txtImportPrice.Leave += MoneyHelper.FormatOnLeave;
            txtSellingPrice.Leave += MoneyHelper.FormatOnLeave;
            txtProductId.Leave += (_, _) => txtProductId.Text = txtProductId.Text.Trim().ToUpper();
        }

        private void FillProduct(string[] product)
        {
            txtProductId.Text = product[0];
            txtProductName.Text = product[1];
            SelectItem(cboDeviceType, product[2]);
            SelectItem(cboBrand, product[3]);
            txtCpu.Text = product[4];
            cboRam.Text = product[5];
            cboSsd.Text = product[6];
            txtImportPrice.Text = MoneyHelper.ToNumber(MoneyHelper.Parse(product[7]));
            txtSellingPrice.Text = MoneyHelper.ToNumber(MoneyHelper.Parse(product[8]));
            SelectItem(cboWarranty, product[10]);
        }

        private static void SelectItem(ComboBox comboBox, string value)
        {
            var index = comboBox.FindStringExact(value);
            if (index >= 0)
            {
                comboBox.SelectedIndex = index;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            var productId = txtProductId.Text.Trim().ToUpper();
            var importPrice = MoneyHelper.Parse(txtImportPrice.Text);
            var sellingPrice = MoneyHelper.Parse(txtSellingPrice.Text);

            if (string.IsNullOrEmpty(productId))
            {
                ShowValidation("Vui lòng nhập mã sản phẩm.", txtProductId);
                return;
            }

            if (_editingProduct == null && _existingIds.Contains(productId, StringComparer.OrdinalIgnoreCase))
            {
                ShowValidation("Mã sản phẩm \"" + productId + "\" đã tồn tại.", txtProductId);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                ShowValidation("Vui lòng nhập tên sản phẩm.", txtProductName);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCpu.Text))
            {
                ShowValidation("Vui lòng nhập thông tin CPU.", txtCpu);
                return;
            }

            if (string.IsNullOrWhiteSpace(cboRam.Text) || string.IsNullOrWhiteSpace(cboSsd.Text))
            {
                ShowValidation("Vui lòng chọn hoặc nhập RAM và bộ nhớ.", cboRam);
                return;
            }

            if (importPrice <= 0)
            {
                ShowValidation("Giá nhập phải lớn hơn 0.", txtImportPrice);
                return;
            }

            if (sellingPrice < importPrice)
            {
                ShowValidation("Giá bán không được nhỏ hơn giá nhập.", txtSellingPrice);
                return;
            }

            var stockQty = _editingProduct?[9] ?? "0";
            var status = _editingProduct?[11] ?? "Hết hàng";

            ProductValues = new[]
            {
                productId,
                txtProductName.Text.Trim(),
                cboDeviceType.Text,
                cboBrand.Text,
                txtCpu.Text.Trim(),
                cboRam.Text.Trim(),
                cboSsd.Text.Trim(),
                MoneyHelper.ToMoney(importPrice),
                MoneyHelper.ToMoney(sellingPrice),
                stockQty,
                cboWarranty.Text,
                status
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            if (_editingProduct != null)
            {
                FillProduct(_editingProduct);
                txtScreen.Clear();
                return;
            }

            txtProductId.Clear();
            txtProductName.Clear();
            txtCpu.Clear();
            txtScreen.Clear();
            txtImportPrice.Clear();
            txtSellingPrice.Clear();
            InitializeDefaultSelections();
            txtProductId.Focus();
        }

        private static void ShowValidation(string message, Control control)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}
