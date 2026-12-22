using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using _2laaaabaaa.patterns;

namespace _2laaaabaaa
{
    public class Form1 : Form
    {
        private Dictionary<string, Box> _userOrders = new Dictionary<string, Box>();
        private ComboBox _cbUsers;
        private Panel _pnlVisualOrder;

        public Form1()
        {
            Text = "Лабораторная работа №2: Интерактивные структурные паттерны";
            Size = new Size(1150, 900);
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(245, 245, 245);

            var tabControl = new TabControl { Dock = DockStyle.Fill };
            tabControl.TabPages.Add(CreateCompositeTab());
            tabControl.TabPages.Add(CreateAdapterTab());
            tabControl.TabPages.Add(CreateBridgeTab());
            tabControl.TabPages.Add(CreateFacadeTab());
            tabControl.TabPages.Add(CreateDecoratorTab());
            tabControl.TabPages.Add(CreateFlyweightTab());
            tabControl.TabPages.Add(CreateProxyTab());

            Controls.Add(tabControl);
        }

        // =========================================================================
        // 1. COMPOSITE: Вложенные коробки (Визуальный рендер)
        // =========================================================================
        private TabPage CreateCompositeTab()
        {
            var tab = new TabPage("1. Composite");

            var gbControl = new GroupBox { Text = "Управление", Left = 10, Top = 10, Width = 300, Height = 200 };
            var txtNewUser = new TextBox { Left = 10, Top = 25, Width = 150, Text = "Иван" };
            var btnAddUser = new Button { Text = "Создать заказ", Left = 170, Top = 23, Width = 110, BackColor = Color.LightGreen };
            _cbUsers = new ComboBox { Left = 10, Top = 55, Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };

            var txtProductName = new TextBox { Left = 10, Top = 90, Width = 150, Text = "Ноутбук" };
            var numPrice = new NumericUpDown { Left = 170, Top = 90, Width = 110, Maximum = 1000000, Value = 50000 };
            var btnAddProduct = new Button { Text = "Добавить товар", Left = 10, Top = 125, Width = 270, BackColor = Color.LightBlue };

            _pnlVisualOrder = new Panel { Left = 320, Top = 10, Width = 800, Height = 600, AutoScroll = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            btnAddUser.Click += (s, e) =>
            {
                string name = txtNewUser.Text.Trim();
                if (string.IsNullOrEmpty(name) || _userOrders.ContainsKey(name)) return;
                _userOrders[name] = new Box($"Заказ: {name}");
                _cbUsers.Items.Add(name);
                _cbUsers.SelectedIndex = _cbUsers.Items.Count - 1;
                RenderVisualOrder();
            };
            _cbUsers.SelectedIndexChanged += (s, e) => RenderVisualOrder();

            btnAddProduct.Click += (s, e) =>
            {
                if (_cbUsers.SelectedItem == null) return;
                string selectedUser = _cbUsers.SelectedItem.ToString();
                _userOrders[selectedUser].Add(new Product(txtProductName.Text, numPrice.Value));
                RenderVisualOrder();
            };

            gbControl.Controls.AddRange(new Control[] { txtNewUser, btnAddUser, _cbUsers, txtProductName, numPrice, btnAddProduct });
            tab.Controls.AddRange(new Control[] { gbControl, _pnlVisualOrder });
            return tab;
        }

        private void RenderVisualOrder()
        {
            _pnlVisualOrder.Controls.Clear();
            if (_cbUsers.SelectedItem == null) return;

            string user = _cbUsers.SelectedItem.ToString();
            var order = _userOrders[user];

            // Рисуем главную коробку
            var mainBox = new GroupBox
            {
                Text = $"📦 {order.Name} (Итого: {order.GetPrice()} руб.)",
                Left = 10,
                Top = 10,
                Width = 750,
                Height = 500,
                BackColor = Color.FromArgb(250, 250, 200),
                ForeColor = Color.DarkBlue
            };

            var flowPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), AutoScroll = true };
            mainBox.Controls.Add(flowPanel);
            _pnlVisualOrder.Controls.Add(mainBox);

            RenderBoxChildren(order, flowPanel);
        }

        private void RenderBoxChildren(Box box, FlowLayoutPanel container)
        {
            foreach (var child in box.Children)
            {
                if (child is Box subBox)
                {
                    var gbSub = new GroupBox { Text = $"📦 {subBox.Name}", Width = 200, Height = 150, BackColor = Color.FromArgb(220, 220, 250) };
                    var fpSub = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
                    gbSub.Controls.Add(fpSub);
                    RenderBoxChildren(subBox, fpSub);
                    container.Controls.Add(gbSub);
                }
                else
                {
                    var lbl = new Label { Text = $"📱 {child.Name}\n{child.GetPrice()}р", Width = 80, Height = 50, BackColor = Color.LightGreen, TextAlign = ContentAlignment.MiddleCenter, BorderStyle = BorderStyle.FixedSingle };
                    container.Controls.Add(lbl);
                }
            }
        }

        // =========================================================================
        // 2. ADAPTER: Анимация с диалогами
        // =========================================================================
        private TabPage CreateAdapterTab()
        {
            var tab = new TabPage("2. Adapter");

            var pnlTrack = new Panel { Left = 10, Top = 50, Width = 1000, Height = 150, BackColor = Color.DarkGray, BorderStyle = BorderStyle.Fixed3D };
            var lblObject = new Label { Text = "🚗", Font = new Font("Segoe UI", 40), AutoSize = true, Left = 0, Top = 30, BackColor = Color.Transparent };
            var lblSpeech = new Label { Text = "...", Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true, Left = 0, Top = 0, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(5) };

            pnlTrack.Controls.Add(lblSpeech);
            pnlTrack.Controls.Add(lblObject);
            lblSpeech.BringToFront();

            var btnCar = new Button { Text = "🚗 Машина", Left = 10, Top = 10, Width = 150, Height = 30, BackColor = Color.LightBlue };
            var btnDonkey = new Button { Text = "🐴 Осел (через Седло)", Left = 170, Top = 10, Width = 180, Height = 30, BackColor = Color.LightCoral };

            var txtLog = new TextBox { Left = 10, Top = 210, Width = 1000, Height = 200, Multiline = true, ReadOnly = true, Font = new Font("Consolas", 12) };

            var road = new Road("Шоссе");

            btnCar.Click += async (s, e) =>
            {
                txtLog.Clear(); btnCar.Enabled = false; btnDonkey.Enabled = false;
                lblObject.Text = "🚗"; lblObject.Left = 0;

                txtLog.AppendText("Система: Вызываю Drive() у Машины.\n");
                lblSpeech.Text = "Я умею ездить! Врум-врум!";
                await Task.Delay(1000);

                for (int i = 0; i < pnlTrack.Width - 60; i += 10)
                {
                    lblObject.Left = i; lblSpeech.Left = i + 10;
                    await Task.Delay(10);
                }
                txtLog.AppendText("Машина доехала.\n");
                btnCar.Enabled = true; btnDonkey.Enabled = true;
            };

            btnDonkey.Click += async (s, e) =>
            {
                txtLog.Clear(); btnCar.Enabled = false; btnDonkey.Enabled = false;
                lblObject.Text = "🐴"; lblObject.Left = 0;

                txtLog.AppendText("Система: Осел не умеет ездить. Создаю Адаптер (Седло).\n");
                lblSpeech.Text = "Я Осел, я умею только кушать...";
                await Task.Delay(1500);

                txtLog.AppendText("Седло: Получаю команду Drive(). Пинаю осла!\n");
                lblSpeech.Text = "Ладно, поехали...";

                for (int i = 0; i < pnlTrack.Width - 60; i += 5) // Медленнее
                {
                    lblObject.Left = i; lblSpeech.Left = i + 10;
                    await Task.Delay(20);
                }
                txtLog.AppendText("Осел дотащился.\n");
                btnCar.Enabled = true; btnDonkey.Enabled = true;
            };

            tab.Controls.AddRange(new Control[] { btnCar, btnDonkey, pnlTrack, txtLog });
            return tab;
        }

        // =========================================================================
        // 3. BRIDGE: Соединение линией
        // =========================================================================
        private TabPage CreateBridgeTab()
        {
            var tab = new TabPage("3. Bridge");

            var pnlDraw = new Panel { Left = 10, Top = 10, Width = 800, Height = 400, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            var gbAbstraction = new GroupBox { Text = "Абстракция (Куда)", Left = 20, Top = 150, Width = 180, Height = 100, BackColor = Color.LightBlue };
            var cbTarget = new ComboBox { Left = 10, Top = 30, Width = 150 };
            cbTarget.Items.AddRange(new object[] { "В Консоль", "В Файл" }); cbTarget.SelectedIndex = 0;
            gbAbstraction.Controls.Add(cbTarget);

            var gbImpl = new GroupBox { Text = "Реализация (Как)", Left = 600, Top = 150, Width = 180, Height = 100, BackColor = Color.LightGreen };
            var cbFormat = new ComboBox { Left = 10, Top = 30, Width = 150 };
            cbFormat.Items.AddRange(new object[] { "Текст", "JSON" }); cbFormat.SelectedIndex = 0;
            gbImpl.Controls.Add(cbFormat);

            var btnConnect = new Button { Text = "Соединить Мостом", Left = 300, Top = 180, Width = 200, Height = 40, BackColor = Color.Khaki };
            var txtResult = new TextBox { Left = 10, Top = 420, Width = 800, Height = 150, Multiline = true, Font = new Font("Consolas", 12) };

            btnConnect.Click += (s, e) =>
            {
                var fmt = cbFormat.SelectedIndex == 0 ? (ILogFormatter)new PlainTextFormatter() : new JsonFormatter();
                Logger logger = cbTarget.SelectedIndex == 0 ? (Logger)new ConsoleLogger(fmt) : new FileLogger(fmt);

                txtResult.Text = "Мост соединил классы:\r\n" + logger.Log("Привет, Bridge!");

                // Рисуем линию
                pnlDraw.CreateGraphics().DrawLine(new Pen(Color.Red, 4), 200, 200, 600, 200);
                pnlDraw.CreateGraphics().DrawString("МОСТ", new Font("Arial", 14, FontStyle.Bold), Brushes.Red, 360, 170);
            };

            pnlDraw.Controls.AddRange(new Control[] { gbAbstraction, gbImpl, btnConnect });
            tab.Controls.AddRange(new Control[] { pnlDraw, txtResult });
            return tab;
        }

        // =========================================================================
        // 4. FACADE: Анимация перемещения пакетов
        // =========================================================================
        private TabPage CreateFacadeTab()
        {
            var tab = new TabPage("4. Facade");

            var cbUser = new ComboBox { Left = 10, Top = 10, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnLoad = new Button { Text = "Выполнить запрос", Left = 170, Top = 8, Width = 150, BackColor = Color.Khaki };

            var pnlMap = new Panel { Left = 10, Top = 50, Width = 900, Height = 400, BackColor = Color.WhiteSmoke };

            // Блоки
            var lblClient = new Label { Text = "Клиент", Left = 20, Top = 150, Width = 100, Height = 50, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.LightBlue, BorderStyle = BorderStyle.FixedSingle };
            var lblFacade = new Label { Text = "ФАСАД", Left = 350, Top = 150, Width = 150, Height = 50, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Khaki, Font = new Font("Arial", 12, FontStyle.Bold), BorderStyle = BorderStyle.FixedSingle };
            var lblDb1 = new Label { Text = "БД 1 (User)", Left = 700, Top = 50, Width = 120, Height = 50, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.LightGreen, BorderStyle = BorderStyle.FixedSingle };
            var lblDb2 = new Label { Text = "БД 2 (Order)", Left = 700, Top = 250, Width = 120, Height = 50, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.LightCoral, BorderStyle = BorderStyle.FixedSingle };

            // Пакетик данных (Точка)
            var pkt = new Panel { Width = 20, Height = 20, BackColor = Color.Red, Visible = false };

            var txtResult = new TextBox { Left = 10, Top = 460, Width = 900, Height = 150, Multiline = true, ReadOnly = true, Font = new Font("Consolas", 12) };

            tab.Enter += (s, e) =>
            {
                cbUser.Items.Clear();
                foreach (var u in _userOrders.Keys) cbUser.Items.Add(u);
                if (cbUser.Items.Count > 0) cbUser.SelectedIndex = 0;
            };

            btnLoad.Click += async (s, e) =>
            {
                if (cbUser.SelectedItem == null) return;
                btnLoad.Enabled = false;
                txtResult.Clear();

                var facade = new DataFacade();
                string user = cbUser.SelectedItem.ToString();
                var orderBox = _userOrders[user];

                // Анимация
                pkt.Visible = true;
                pkt.Location = new Point(120, 165); // От клиента к фасаду
                await Task.Delay(500);

                pkt.Location = new Point(500, 165); // В фасаде
                txtResult.AppendText("Фасад получил запрос. Идет в БД 1...\r\n");

                pkt.Location = new Point(650, 75); // К БД 1
                await Task.Delay(800);
                pkt.Location = new Point(500, 165); // Назад в фасад
                await Task.Delay(300);

                txtResult.AppendText("Фасад получил данные. Идет в БД 2...\r\n");
                pkt.Location = new Point(650, 275); // К БД 2
                await Task.Delay(800);
                pkt.Location = new Point(500, 165); // Назад в фасад
                await Task.Delay(300);

                pkt.Location = new Point(120, 165); // Клиенту
                pkt.Visible = false;

                string res = await facade.GetDashboardDataAsync(user, orderBox);
                txtResult.AppendText("Фасад вернул результат:\r\n" + res);
                btnLoad.Enabled = true;
            };

            pnlMap.Controls.AddRange(new Control[] { lblClient, lblFacade, lblDb1, lblDb2, pkt });
            tab.Controls.AddRange(new Control[] { cbUser, btnLoad, pnlMap, txtResult });
            return tab;
        }

        // =========================================================================
        // 5. DECORATOR: Матрешка (Вложенные рамки)
        // =========================================================================
        private TabPage CreateDecoratorTab()
        {
            var tab = new TabPage("5. Decorator");

            var cbDelivery = new ComboBox { Left = 10, Top = 20, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cbDelivery.Items.AddRange(new object[] { "Курьер", "Почта" });
            cbDelivery.SelectedIndex = 0;
            var chkExpress = new CheckBox { Text = "Экспресс", Left = 170, Top = 20, Width = 100 };
            var chkInsurance = new CheckBox { Text = "Страховка", Left = 280, Top = 20, Width = 100 };
            var btn = new Button { Text = "Применить декораторы", Left = 400, Top = 18, Width = 180, BackColor = Color.LightPink };

            var pnlDraw = new Panel { Left = 10, Top = 60, Width = 600, Height = 400, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            var lblInfo = new Label { Left = 10, Top = 470, Width = 600, Height = 50, Font = new Font("Arial", 12, FontStyle.Bold) };

            btn.Click += (s, e) =>
            {
                DeliverySystem delivery = cbDelivery.SelectedIndex == 0 ? (DeliverySystem)new CourierDelivery() : new PostDelivery();
                if (chkExpress.Checked) delivery = new ExpressDecorator(delivery);
                if (chkInsurance.Checked) delivery = new InsuranceDecorator(delivery);

                pnlDraw.Refresh(); // Очистка
                Graphics g = pnlDraw.CreateGraphics();

                int w = 300, h = 200;
                int x = (pnlDraw.Width - w) / 2;
                int y = (pnlDraw.Height - h) / 2;

                // Рисуем вложенные рамки снаружи внутрь
                if (chkInsurance.Checked)
                {
                    g.FillRectangle(Brushes.LightGreen, x - 20, y - 20, w + 40, h + 40);
                    g.DrawString("Страховка", new Font("Arial", 10), Brushes.Black, x - 15, y - 15);
                }
                if (chkExpress.Checked)
                {
                    g.FillRectangle(Brushes.LightBlue, x - 10, y - 10, w + 20, h + 20);
                    g.DrawString("Экспресс", new Font("Arial", 10), Brushes.Black, x - 5, y - 5);
                }

                // Базовая доставка
                g.FillRectangle(Brushes.White, x, y, w, h);
                g.DrawRectangle(Pens.Black, x, y, w, h);
                g.DrawString(cbDelivery.Text, new Font("Arial", 14, FontStyle.Bold), Brushes.Black, x + 10, y + 10);

                lblInfo.Text = $"Итоговая стоимость: {delivery.Cost} руб.\n{delivery.Description}";
            };

            tab.Controls.AddRange(new Control[] { cbDelivery, chkExpress, chkInsurance, btn, pnlDraw, lblInfo });
            return tab;
        }

        // =========================================================================
        // 6. FLYWEIGHT: Визуализация пула памяти
        // =========================================================================
        private TabPage CreateFlyweightTab()
        {
            var tab = new TabPage("6. Flyweight");

            var txtInput = new TextBox { Left = 10, Top = 10, Width = 400, Text = "АААББВВВГГ" };
            var btn = new Button { Text = "Обработать текст", Left = 420, Top = 8, Width = 150, BackColor = Color.LightGoldenrodYellow };
            var lblStats = new Label { Left = 10, Top = 50, Width = 800, Height = 50, Font = new Font("Arial", 12, FontStyle.Bold) };

            var flpMemory = new FlowLayoutPanel { Left = 10, Top = 100, Width = 800, Height = 300, BackColor = Color.Black, Padding = new Padding(10), AutoScroll = true };

            btn.Click += (s, e) =>
            {
                flpMemory.Controls.Clear();
                var factory = new CharacterFactory();
                string text = txtInput.Text;

                foreach (var c in text) factory.GetStyle(c.ToString(), "Arial");

                // Визуализация пула (только уникальные)
                foreach (var key in factory.GetPoolKeys())
                {
                    Label lbl = new Label { Text = key, Width = 50, Height = 50, BackColor = Color.LimeGreen, ForeColor = Color.Black, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 20, FontStyle.Bold), Margin = new Padding(5) };
                    flpMemory.Controls.Add(lbl);
                }

                lblStats.Text = $"Длина текста: {text.Length} символов.\n" +
                                $"Создано уникальных объектов в памяти: {factory.PoolSize} (сэкономлено {text.Length - factory.PoolSize} объектов).";
            };

            tab.Controls.AddRange(new Control[] { txtInput, btn, lblStats, flpMemory });
            return tab;
        }

        // =========================================================================
        // 7. PROXY: Имитация охраны
        // =========================================================================
        private TabPage CreateProxyTab()
        {
            var tab = new TabPage("7. Proxy");

            var btnLoad = new Button { Text = "Запросить фото у Proxy", Left = 10, Top = 10, Width = 200, BackColor = Color.LightSalmon };
            var lblStatus = new Label { Left = 10, Top = 50, Width = 500, Height = 30, Font = new Font("Arial", 12, FontStyle.Bold) };

            var picBox = new PictureBox { Left = 10, Top = 90, Width = 400, Height = 400, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.Black };

            btnLoad.Click += async (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.png;*.bmp" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        var proxy = new ImageProxy(ofd.FileName);
                        btnLoad.Enabled = false;
                        picBox.Image = null;

                        lblStatus.Text = "ПРОКСИ: Проверяю кэш... (Ждем 3 секунды)";
                        lblStatus.ForeColor = Color.Red;
                        await Task.Delay(3000);

                        picBox.Image = await proxy.DisplayAsync();

                        lblStatus.Text = "ПРОКСИ: Картинка загружена!";
                        lblStatus.ForeColor = Color.Green;
                        btnLoad.Enabled = true;
                    }
                }
            };

            tab.Controls.AddRange(new Control[] { btnLoad, lblStatus, picBox });
            return tab;
        }
    }
}