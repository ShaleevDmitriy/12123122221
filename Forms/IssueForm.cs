using WarehouseSystem.Controllers;
using WarehouseSystem.Models;

namespace WarehouseSystem.Forms
{
    /// <summary>Форма оформления выдачи товара сотруднику.</summary>
    public class IssueForm : Form
    {
        private readonly ProductController _productController;
        private readonly EmployeeController _employeeController;
        private ComboBox _product, _employee;
        private NumericUpDown _quantity, _days;

        public int ProductId { get; private set; }
        public int EmployeeId { get; private set; }
        public int Quantity { get; private set; }
        public int Days { get; private set; }

        public IssueForm(ProductController productController, EmployeeController employeeController)
        {
            _productController = productController;
            _employeeController = employeeController;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Выдача товара";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(420, 230);
            Font = new Font("Segoe UI", 9f);

            Controls.Add(new Label { Text = "Товар:", Location = new Point(20, 25), AutoSize = true });
            _product = new ComboBox { Location = new Point(160, 22), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            _product.DataSource = _productController.Products.Where(p => p.IsAvailable).ToList();
            _product.DisplayMember = "Name";
            _product.ValueMember = "Id";
            Controls.Add(_product);

            Controls.Add(new Label { Text = "Сотрудник:", Location = new Point(20, 65), AutoSize = true });
            _employee = new ComboBox { Location = new Point(160, 62), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            _employee.DataSource = _employeeController.Employees.Where(e => e.IsActive).ToList();
            _employee.DisplayMember = "FullName";
            _employee.ValueMember = "Id";
            Controls.Add(_employee);

            Controls.Add(new Label { Text = "Количество:", Location = new Point(20, 105), AutoSize = true });
            _quantity = new NumericUpDown { Location = new Point(160, 102), Width = 100, Minimum = 1, Maximum = 100000, Value = 1 };
            Controls.Add(_quantity);

            Controls.Add(new Label { Text = "Срок (дней):", Location = new Point(20, 145), AutoSize = true });
            _days = new NumericUpDown { Location = new Point(160, 142), Width = 100, Minimum = 1, Maximum = 365, Value = 14 };
            Controls.Add(_days);

            var ok = new Button { Text = "Выдать", Location = new Point(210, 185), Width = 90 };
            ok.Click += Save_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(310, 185), Width = 90, DialogResult = DialogResult.Cancel };
            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (_product.SelectedItem is not Product product || _employee.SelectedItem is not Employee employee)
            {
                MessageBox.Show("Выберите товар и сотрудника.", "Выдача товара",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (product.AvailableQuantity < (int)_quantity.Value)
            {
                MessageBox.Show("Недостаточно товара на складе.", "Выдача товара",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductId = product.Id;
            EmployeeId = employee.Id;
            Quantity = (int)_quantity.Value;
            Days = (int)_days.Value;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
