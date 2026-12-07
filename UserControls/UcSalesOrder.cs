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
            RegisterEvents();
            RecalculateTotals();
        }

        private void LoadSampleDisplayData()
        {
            cboDeviceType.SelectedIndex = 0;
            cboPaymentMethod.SelectedIndex = 0;

            dgvCart.Rows.Add("iPhone 16 Pro Max 256GB", "1", "32.990.000 đ", "32.990.000 đ");
            dgvCart.Rows.Add("MacBook Air M3 13\" 16GB", "1", "32.490.000 đ", "32.490.000 đ");
        }

        private void InitializeCards()
        {
            AddCard(pnlCard1, lblCardName1, lblCardPrice1, lblCardStock1, btnCardAdd1, "Điện thoại");
            AddCard(pnlCard2, lblCardName2, lblCardPrice2, lblCardStock2, btnCardAdd2, "Điện thoại");
            AddCard(pnlCard3, lblCardName3, lblCardPrice3, lblCardStock3, btnCardAdd3, "Laptop");
            AddCard(pnlCard4, lblCardName4, lblCardPrice4, lblCardStock4, btnCardAdd4, "Laptop");
            AddCard(pnlCard5, lblCardName5, lblCardPrice5, lblCardStock5, btnCardAdd5, "Laptop");
            AddCard(pnlCard6, lblCardName6, lblCardPrice6, lblCardStock6, btnCardAdd6, "Điện thoại");
        }

        private void AddCard(Panel panel, Label name, Label price, Label stock, Button addButton, string deviceType)
        {
            var card = new ProductCard
            {
                Panel = panel,
                NameLabel = name,
                PriceLabel = price,
                StockLabel = stock,
                AddButton = addButton,
                DeviceType = deviceType
            };
            addButton.Tag = card;
            addButton.Click += BtnCardAdd_Click;
            _cards.Add(card);
        }

        private void RegisterEvents()
        {
            txtSearchProduct.TextChanged += (_, _) => FilterCards();
            cboDeviceType.SelectedIndexChanged += (_, _) => FilterCards();

            dgvCart.SelectionChanged += DgvCart_SelectionChanged;
            dgvCart.KeyDown += DgvCart_KeyDown;
            btnIncreaseQty.Click += (_, _) => ChangeSelectedQuantity(GetSelectedQuantity() + 1);
            btnDecreaseQty.Click += (_, _) => ChangeSelectedQuantity(GetSelectedQuantity() - 1);
            txtSelectedQty.KeyPress += MoneyHelper.AllowDigitsOnly;
            txtSelectedQty.KeyDown += TxtSelectedQty_KeyDown;
            txtSelectedQty.Leave += (_, _) => ApplyTypedQuantity();
            btnRemoveCartItem.Click += BtnRemoveCartItem_Click;

            txtCustomerPhone.KeyPress += TxtCustomerPhone_KeyPress;
            txtDiscount.KeyPress += MoneyHelper.AllowDigitsOnly;
            txtDiscount.Leave += MoneyHelper.FormatOnLeave;
            txtDiscount.TextChanged += (_, _) => RecalculateTotals();

            btnPay.Click += BtnPay_Click;
            btnPrintInvoice.Click += BtnPrintInvoice_Click;
            btnCancelOrder.Click += BtnCancelOrder_Click;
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

            var row = FindCartRow(card.Name);
            var currentQty = row == null ? 0 : GetRowQuantity(row);

            if (currentQty + 1 > card.Stock)
            {
                MessageBox.Show($"Sản phẩm \"{card.Name}\" chỉ còn {card.Stock} máy trong kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (row == null)
            {
                var index = dgvCart.Rows.Add(card.Name, "1", MoneyHelper.ToMoney(card.Price), MoneyHelper.ToMoney(card.Price));
                row = dgvCart.Rows[index];
            }
            else
            {
                SetRowQuantity(row, currentQty + 1);
            }

            dgvCart.ClearSelection();
            row.Selected = true;
            dgvCart.CurrentCell = row.Cells[0];
            RecalculateTotals();
        }

        private void DgvCart_SelectionChanged(object? sender, EventArgs e)
        {
            var row = GetSelectedCartRow();
            txtSelectedQty.Text = row == null ? "1" : GetRowQuantity(row).ToString();
        }

        private void DgvCart_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                BtnRemoveCartItem_Click(sender, e);
                e.Handled = true;
            }
        }

        private void TxtSelectedQty_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ApplyTypedQuantity();
                e.SuppressKeyPress = true;
            }
        }

        private void ApplyTypedQuantity()
        {
            ChangeSelectedQuantity(MoneyHelper.ParseInt(txtSelectedQty.Text));
        }

        private int GetSelectedQuantity()
        {
            var row = GetSelectedCartRow();
            return row == null ? 0 : GetRowQuantity(row);
        }

        private void ChangeSelectedQuantity(int quantity)
        {
            var row = GetSelectedCartRow();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trong giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var stock = FindCard(row)?.Stock ?? int.MaxValue;
            if (quantity < 1)
            {
                quantity = 1;
            }
            else if (quantity > stock)
            {
                MessageBox.Show($"Số lượng tối đa trong kho là {stock} máy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                quantity = stock;
            }

            SetRowQuantity(row, quantity);
            txtSelectedQty.Text = quantity.ToString();
            RecalculateTotals();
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
            var confirm = $"Xác nhận thanh toán {MoneyHelper.ToMoney(grandTotal)} bằng hình thức \"{cboPaymentMethod.Text}\"?";
            if (MessageBox.Show(confirm, "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                var card = FindCard(row);
                if (card != null)
                {
                    card.Stock -= GetRowQuantity(row);
                }
            }

            _invoiceSequence++;
            var invoiceId = $"HD-{DateTime.Now:yyMMdd}-{_invoiceSequence:00}";
            MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: {invoiceId}\nTổng thanh toán: {MoneyHelper.ToMoney(grandTotal)}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetOrder();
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
                builder.AppendLine($"{row.Cells[colCartProductName.Index].Value} x{GetRowQuantity(row)}: {row.Cells[colCartLineTotal.Index].Value}");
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
            var totalQty = dgvCart.Rows.Cast<DataGridViewRow>().Sum(GetRowQuantity);

            lblCartCountBadge.Text = $"{totalQty} sản phẩm";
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

        private DataGridViewRow? FindCartRow(string productName)
        {
            return dgvCart.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => Equals(r.Cells[colCartProductName.Index].Value, productName));
        }

        private ProductCard? FindCard(DataGridViewRow row)
        {
            var name = row.Cells[colCartProductName.Index].Value?.ToString();
            return _cards.FirstOrDefault(c => c.Name == name);
        }

        private int GetRowQuantity(DataGridViewRow row)
        {
            return MoneyHelper.ParseInt(row.Cells[colCartQty.Index].Value?.ToString());
        }

        private void SetRowQuantity(DataGridViewRow row, int quantity)
        {
            var unitPrice = MoneyHelper.Parse(row.Cells[colCartUnitPrice.Index].Value?.ToString());
            row.Cells[colCartQty.Index].Value = quantity.ToString();
            row.Cells[colCartLineTotal.Index].Value = MoneyHelper.ToMoney(unitPrice * quantity);
        }
    }
}
