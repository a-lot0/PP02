using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ShoesShop
{
    public partial class App : Application
    {
        static string conn = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ShoesShop;Integrated Security=True";

        public class User
        {
            public int Id { get; set; }
            public string Login { get; set; } = "";
            public string Password { get; set; } = "";
            public int RoleId { get; set; }
            public string FullName { get; set; } = "";
        }

        public class Product
        {
            public string Art { get; set; } = "";
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        public class Order
        {
            public int Id { get; set; }
            public string ProductArt { get; set; } = "";
            public int Quantity { get; set; }
        }

        public static User CurrentUser = new User();

        protected override void OnStartup(StartupEventArgs e)
        {
            new LoginWindow().Show();
        }

        public class LoginWindow : Window
        {
            TextBox txtLogin = new TextBox { Margin = new Thickness(5) };
            PasswordBox txtPass = new PasswordBox { Margin = new Thickness(5) };

            public LoginWindow()
            {
                Title = "Авторизация";
                Width = 300;
                Height = 250;
                WindowStartupLocation = WindowStartupLocation.CenterScreen;

                var sp = new StackPanel { Margin = new Thickness(10) };

                sp.Children.Add(new TextBlock { Text = "Вход в систему", FontSize = 18, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 20) });
                sp.Children.Add(new TextBlock { Text = "Логин:" });
                sp.Children.Add(txtLogin);
                sp.Children.Add(new TextBlock { Text = "Пароль:" });
                sp.Children.Add(txtPass);

                var btnLogin = new Button { Content = "Войти", Margin = new Thickness(0, 10, 0, 5), Padding = new Thickness(5) };
                btnLogin.Click += (s, e) =>
                {
                    try
                    {
                        using (var c = new SqlConnection(conn))
                        {
                            c.Open();
                            var cmd = new SqlCommand("SELECT * FROM Users WHERE Login=@l AND Password=@p", c);
                            cmd.Parameters.AddWithValue("@l", txtLogin.Text);
                            cmd.Parameters.AddWithValue("@p", txtPass.Password);
                            var r = cmd.ExecuteReader();

                            if (r.Read())
                            {
                                CurrentUser.Id = (int)r["Id"];
                                CurrentUser.Login = r["Login"].ToString();
                                CurrentUser.RoleId = (int)r["RoleId"];
                                CurrentUser.FullName = r["FullName"].ToString();
                                new MainWindow().Show();
                                Close();
                            }
                            else MessageBox.Show("Неверный логин или пароль!");
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка подключения к БД!");
                    }
                };
                sp.Children.Add(btnLogin);

                var btnGuest = new Button { Content = "Войти как гость", Padding = new Thickness(5) };
                btnGuest.Click += (s, e) =>
                {
                    CurrentUser = new User { RoleId = 3, FullName = "Гость" };
                    new MainWindow().Show();
                    Close();
                };
                sp.Children.Add(btnGuest);

                Content = sp;
            }
        }

        public class MainWindow : Window
        {
            public MainWindow()
            {
                Title = "Магазин обуви";
                Width = 900;
                Height = 500;
                WindowStartupLocation = WindowStartupLocation.CenterScreen;

                var dock = new DockPanel();

                var topPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(10) };
                topPanel.Children.Add(new TextBlock { Text = CurrentUser.FullName, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });

                var btnExit = new Button { Content = "Выйти", Padding = new Thickness(10, 5) };
                btnExit.Click += (s, e) => { new LoginWindow().Show(); Close(); };
                topPanel.Children.Add(btnExit);

                dock.Children.Add(topPanel);
                DockPanel.SetDock(topPanel, Dock.Top);

                var tabs = new TabControl();
                var tabProducts = new TabItem { Header = "Товары" };
                tabProducts.Content = new ProductView();
                tabs.Items.Add(tabProducts);

                if (CurrentUser.RoleId == 1 || CurrentUser.RoleId == 2)
                {
                    var tabOrders = new TabItem { Header = "Заказы" };
                    tabOrders.Content = new OrderView();
                    tabs.Items.Add(tabOrders);
                }

                dock.Children.Add(tabs);
                Content = dock;
            }
        }

        public class ProductView : UserControl
        {
            List<Product> allProducts = new List<Product>();
            DataGrid grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, Margin = new Thickness(5) };

            public ProductView()
            {
                var sp = new StackPanel();

                var topPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(5) };
                var txtSearch = new TextBox { Width = 200, Margin = new Thickness(5) };
                topPanel.Children.Add(txtSearch);

                if (CurrentUser.RoleId == 1)
                {
                    var btnAdd = new Button { Content = "Добавить", Margin = new Thickness(5, 0), Padding = new Thickness(10, 5) };
                    btnAdd.Click += (s, e) => { new ProductEditWindow().ShowDialog(); LoadData(); };
                    topPanel.Children.Add(btnAdd);

                    var btnDelete = new Button { Content = "Удалить", Padding = new Thickness(10, 5) };
                    btnDelete.Click += (s, e) =>
                    {
                        if (grid.SelectedItem is Product p)
                        {
                            if (MessageBox.Show($"Удалить {p.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                            {
                                try
                                {
                                    using (var c = new SqlConnection(conn))
                                    {
                                        c.Open();
                                        new SqlCommand($"DELETE FROM Products WHERE Art='{p.Art}'", c).ExecuteNonQuery();
                                    }
                                    LoadData();
                                }
                                catch { MessageBox.Show("Ошибка удаления!"); }
                            }
                        }
                    };
                    topPanel.Children.Add(btnDelete);
                }
                sp.Children.Add(topPanel);

                grid.Columns.Add(new DataGridTextColumn { Header = "Артикул", Binding = new System.Windows.Data.Binding("Art"), Width = 100 });
                grid.Columns.Add(new DataGridTextColumn { Header = "Наименование", Binding = new System.Windows.Data.Binding("Name"), Width = 250 });
                grid.Columns.Add(new DataGridTextColumn { Header = "Цена", Binding = new System.Windows.Data.Binding("Price"), Width = 100 });
                grid.Columns.Add(new DataGridTextColumn { Header = "Количество", Binding = new System.Windows.Data.Binding("Quantity"), Width = 100 });

                txtSearch.TextChanged += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtSearch.Text))
                        grid.ItemsSource = allProducts;
                    else
                        grid.ItemsSource = allProducts.Where(x => x.Name.ToLower().Contains(txtSearch.Text.ToLower())).ToList();
                };

                if (CurrentUser.RoleId == 1)
                {
                    grid.MouseDoubleClick += (s, e) =>
                    {
                        if (grid.SelectedItem is Product p)
                        {
                            new ProductEditWindow(p).ShowDialog();
                            LoadData();
                        }
                    };
                }

                sp.Children.Add(grid);
                Content = sp;
                LoadData();
            }

            void LoadData()
            {
                try
                {
                    allProducts = new List<Product>();
                    using (var c = new SqlConnection(conn))
                    {
                        c.Open();
                        var r = new SqlCommand("SELECT * FROM Products", c).ExecuteReader();
                        while (r.Read())
                        {
                            allProducts.Add(new Product
                            {
                                Art = r["Art"].ToString(),
                                Name = r["Name"].ToString(),
                                Price = (decimal)r["Price"],
                                Quantity = (int)r["Quantity"]
                            });
                        }
                    }
                    grid.ItemsSource = allProducts;
                }
                catch { MessageBox.Show("Ошибка загрузки товаров!"); }
            }
        }

        public class ProductEditWindow : Window
        {
            TextBox txtArt = new TextBox { IsReadOnly = true, Margin = new Thickness(5) };
            TextBox txtName = new TextBox { Margin = new Thickness(5) };
            TextBox txtPrice = new TextBox { Margin = new Thickness(5) };
            TextBox txtQuantity = new TextBox { Margin = new Thickness(5) };

            public ProductEditWindow(Product product = null)
            {
                Title = "Редактирование товара";
                Width = 350;
                Height = 300;
                WindowStartupLocation = WindowStartupLocation.CenterScreen;

                var sp = new StackPanel { Margin = new Thickness(10) };

                sp.Children.Add(new TextBlock { Text = "Артикул:" });
                sp.Children.Add(txtArt);
                sp.Children.Add(new TextBlock { Text = "Наименование:" });
                sp.Children.Add(txtName);
                sp.Children.Add(new TextBlock { Text = "Цена:" });
                sp.Children.Add(txtPrice);
                sp.Children.Add(new TextBlock { Text = "Количество:" });
                sp.Children.Add(txtQuantity);

                if (product != null)
                {
                    txtArt.Text = product.Art;
                    txtName.Text = product.Name;
                    txtPrice.Text = product.Price.ToString();
                    txtQuantity.Text = product.Quantity.ToString();
                }
                else
                {
                    txtArt.Text = "ART" + DateTime.Now.Ticks.ToString().Substring(0, 5);
                    txtQuantity.Text = "0";
                    txtPrice.Text = "0";
                }

                var btnSave = new Button { Content = "Сохранить", Margin = new Thickness(0, 10), Padding = new Thickness(10, 5) };
                btnSave.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        MessageBox.Show("Введите наименование!");
                        return;
                    }
                    if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                    {
                        MessageBox.Show("Цена должна быть >= 0!");
                        return;
                    }
                    if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
                    {
                        MessageBox.Show("Количество должно быть >= 0!");
                        return;
                    }

                    try
                    {
                        using (var c = new SqlConnection(conn))
                        {
                            c.Open();
                            if (product == null)
                            {
                                string sql = $"INSERT INTO Products (Art, Name, Price, Quantity) VALUES ('{txtArt.Text}', '{txtName.Text}', {price}, {quantity})";
                                new SqlCommand(sql, c).ExecuteNonQuery();
                            }
                            else
                            {
                                string sql = $"UPDATE Products SET Name='{txtName.Text}', Price={price}, Quantity={quantity} WHERE Art='{txtArt.Text}'";
                                new SqlCommand(sql, c).ExecuteNonQuery();
                            }
                        }
                        DialogResult = true;
                        Close();
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка сохранения!");
                    }
                };
                sp.Children.Add(btnSave);

                var btnCancel = new Button { Content = "Отмена", Padding = new Thickness(10, 5) };
                btnCancel.Click += (s, e) => { Close(); };
                sp.Children.Add(btnCancel);

                Content = sp;
            }
        }

        public class OrderView : UserControl
        {
            public OrderView()
            {
                var grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, Margin = new Thickness(5) };

                grid.Columns.Add(new DataGridTextColumn { Header = "№ заказа", Binding = new System.Windows.Data.Binding("Id"), Width = 100 });
                grid.Columns.Add(new DataGridTextColumn { Header = "Артикул", Binding = new System.Windows.Data.Binding("ProductArt"), Width = 150 });
                grid.Columns.Add(new DataGridTextColumn { Header = "Количество", Binding = new System.Windows.Data.Binding("Quantity"), Width = 100 });

                try
                {
                    var orders = new List<Order>();
                    using (var c = new SqlConnection(conn))
                    {
                        c.Open();
                        var r = new SqlCommand("SELECT * FROM Orders", c).ExecuteReader();
                        while (r.Read())
                        {
                            orders.Add(new Order
                            {
                                Id = (int)r["Id"],
                                ProductArt = r["ProductArt"].ToString(),
                                Quantity = (int)r["Quantity"]
                            });
                        }
                    }
                    grid.ItemsSource = orders;
                }
                catch { MessageBox.Show("Ошибка загрузки заказов!"); }

                Content = grid;
            }
        }
    }
}