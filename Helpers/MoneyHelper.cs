using System.Globalization;
using System.Text;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop.Helpers
{
    internal static class MoneyHelper
    {
        private static readonly CultureInfo ViCulture = new("vi-VN");

        public static string ToNumber(decimal value) => value.ToString("N0", ViCulture);

        public static string ToMoney(decimal value) => ToNumber(value) + " đ";

        public static decimal Parse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }

            var digits = new string(text.Where(char.IsDigit).ToArray());
            return decimal.TryParse(digits, out var value) ? value : 0;
        }

        public static int ParseInt(string? text) => (int)Parse(text);

        public static void AllowDigitsOnly(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static void FormatOnLeave(object? sender, EventArgs e)
        {
            if (sender is TextBox textBox && !string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = ToNumber(Parse(textBox.Text));
            }
        }

        public static void ExportGridToCsv(DataGridView grid, string defaultFileName)
        {
            var rows = new List<string[]>
            {
                grid.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText).ToArray()
            };

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Visible && !row.IsNewRow)
                {
                    rows.Add(row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? string.Empty).ToArray());
                }
            }

            ExportToCsv(rows, defaultFileName);
        }

        public static void ExportToCsv(IEnumerable<string[]> rows, string defaultFileName)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = defaultFileName
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var builder = new StringBuilder();
            foreach (var row in rows)
            {
                builder.AppendLine(string.Join(",", row.Select(EscapeCsv)));
            }

            try
            {
                File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất file CSV thành công:\n" + dialog.FileName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsv(string value)
        {
            return value.Contains(',') || value.Contains('"') || value.Contains('\n')
                ? "\"" + value.Replace("\"", "\"\"") + "\""
                : value;
        }
    }
}
