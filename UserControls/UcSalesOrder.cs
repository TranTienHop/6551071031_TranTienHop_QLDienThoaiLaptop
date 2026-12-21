using System.Text;
using _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.UserControls
{
    public partial class UcSalesOrder : UserControl
    {
        private sealed class ProductCard
        {
            public required Panel Panel { get; init; }
            public required Label NameLabel { get; init; }
            public required Label PriceLabel { get; init; }
            public required Label StockLabel { get; init; }
            public required Button AddButton { get; init; }
            public required string DeviceType { get; init; }
            public required string ProductId { get; init; }

            public string Name => NameLabel.Text;
            public decimal Price => MoneyHelper.Parse(PriceLabel.Text);

            public int Stock
            {
                get => MoneyHelper.ParseInt(StockLabel.Text);
                set
                {
                    StockLabel.Text = $"Tồn kho: {value} máy";
                    AddButton.Enabled = value > 0;
                }
            }
        }

        private readonly List<ProductCard> _cards = new();
        private int _invoiceSequence = 5;

        public UcSalesOrder()
        {
            InitializeComponent();
            LoadSampleDisplayData();
            InitializeCards();
            RefreshCardStocks();
            txtSelectedQty.ReadOnly = true;
            txtDiscount.KeyPress += MoneyHelper.AllowDigitsOnly;
            txtDiscount.Leave += MoneyHelper.FormatOnLeave;
            RecalculateTotals();
        }

        private void LoadSampleDisplayData()
        {
            cboDeviceType.SelectedIndex = 0;
            cboPaymentMethod.SelectedIndex = 0;
        }

        private void InitializeCards()
        {
            BuildCatalogCards();
        }

        private void BuildCatalogCards()
        {
            flpProductCards.SuspendLayout();
            flpProductCards.Controls.Clear();
            _cards.Clear();

            foreach (var product in ProductCatalog.GetAll())
            {
                var panel = new Panel
                {
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 8, 8),
                    Size = new Size(184, 226)
                };

                var pic = new PictureBox
                {
                    BackColor = Color.FromArgb(248, 250, 252),
                    Location = new Point(10, 10),
                    Size = new Size(162, 82),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = ProductCatalog.LoadImage(product.ImageFileName)
                };

                var lblName = new Label
                {
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Location = new Point(10, 98),
                    Size = new Size(162, 36),
                    Text = product.Name
                };

                var lblPrice = new Label
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(37, 99, 235),
                    Location = new Point(10, 136),
                    Size = new Size(162, 20),
                    Text = MoneyHelper.ToMoney(product.SellingPrice)
                };

                var lblStock = new Label
                {
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Location = new Point(10, 158),
                    Size = new Size(162, 18),
                    Text = "Tồn kho: 0 máy"
                };

                var btnAdd = new Button
                {
                    BackColor = Color.FromArgb(30, 58, 95),
                    Cursor = Cursors.Hand,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(10, 182),
                    Size = new Size(162, 32),
                    Text = "+ Thêm vào giỏ",
                    UseVisualStyleBackColor = false
                };
                btnAdd.FlatAppearance.BorderSize = 0;
                btnAdd.Click += BtnCardAdd_Click;

                panel.Controls.Add(btnAdd);
                panel.Controls.Add(lblStock);
                panel.Controls.Add(lblPrice);
                panel.Controls.Add(lblName);
                panel.Controls.Add(pic);
                flpProductCards.Controls.Add(panel);

                AddCard(panel, lblName, lblPrice, lblStock, btnAdd, product.DeviceType, product.Id);
            }

            flpProductCards.ResumeLayout();
            FilterCards();
        }

        private void AddCard(Panel panel, Label name, Label price, Label stock, Button addButton, string deviceType, string productId)
        {
            var card = new ProductCard
            {
                Panel = panel,
                NameLabel = name,
                PriceLabel = price,
                StockLabel = stock,
                AddButton = addButton,
                DeviceType = deviceType,
                ProductId = productId
            };
            addButton.Tag = card;
            _cards.Add(card);
        }

        private void TxtSearchProduct_TextChanged(object? sender, EventArgs e) => FilterCards();

        private void CboDeviceType_SelectedIndexChanged(object? sender, EventArgs e) => FilterCards();

        private void BtnIncreaseQty_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Mỗi dòng giỏ hàng là 1 máy theo IMEI.\nMuốn bán thêm máy cùng loại, hãy chọn IMEI khác từ danh sách sản phẩm.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDecreaseQty_Click(object? sender, EventArgs e) => BtnRemoveCartItem_Click(sender, e);

        private void TxtDiscount_TextChanged(object? sender, EventArgs e) => RecalculateTotals();

        private void UcSalesOrder_VisibleChanged(object? sender, EventArgs e)
        {
            if (Visible)
            {
                BuildCatalogCards();
                RefreshCardStocks();
            }
        }

        private void RefreshCardStocks()
        {
            foreach (var card in _cards)
            {
                var inCart = GetCartImeis()
                    .Count(imei =>
                    {
                        var unit = ImeiStore.Find(imei);
                        return unit != null && unit.ProductId.Equals(card.ProductId, StringComparison.OrdinalIgnoreCase);
                    });
                card.Stock = Math.Max(0, ImeiStore.CountAvailable(card.ProductId) - inCart);
            }
        }

        private void FilterCards()
        {
            var keyword = txtSearchProduct.Text.Trim();
            var deviceType = cboDeviceType.SelectedIndex > 0 ? cboDeviceType.Text : null;

            foreach (var card in _cards)
            {
                card.Panel.Visible =
                    (keyword.Length == 0 || card.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    && (deviceType == null || card.DeviceType == deviceType);
            }
        }

        private void BtnCardAdd_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: ProductCard card })
            {
                return;
            }

            var cartImeis = GetCartImeis();
            var available = ImeiStore.GetAvailable(card.ProductId)
                .Where(u => !cartImeis.Contains(u.Imei, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (available.Count == 0)
            {
                MessageBox.Show($"Sản phẩm \"{card.Name}\" không còn IMEI khả dụng trong kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshCardStocks();
                return;
            }

            var selectedImei = ShowImeiPicker(card.Name, available);
            if (selectedImei == null)
            {
                return;
            }

            var index = dgvCart.Rows.Add(card.Name, selectedImei, "1", MoneyHelper.ToMoney(card.Price), MoneyHelper.ToMoney(card.Price));
            var row = dgvCart.Rows[index];
            dgvCart.ClearSelection();
            row.Selected = true;
            dgvCart.CurrentCell = row.Cells[0];
            RefreshCardStocks();
            RecalculateTotals();
        }

        private string? ShowImeiPicker(string productName, IReadOnlyList<DeviceUnit> available)
        {
            using var dialog = new Form
            {
                Text = "Chọn IMEI / Serial",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(420, 220),
                Font = new Font("Segoe UI", 9.5F)
            };

            dialog.Controls.Add(new Label
            {
                Text = $"Chọn máy \"{productName}\" còn trong kho:",
                Location = new Point(16, 16),
                AutoSize = true
            });

            var cboImei = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 48),
                Size = new Size(388, 24),
                Font = new Font("Segoe UI", 10F)
            };
            cboImei.Items.AddRange(available.Select(u => u.Imei).Cast<object>().ToArray());
            cboImei.SelectedIndex = 0;
            dialog.Controls.Add(cboImei);

            dialog.Controls.Add(new Label
            {
                Text = "Mỗi IMEI chỉ bán được 1 lần. Máy đã bán sẽ không xuất hiện trong danh sách.",
                Location = new Point(16, 88),
                Size = new Size(388, 40),
                ForeColor = Color.FromArgb(71, 85, 105)
            });

            var btnOk = new Button { Text = "Thêm vào giỏ", Location = new Point(208, 160), Size = new Size(110, 34) };
            var btnCancel = new Button { Text = "Hủy", Location = new Point(326, 160), Size = new Size(78, 34), DialogResult = DialogResult.Cancel };
            btnOk.Click += (_, _) =>
            {
                if (cboImei.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn IMEI/Serial.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dialog.DialogResult = DialogResult.OK;
            };
            dialog.Controls.Add(btnOk);
            dialog.Controls.Add(btnCancel);
            dialog.AcceptButton = btnOk;
            dialog.CancelButton = btnCancel;

            return dialog.ShowDialog(FindForm()) == DialogResult.OK
                ? cboImei.SelectedItem?.ToString()
                : null;
        }

        private void DgvCart_SelectionChanged(object? sender, EventArgs e)
        {
            var row = GetSelectedCartRow();
            txtSelectedQty.Text = row == null ? "0" : "1";
        }

        private void DgvCart_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnRemoveCartItem_Click(sender, e);
                e.Handled = true;
            }
        }

        private void BtnRemoveCartItem_Click(object? sender, EventArgs e)
        {
            var row = GetSelectedCartRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa khỏi giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvCart.Rows.Remove(row);
            RefreshCardStocks();
            RecalculateTotals();
        }

        private void TxtCustomerPhone_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void BtnPay_Click(object? sender, EventArgs e)
        {
            if (!ValidateOrder())
            {
                return;
            }

            var grandTotal = GetGrandTotal();
            var confirm = $"Xác nhận thanh toán {MoneyHelper.ToMoney(grandTotal)} bằng hình thức \"{cboPaymentMethod.Text}\"?\nMỗi IMEI trong giỏ sẽ được đánh dấu đã bán.";
            if (MessageBox.Show(confirm, "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            _invoiceSequence++;
            var invoiceId = $"HD-{DateTime.Now:yyMMdd}-{_invoiceSequence:00}";
            var customerName = txtCustomerName.Text.Trim();
            var customerPhone = txtCustomerPhone.Text.Trim();
            var soldDate = DateTime.Now;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                var imei = row.Cells[colCartImei.Index].Value?.ToString() ?? string.Empty;
                var error = ImeiStore.TrySell(imei, invoiceId, customerName, customerPhone, soldDate);
                if (error != null)
                {
                    MessageBox.Show(error, "Không thể bán IMEI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            MessageBox.Show(
                $"Thanh toán thành công!\nMã hóa đơn: {invoiceId}\nSố máy (IMEI): {dgvCart.Rows.Count}\nTổng thanh toán: {MoneyHelper.ToMoney(grandTotal)}",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetOrder();
            RefreshCardStocks();
        }

        private void BtnPrintInvoice_Click(object? sender, EventArgs e)
        {
            if (!ValidateOrder())
            {
                return;
            }

            var builder = new StringBuilder();
            builder.AppendLine("TECHSTORE - HÓA ĐƠN BÁN HÀNG");
            builder.AppendLine($"Ngày: {DateTime.Now:dd/MM/yyyy HH:mm}");
            builder.AppendLine($"Khách hàng: {txtCustomerName.Text.Trim()} - {txtCustomerPhone.Text.Trim()}");
            builder.AppendLine("----------------------------------------");
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                builder.AppendLine($"{row.Cells[colCartProductName.Index].Value}");
                builder.AppendLine($"  IMEI/Serial: {row.Cells[colCartImei.Index].Value} — {row.Cells[colCartLineTotal.Index].Value}");
            }
            builder.AppendLine("----------------------------------------");
            builder.AppendLine($"Tổng tiền hàng: {lblSubTotalValue.Text}");
            builder.AppendLine($"Giảm giá: {MoneyHelper.ToMoney(MoneyHelper.Parse(txtDiscount.Text))}");
            builder.AppendLine($"Tổng thanh toán: {lblGrandTotalValue.Text}");
            builder.AppendLine($"Thanh toán: {cboPaymentMethod.Text}");

            MessageBox.Show(builder.ToString(), "Xem trước hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCancelOrder_Click(object? sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                ResetOrder();
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn hủy đơn hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ResetOrder();
                RefreshCardStocks();
            }
        }

        private bool ValidateOrder()
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return false;
            }

            var phoneDigits = txtCustomerPhone.Text.Count(char.IsDigit);
            if (phoneDigits < 10 || phoneDigits > 11)
            {
                MessageBox.Show("Số điện thoại không hợp lệ (10-11 chữ số).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerPhone.Focus();
                return false;
            }

            if (MoneyHelper.Parse(txtDiscount.Text) > GetSubTotal())
            {
                MessageBox.Show("Số tiền giảm giá không được lớn hơn tổng tiền hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiscount.Focus();
                return false;
            }

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                var imei = row.Cells[colCartImei.Index].Value?.ToString();
                var unit = ImeiStore.Find(imei);
                if (unit == null)
                {
                    MessageBox.Show($"IMEI/Serial \"{imei}\" không còn trong kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (unit.Status == DeviceUnitStatus.Sold)
                {
                    MessageBox.Show($"IMEI/Serial \"{imei}\" đã được bán trước đó. Mỗi IMEI chỉ bán 1 lần.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private void ResetOrder()
        {
            dgvCart.Rows.Clear();
            txtCustomerName.Clear();
            txtCustomerPhone.Clear();
            txtDiscount.Text = "0";
            txtSelectedQty.Text = "1";
            cboPaymentMethod.SelectedIndex = 0;
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            var subTotal = GetSubTotal();
            var totalQty = dgvCart.Rows.Count;

            lblCartCountBadge.Text = $"{totalQty} máy";
            lblSubTotalValue.Text = MoneyHelper.ToMoney(subTotal);
            lblGrandTotalValue.Text = MoneyHelper.ToMoney(GetGrandTotal());
        }

        private decimal GetSubTotal()
        {
            return dgvCart.Rows.Cast<DataGridViewRow>()
                .Sum(r => MoneyHelper.Parse(r.Cells[colCartLineTotal.Index].Value?.ToString()));
        }

        private decimal GetGrandTotal()
        {
            return Math.Max(0, GetSubTotal() - MoneyHelper.Parse(txtDiscount.Text));
        }

        private DataGridViewRow? GetSelectedCartRow()
        {
            return dgvCart.SelectedRows.Count > 0 ? dgvCart.SelectedRows[0] : dgvCart.CurrentRow;
        }

        private HashSet<string> GetCartImeis()
        {
            return dgvCart.Rows.Cast<DataGridViewRow>()
                .Select(r => r.Cells[colCartImei.Index].Value?.ToString() ?? string.Empty)
                .Where(s => s.Length > 0)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
    }
}
