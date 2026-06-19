using WarehouseSystem.Models;
using WarehouseSystem.Services;

namespace WarehouseSystem.Forms
{
    /// <summary>Форма добавления и редактирования сотрудника.</summary>
    public class EmployeeForm : Form
    {
        private TextBox _lastName, _firstName, _middleName, _position, _department, _phone, _email, _tabNumber;
        private CheckBox _isActive;

        public Employee Employee { get; private set; }

        public EmployeeForm(Employee employee = null)
        {
            Employee = employee?.Clone();
            BuildUi();
            if (Employee != null) FillFields();
        }

        private void BuildUi()
        {
            Text = Employee == null ? "Новый сотрудник" : "Редактирование сотрудника";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 400);
            Font = new Font("Segoe UI", 9f);

            int y = 20;
            _lastName = AddText("Фамилия:", ref y);
            _firstName = AddText("Имя:", ref y);
            _middleName = AddText("Отчество:", ref y);
            _position = AddText("Должность:", ref y);
            _department = AddText("Подразделение:", ref y);
            _phone = AddText("Телефон:", ref y);
            _email = AddText("Email:", ref y);
            _tabNumber = AddText("Табельный номер:", ref y);

            _isActive = new CheckBox { Text = "Активен", Location = new Point(180, y), AutoSize = true, Checked = true };
            Controls.Add(_isActive);
            y += 35;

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

        private void FillFields()
        {
            _lastName.Text = Employee.LastName;
            _firstName.Text = Employee.FirstName;
            _middleName.Text = Employee.MiddleName;
            _position.Text = Employee.Position;
            _department.Text = Employee.Department;
            _phone.Text = Employee.Phone;
            _email.Text = Employee.Email;
            _tabNumber.Text = Employee.TabNumber;
            _isActive.Checked = Employee.IsActive;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            var employee = Employee?.Clone() ?? new Employee();
            employee.LastName = _lastName.Text.Trim();
            employee.FirstName = _firstName.Text.Trim();
            employee.MiddleName = _middleName.Text.Trim();
            employee.Position = _position.Text.Trim();
            employee.Department = _department.Text.Trim();
            employee.Phone = _phone.Text.Trim();
            employee.Email = _email.Text.Trim();
            employee.TabNumber = _tabNumber.Text.Trim();
            employee.IsActive = _isActive.Checked;

            var errors = ValidationService.ValidateEmployee(employee);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee = employee;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
