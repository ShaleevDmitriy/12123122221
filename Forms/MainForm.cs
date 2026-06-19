using WarehouseSystem.Controllers;
using WarehouseSystem.Models;
using WarehouseSystem.Services;

namespace WarehouseSystem.Forms
{
    /// <summary>
    /// Главное окно приложения. Связывает контроллеры с представлением (DataGridView),
    /// реализует операции CRUD, выдачу/возврат, отчёты, отмену/повтор и автосохранение.
    /// </summary>
    public class MainForm : Form
    {
        private readonly User _user;
        private readonly DataService _dataService;
        private readonly ProductController _productController;
        private readonly EmployeeController _employeeController;
        private readonly IssueController _issueController;
        private readonly ExportService _exportService;
        private readonly UndoManager _undoManager;
        private readonly WarehouseState _state;

        private DataGridView _productGrid, _employeeGrid, _issueGrid;
        private TextBox _searchBox;
        private ComboBox _categoryFilter;
        private CheckBox _availableOnly;
        private ToolStripStatusLabel _statusLabel;
        private System.Windows.Forms.Timer _autoSaveTimer;

        public MainForm(User user)
        {
            _user = user;
            _dataService = new DataService();
            _productController = new ProductController(_dataService);
            _employeeController = new EmployeeController(_dataService);
            _issueController = new IssueController(_dataService, _productController, _employeeController);
            _exportService = new ExportService(_productController, _employeeController, _issueController);
            _state = new WarehouseState(_productController, _employeeController, _issueController);
            _undoManager = new UndoManager(_state);

            BuildUi();
            BindData();

            _productController.StatusChanged += (s, msg) => SetStatus(msg);
            _employeeController.StatusChanged += (s, msg) => SetStatus(msg);
            _issueController.StatusChanged += (s, msg) => SetStatus(msg);

            StartAutoSave();
        }

        private void BuildUi()
        {
            Text = $"Система складского учёта — пользователь: {_user.Login} ({_user.Role})";
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9f);
            KeyPreview = true;
            KeyDown += MainForm_KeyDown;

            // ----- Меню -----
            var menu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Сформировать отчёт...", null, (s, e) => OpenReports());
            fileMenu.DropDownItems.Add("Сохранить", null, (s, e) => SaveAll());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Close());

            var editMenu = new ToolStripMenuItem("Правка");
            editMenu.DropDownItems.Add("Отменить (Ctrl+Z)", null, (s, e) => Undo());
            editMenu.DropDownItems.Add("Повторить (Ctrl+Y)", null, (s, e) => Redo());

            var viewMenu = new ToolStripMenuItem("Вид");
            viewMenu.DropDownItems.Add("Статистика по категориям", null, (s, e) => new StatisticsForm(_productController).ShowDialog());

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (s, e) => new AboutForm().ShowDialog());

            menu.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, viewMenu, helpMenu });

            // ----- Панель инструментов -----
            var toolStrip = new ToolStrip();
            toolStrip.Items.Add(new ToolStripButton("Добавить", null, (s, e) => AddCurrent()));
            toolStrip.Items.Add(new ToolStripButton("Изменить", null, (s, e) => EditCurrent()));
            toolStrip.Items.Add(new ToolStripButton("Удалить", null, (s, e) => DeleteCurrent()));
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("Выдать товар", null, (s, e) => IssueProduct()));
            toolStrip.Items.Add(new ToolStripButton("Вернуть товар", null, (s, e) => ReturnProduct()));
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("Отчёт", null, (s, e) => OpenReports()));
            toolStrip.Items.Add(new ToolStripButton("Отменить", null, (s, e) => Undo()));
            toolStrip.Items.Add(new ToolStripButton("Повторить", null, (s, e) => Redo()));

            // ----- Панель фильтра -----
            var filterPanel = new Panel { Dock = DockStyle.Top, Height = 40 };
            filterPanel.Controls.Add(new Label { Text = "Поиск:", Location = new Point(8, 12), AutoSize = true });
            _searchBox = new TextBox { Location = new Point(60, 9), Width = 200 };
            _searchBox.TextChanged += (s, e) => ApplyProductFilter();
            filterPanel.Controls.Add(_searchBox);

            filterPanel.Controls.Add(new Label { Text = "Категория:", Location = new Point(280, 12), AutoSize = true });
            _categoryFilter = new ComboBox { Location = new Point(350, 9), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            _categoryFilter.Items.Add("Все");
            foreach (var c in Enum.GetValues(typeof(Category))) _categoryFilter.Items.Add(c);
            _categoryFilter.SelectedIndex = 0;
            _categoryFilter.SelectedIndexChanged += (s, e) => ApplyProductFilter();
            filterPanel.Controls.Add(_categoryFilter);

            _availableOnly = new CheckBox { Text = "Только в наличии", Location = new Point(520, 11), AutoSize = true };
            _availableOnly.CheckedChanged += (s, e) => ApplyProductFilter();
            filterPanel.Controls.Add(_availableOnly);

            // ----- Вкладки с таблицами -----
            var tabs = new TabControl { Dock = DockStyle.Fill };

            var productTab = new TabPage("Товары");
            _productGrid = CreateGrid();
            _productGrid.CellDoubleClick += (s, e) => EditCurrent();
            _productGrid.CellFormatting += ProductGrid_CellFormatting;
            productTab.Controls.Add(_productGrid);
            productTab.Controls.Add(filterPanel);

            var employeeTab = new TabPage("Сотрудники");
            _employeeGrid = CreateGrid();
            _employeeGrid.CellDoubleClick += (s, e) => EditCurrent();
            employeeTab.Controls.Add(_employeeGrid);

            var issueTab = new TabPage("Выдачи");
            _issueGrid = CreateGrid();
            _issueGrid.CellFormatting += IssueGrid_CellFormatting;
            issueTab.Controls.Add(_issueGrid);

            tabs.TabPages.AddRange(new[] { productTab, employeeTab, issueTab });

            // ----- Строка состояния -----
            var statusStrip = new StatusStrip();
            _statusLabel = new ToolStripStatusLabel("Готово");
            statusStrip.Items.Add(_statusLabel);

            Controls.Add(tabs);
            Controls.Add(toolStrip);
            Controls.Add(menu);
            Controls.Add(statusStrip);
            MainMenuStrip = menu;
        }

        private static DataGridView CreateGrid() => new()
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None
        };

        private void BindData()
        {
            _productGrid.DataSource = _productController.Products;
            _employeeGrid.DataSource = _employeeController.Employees;
            _issueGrid.DataSource = _issueController.Issues;

            SetHeaders();
        }

        private void SetHeaders()
        {
            void Set(DataGridView grid, string col, string header)
            {
                if (grid.Columns.Contains(col)) grid.Columns[col].HeaderText = header;
            }
            void Hide(DataGridView grid, params string[] cols)
            {
                foreach (var c in cols) if (grid.Columns.Contains(c)) grid.Columns[c].Visible = false;
            }

            Set(_productGrid, "Name", "Наименование");
            Set(_productGrid, "Article", "Артикул");
            Set(_productGrid, "Category", "Категория");
            Set(_productGrid, "Unit", "Ед.");
            Set(_productGrid, "Price", "Цена");
            Set(_productGrid, "TotalQuantity", "Всего");
            Set(_productGrid, "AvailableQuantity", "Доступно");
            Set(_productGrid, "MinQuantity", "Мин.");
            Set(_productGrid, "Status", "Статус");
            Set(_productGrid, "Location", "Место");
            Set(_productGrid, "Supplier", "Поставщик");
            Hide(_productGrid, "Id", "Description", "AddedDate", "IsAvailable", "IsLowStock");

            Set(_employeeGrid, "FullName", "ФИО");
            Set(_employeeGrid, "Position", "Должность");
            Set(_employeeGrid, "Department", "Подразделение");
            Set(_employeeGrid, "Phone", "Телефон");
            Set(_employeeGrid, "Email", "Email");
            Set(_employeeGrid, "TabNumber", "Таб. №");
            Set(_employeeGrid, "TotalDebt", "Задолженность");
            Set(_employeeGrid, "IsActive", "Активен");
            Hide(_employeeGrid, "Id", "FirstName", "LastName", "MiddleName", "HireDate");

            Set(_issueGrid, "ProductName", "Товар");
            Set(_issueGrid, "EmployeeName", "Сотрудник");
            Set(_issueGrid, "Quantity", "Кол-во");
            Set(_issueGrid, "IssueDate", "Выдан");
            Set(_issueGrid, "DueDate", "Срок возврата");
            Set(_issueGrid, "ReturnDate", "Возвращён");
            Set(_issueGrid, "Penalty", "Штраф");
            Set(_issueGrid, "IsReturned", "Возвращён?");
            Hide(_issueGrid, "Id", "ProductId", "EmployeeId", "Notes", "IsOverdue", "DaysOverdue");
        }

        private void ProductGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_productGrid.Columns[e.ColumnIndex].Name != "Status") return;
            if (e.Value is ProductStatus status)
            {
                e.CellStyle.ForeColor = status switch
                {
                    ProductStatus.OutOfStock => Color.Red,
                    ProductStatus.LowStock => Color.DarkOrange,
                    ProductStatus.WrittenOff => Color.Gray,
                    _ => Color.Green
                };
            }
        }

        private void IssueGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _issueController.Issues.Count) return;
            var issue = _issueController.Issues[e.RowIndex];
            if (issue.IsOverdue)
                e.CellStyle.ForeColor = Color.Red;
            else if (issue.IsReturned)
                e.CellStyle.ForeColor = Color.Gray;
        }

        // ----- Определение активной вкладки -----
        private TabControl Tabs => Controls.OfType<TabControl>().First();
        private int ActiveTab => Tabs.SelectedIndex;

        private void ApplyProductFilter()
        {
            Category? category = _categoryFilter.SelectedItem is Category c ? c : null;
            var result = _productController.SearchProducts(_searchBox.Text, category, _availableOnly.Checked);
            _productGrid.DataSource = new System.ComponentModel.BindingList<Product>(result);
            SetHeaders();
            SetStatus($"Найдено товаров: {result.Count}");
        }

        private void AddCurrent()
        {
            if (ActiveTab == 0)
            {
                using var form = new ProductForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _undoManager.SaveState();
                    _productController.AddProduct(form.Product);
                }
            }
            else if (ActiveTab == 1)
            {
                using var form = new EmployeeForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _undoManager.SaveState();
                    _employeeController.AddEmployee(form.Employee);
                }
            }
            else
            {
                IssueProduct();
            }
        }

        private void EditCurrent()
        {
            if (ActiveTab == 0 && _productGrid.CurrentRow?.DataBoundItem is Product product)
            {
                using var form = new ProductForm(product);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _undoManager.SaveState();
                    _productController.UpdateProduct(form.Product);
                }
            }
            else if (ActiveTab == 1 && _employeeGrid.CurrentRow?.DataBoundItem is Employee employee)
            {
                using var form = new EmployeeForm(employee);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _undoManager.SaveState();
                    _employeeController.UpdateEmployee(form.Employee);
                }
            }
        }

        private void DeleteCurrent()
        {
            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (ActiveTab == 0 && _productGrid.CurrentRow?.DataBoundItem is Product product)
            {
                _undoManager.SaveState();
                _productController.DeleteProduct(product.Id);
            }
            else if (ActiveTab == 1 && _employeeGrid.CurrentRow?.DataBoundItem is Employee employee)
            {
                _undoManager.SaveState();
                _employeeController.DeleteEmployee(employee.Id);
            }
        }

        private void IssueProduct()
        {
            using var form = new IssueForm(_productController, _employeeController);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _undoManager.SaveState();
                _issueController.IssueProduct(form.ProductId, form.EmployeeId, form.Quantity, form.Days);
            }
        }

        private void ReturnProduct()
        {
            if (_issueGrid.CurrentRow?.DataBoundItem is Issue issue && !issue.IsReturned)
            {
                _undoManager.SaveState();
                _issueController.ReturnProduct(issue.Id);
            }
            else
            {
                MessageBox.Show("Выберите невозвращённую выдачу на вкладке «Выдачи».", "Возврат товара",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenReports()
        {
            using var form = new ReportForm(_exportService);
            form.ShowDialog();
        }

        private void Undo()
        {
            if (_undoManager.Undo()) { SetStatus("Операция отменена."); SetHeaders(); }
            else SetStatus("Нечего отменять.");
        }

        private void Redo()
        {
            if (_undoManager.Redo()) { SetStatus("Операция повторена."); SetHeaders(); }
            else SetStatus("Нечего повторять.");
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Z) { Undo(); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.Y) { Redo(); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.S) { SaveAll(); e.Handled = true; }
        }

        private void SaveAll()
        {
            _dataService.SaveProducts(_productController.Products.ToList());
            _dataService.SaveEmployees(_employeeController.Employees.ToList());
            _dataService.SaveIssues(_issueController.Issues.ToList());
            SetStatus($"Данные сохранены ({DateTime.Now:HH:mm:ss}).");
        }

        private void StartAutoSave()
        {
            _autoSaveTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _autoSaveTimer.Tick += (s, e) => SaveAll();
            _autoSaveTimer.Start();
        }

        private void SetStatus(string message) => _statusLabel.Text = message;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveAll();
            Logger.LogInfo("Приложение завершает работу.");
            base.OnFormClosing(e);
        }
    }
}
