using WarehouseSystem.Models;
using WarehouseSystem.Services;

namespace WarehouseSystem.Forms
{
    /// <summary>Форма добавления и редактирования товара.</summary>
    public class ProductForm : Form
    {
        private TextBox _name, _article, _unit, _location, _supplier, _description;
        private NumericUpDown _price, _total, _available, _min;
        private ComboBox _category, _status;

        public Product Product { get; private set; }

        public ProductForm(Product product = null)
        {
            Product = product?.Clone();
            BuildUi();
            if (Product != null) FillFields();
        }

        private void BuildUi()
        {
            Text = Product == null ? "Новый товар" : "Редактирование товара";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 470);
            Font = new Font("Segoe UI", 9f);

            int y = 20;
            _name = AddText("Наименование:", ref y);
            _article = AddText("Артикул:", ref y);

            _category = AddCombo("Категория:", ref y);
            _category.DataSource = Enum.GetValues(typeof(Category));

            _unit = AddText("Единица измерения:", ref y);
            _unit.Text = "шт";

            _price = AddNumeric("Цена:", ref y, 0, 100000000, 2);
            _total = AddNumeric("Всего на складе:", ref y, 0, 1000000, 0);
            _available = AddNumeric("Доступно:", ref y, 0, 1000000, 0);
            _min = AddNumeric("Минимальный остаток:", ref y, 0, 1000000, 0);
            _location = AddText("Место хранения:", ref y);
            _supplier = AddText("Поставщик:", ref y);

            _status = AddCombo("Статус:", ref y);
            _status.DataSource = Enum.GetValues(typeof(ProductStatus));

            _description = AddText("Описание:", ref y);

            var ok = new Button { Text = "Сохранить", Location = new Point(230, y + 10), Width = 90 };
            ok.Click += Save_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(330, y + 10), Width = 90, DialogResult = DialogResult.Cancel };
            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private TextBox AddText(string label, ref int y)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), AutoSize = true });
            var box = new TextBox { Location = new Point(180, y), Width = 240 };
            Controls.Add(box);
            y += 33;
            return box;
        }

        private NumericUpDown AddNumeric(string label, ref int y, decimal min, decimal max, int decimals)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), AutoSize = true });
            var num = new NumericUpDown { Location = new Point(180, y), Width = 240, Minimum = min, Maximum = max, DecimalPlaces = decimals };
            Controls.Add(num);
            y += 33;
            return num;
        }

        private ComboBox AddCombo(string label, ref int y)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), AutoSize = true });
            var combo = new ComboBox { Location = new Point(180, y), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(combo);
            y += 33;
            return combo;
        }

        private void FillFields()
        {
            _name.Text = Product.Name;
            _article.Text = Product.Article;
            _category.SelectedItem = Product.Category;
            _unit.Text = Product.Unit;
            _price.Value = Product.Price;
            _total.Value = Product.TotalQuantity;
            _available.Value = Product.AvailableQuantity;
            _min.Value = Product.MinQuantity;
            _location.Text = Product.Location;
            _supplier.Text = Product.Supplier;
            _status.SelectedItem = Product.Status;
            _description.Text = Product.Description;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            var product = Product?.Clone() ?? new Product();
            product.Name = _name.Text.Trim();
            product.Article = _article.Text.Trim();
            product.Category = (Category)_category.SelectedItem;
            product.Unit = _unit.Text.Trim();
            product.Price = _price.Value;
            product.TotalQuantity = (int)_total.Value;
            product.AvailableQuantity = (int)_available.Value;
            product.MinQuantity = (int)_min.Value;
            product.Location = _location.Text.Trim();
            product.Supplier = _supplier.Text.Trim();
            product.Status = (ProductStatus)_status.SelectedItem;
            product.Description = _description.Text.Trim();

            var errors = ValidationService.ValidateProduct(product);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product = product;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
