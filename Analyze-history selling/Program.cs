using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace SalesAnalysisApp
{
    // Модель товару
    public class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int QuantitySold { get; set; }
        public decimal TotalRevenue => Price * QuantitySold;
    }

    // Головна форма з вкладками
    public class MainForm : Form
    {
        private TabControl tabControl;
        private AddProductForm addProductTab;
        private SalesForm salesTab;
        private AnalysisForm analysisTab;
        private Button themeToggleBtn;
        private bool isDarkTheme = false;
        private List<Product> products = new List<Product>();
        private List<string> categories = new List<string>();

        public MainForm()
        {
            InitializeUI();
            LoadCategories();
        }

        private void InitializeUI()
        {
            Text = "Система аналізу продажу товарів";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            themeToggleBtn = new Button
            {
                Text = "Темна тема",
                Location = new Point(10, 10),
                Size = new Size(120, 30)
            };
            themeToggleBtn.Click += ToggleTheme;
            Controls.Add(themeToggleBtn);

            tabControl = new TabControl
            {
                Location = new Point(10, 50),
                Size = new Size(760, 500)
            };

            addProductTab = new AddProductForm(this);
            salesTab = new SalesForm(this);
            analysisTab = new AnalysisForm(this);

            TabPage tab1 = new TabPage("Додати товар");
            tab1.Controls.Add(addProductTab);
            addProductTab.Dock = DockStyle.Fill;

            TabPage tab2 = new TabPage("Продажі");
            tab2.Controls.Add(salesTab);
            salesTab.Dock = DockStyle.Fill;

            TabPage tab3 = new TabPage("Аналіз");
            tab3.Controls.Add(analysisTab);
            analysisTab.Dock = DockStyle.Fill;

            tabControl.TabPages.AddRange(new[] { tab1, tab2, tab3 });
            Controls.Add(tabControl);

            ApplyTheme();
        }

        private void LoadCategories()
        {
            string categoriesFile = "categories.json";

            if (!File.Exists(categoriesFile))
            {
                categories = new List<string> { "Електроніка", "Одяг", "Продукти", "Меблі", "Інструменти" };
                SaveCategories();
            }
            else
            {
                string json = File.ReadAllText(categoriesFile);
                categories = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
        }

        private void SaveCategories()
        {
            string json = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("categories.json", json);
        }

        private void ToggleTheme(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;
            themeToggleBtn.Text = isDarkTheme ? "Світла тема" : "Темна тема";
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            Color backColor = isDarkTheme ? Color.FromArgb(45, 45, 48) : Color.White;
            Color foreColor = isDarkTheme ? Color.White : Color.Black;
            Color controlBack = isDarkTheme ? Color.FromArgb(62, 62, 66) : Color.WhiteSmoke;

            BackColor = backColor;
            ForeColor = foreColor;

            themeToggleBtn.BackColor = controlBack;
            themeToggleBtn.ForeColor = foreColor;

            tabControl.BackColor = backColor;
            foreach (TabPage tab in tabControl.TabPages)
            {
                tab.BackColor = backColor;
                tab.ForeColor = foreColor;
            }

            addProductTab.ApplyTheme(isDarkTheme, backColor, foreColor, controlBack);
            salesTab.ApplyTheme(isDarkTheme, backColor, foreColor, controlBack);
            analysisTab.ApplyTheme(isDarkTheme, backColor, foreColor, controlBack);
        }

        public List<Product> GetProducts() => products;
        public List<string> GetCategories() => categories;
    }

    // Форма додавання товару
    public class AddProductForm : UserControl
    {
        private MainForm mainForm;
        private TextBox nameBox;
        private ComboBox categoryBox;
        private NumericUpDown priceBox;
        private Button addBtn;
        private ListBox productsList;

        public AddProductForm(MainForm parent)
        {
            mainForm = parent;
            InitializeUI();
        }

        private void InitializeUI()
        {
            Label nameLabel = new Label { Text = "Найменування товару:", Location = new Point(20, 20), Size = new Size(150, 20) };
            nameBox = new TextBox { Location = new Point(180, 20), Size = new Size(200, 25) };

            Label categoryLabel = new Label { Text = "Категорія:", Location = new Point(20, 60), Size = new Size(150, 20) };
            categoryBox = new ComboBox { Location = new Point(180, 60), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            Label priceLabel = new Label { Text = "Ціна:", Location = new Point(20, 100), Size = new Size(150, 20) };
            priceBox = new NumericUpDown { Location = new Point(180, 100), Size = new Size(200, 25), DecimalPlaces = 2, Maximum = 1000000 };

            addBtn = new Button { Text = "Додати товар", Location = new Point(180, 140), Size = new Size(120, 30) };
            addBtn.Click += AddProduct;

            productsList = new ListBox { Location = new Point(20, 200), Size = new Size(700, 250) };

            Controls.AddRange(new Control[] { nameLabel, nameBox, categoryLabel, categoryBox, priceLabel, priceBox, addBtn, productsList });
        }

        private void AddProduct(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Введіть найменування товару!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (categoryBox.SelectedItem == null)
            {
                MessageBox.Show("Оберіть категорію!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = new Product
            {
                Name = nameBox.Text,
                Category = categoryBox.SelectedItem.ToString(),
                Price = priceBox.Value,
                QuantitySold = 0
            };

            mainForm.GetProducts().Add(product);
            UpdateProductsList();

            nameBox.Clear();
            priceBox.Value = 0;
            MessageBox.Show("Товар успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateProductsList()
        {
            productsList.Items.Clear();
            foreach (var product in mainForm.GetProducts())
            {
                productsList.Items.Add($"{product.Name} - {product.Category} - {product.Price:C}");
            }
        }

        public void ApplyTheme(bool isDark, Color backColor, Color foreColor, Color controlBack)
        {
            BackColor = backColor;
            ForeColor = foreColor;

            foreach (Control control in Controls)
            {
                if (control is TextBox || control is ComboBox || control is NumericUpDown || control is ListBox)
                {
                    control.BackColor = controlBack;
                    control.ForeColor = foreColor;
                }
                else if (control is Button)
                {
                    control.BackColor = controlBack;
                    control.ForeColor = foreColor;
                }
                else
                {
                    control.ForeColor = foreColor;
                }
            }

            categoryBox.DataSource = null;
            categoryBox.DataSource = mainForm.GetCategories();
        }
    }

    // Форма продажів
    public class SalesForm : UserControl
    {
        private MainForm mainForm;
        private ComboBox productBox;
        private NumericUpDown quantityBox;
        private Button sellBtn;
        private ListBox salesList;

        public SalesForm(MainForm parent)
        {
            mainForm = parent;
            InitializeUI();
        }

        private void InitializeUI()
        {
            Label productLabel = new Label { Text = "Оберіть товар:", Location = new Point(20, 20), Size = new Size(150, 20) };
            productBox = new ComboBox { Location = new Point(180, 20), Size = new Size(300, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            Label quantityLabel = new Label { Text = "Кількість продажів:", Location = new Point(20, 60), Size = new Size(150, 20) };
            quantityBox = new NumericUpDown { Location = new Point(180, 60), Size = new Size(100, 25), Minimum = 1, Maximum = 10000 };

            sellBtn = new Button { Text = "Зареєструвати продаж", Location = new Point(180, 100), Size = new Size(150, 30) };
            sellBtn.Click += RegisterSale;

            salesList = new ListBox { Location = new Point(20, 160), Size = new Size(700, 290) };

            Controls.AddRange(new Control[] { productLabel, productBox, quantityLabel, quantityBox, sellBtn, salesList });
        }

        private void RegisterSale(object sender, EventArgs e)
        {
            if (productBox.SelectedItem == null)
            {
                MessageBox.Show("Оберіть товар!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = mainForm.GetProducts()[productBox.SelectedIndex];
            product.QuantitySold += (int)quantityBox.Value;

            UpdateSalesList();
            quantityBox.Value = 1;
            MessageBox.Show("Продаж зареєстровано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateProductsBox()
        {
            productBox.Items.Clear();
            foreach (var product in mainForm.GetProducts())
            {
                productBox.Items.Add($"{product.Name} ({product.Category}) - {product.Price:C}");
            }
        }

        private void UpdateSalesList()
        {
            salesList.Items.Clear();
            foreach (var product in mainForm.GetProducts().Where(p => p.QuantitySold > 0))
            {
                salesList.Items.Add($"{product.Name} - Продано: {product.QuantitySold} шт. - Виручка: {product.TotalRevenue:C}");
            }
        }

        public void ApplyTheme(bool isDark, Color backColor, Color foreColor, Color controlBack)
        {
            BackColor = backColor;
            ForeColor = foreColor;

            foreach (Control control in Controls)
            {
                if (control is ComboBox || control is NumericUpDown || control is ListBox)
                {
                    control.BackColor = controlBack;
                    control.ForeColor = foreColor;
                }
                else if (control is Button)
                {
                    control.BackColor = controlBack;
                    control.ForeColor = foreColor;
                }
                else
                {
                    control.ForeColor = foreColor;
                }
            }

            UpdateProductsBox();
            UpdateSalesList();
        }
    }

    // Форма аналізу
    public class AnalysisForm : UserControl
    {
        private MainForm mainForm;
        private ListBox topQuantityList;
        private ListBox topRevenueList;
        private Button refreshBtn;

        public AnalysisForm(MainForm parent)
        {
            mainForm = parent;
            InitializeUI();
        }

        private void InitializeUI()
        {
            Label topQuantityLabel = new Label { Text = "Топ-3 за кількістю продажів:", Location = new Point(20, 20), Size = new Size(300, 20), Font = new Font("Arial", 10, FontStyle.Bold) };
            topQuantityList = new ListBox { Location = new Point(20, 50), Size = new Size(340, 350) };

            Label topRevenueLabel = new Label { Text = "Топ-3 за виручкою:", Location = new Point(380, 20), Size = new Size(300, 20), Font = new Font("Arial", 10, FontStyle.Bold) };
            topRevenueList = new ListBox { Location = new Point(380, 50), Size = new Size(340, 350) };

            refreshBtn = new Button { Text = "Оновити аналіз", Location = new Point(300, 420), Size = new Size(150, 30) };
            refreshBtn.Click += (s, e) => UpdateAnalysis();

            Controls.AddRange(new Control[] { topQuantityLabel, topQuantityList, topRevenueLabel, topRevenueList, refreshBtn });
        }

        private void UpdateAnalysis()
        {
            topQuantityList.Items.Clear();
            topRevenueList.Items.Clear();

            var topByQuantity = mainForm.GetProducts()
                .OrderByDescending(p => p.QuantitySold)
                .Take(3)
                .ToList();

            var topByRevenue = mainForm.GetProducts()
                .OrderByDescending(p => p.TotalRevenue)
                .Take(3)
                .ToList();

            int rankQ = 1;
            foreach (var product in topByQuantity)
            {
                topQuantityList.Items.Add($"{rankQ}. {product.Name}");
                topQuantityList.Items.Add($"   Категорія: {product.Category}");
                topQuantityList.Items.Add($"   Продано: {product.QuantitySold} шт.");
                topQuantityList.Items.Add("");
                rankQ++;
            }

            int rankR = 1;
            foreach (var product in topByRevenue)
            {
                topRevenueList.Items.Add($"{rankR}. {product.Name}");
                topRevenueList.Items.Add($"   Категорія: {product.Category}");
                topRevenueList.Items.Add($"   Виручка: {product.TotalRevenue:C}");
                topRevenueList.Items.Add($"   (Ціна: {product.Price:C} × {product.QuantitySold} шт.)");
                topRevenueList.Items.Add("");
                rankR++;
            }
        }

        public void ApplyTheme(bool isDark, Color backColor, Color foreColor, Color controlBack)
        {
            BackColor = backColor;
            ForeColor = foreColor;

            foreach (Control control in Controls)
            {
                if (control is ListBox)
                {
                    control.BackColor = controlBack;
                    control.ForeColor = foreColor;
                }
                else if (control is Button)
                {
                    control.BackColor = controlBack;
                    control.ForeColor = foreColor;
                }
                else
                {
                    control.ForeColor = foreColor;
                }
            }

            UpdateAnalysis();
        }
    }

    // Точка входу
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}