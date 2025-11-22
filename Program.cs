using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace MockPOSApp
{
    public class Program
    {
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowText(IntPtr hWnd, string lpString);

        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        const int GWL_EXSTYLE = -20;
        const int WS_EX_APPWINDOW = 0x00040000;
        const int WS_EX_TOOLWINDOW = 0x00000080;

        private static Form serverForm;
        private static Form mainForm;
        private static ApplicationContext context;
        private static Form loginModalForm;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Step 1: Launch RapidStart Services window immediately
            CreateServerForm();

            // Step 2: After delay, launch EPOS Main window
            Task.Delay(3000).ContinueWith(t =>
            {
                if (!serverForm.IsDisposed)
                {
                    serverForm.Invoke((Action)(() =>
                    {
                        CreateMainForm();
                        mainForm.Show();
                    }));
                }
            });

            Application.Run(context);
        }

        private static void CreateServerForm()
        {
            serverForm = new Form
            {
                Text = "RapidStart Services Implementer - Microsoft Dynamics NAV",
                Width = 400,
                Height = 300,
                BackColor = Color.LightBlue,
                StartPosition = FormStartPosition.Manual,
                Location = new Point(100, 100)
            };

            serverForm.Load += (_, __) =>
            {
                IntPtr handle = serverForm.Handle;
                int style = GetWindowLong(handle, GWL_EXSTYLE);
                style |= WS_EX_APPWINDOW;
                style &= ~WS_EX_TOOLWINDOW;
                SetWindowLong(handle, GWL_EXSTYLE, style);
            };

            serverForm.Controls.Add(new Label
            {
                Text = "SERVER WINDOW\n(Not embedded)",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            context = new ApplicationContext(serverForm);
            serverForm.FormClosed += (s, e) => context.ExitThread();

            serverForm.Show();
        }

        private static void CreateMainForm()
        {
            mainForm = new Form
            {
                Text = "View - EPOS Main",
                Width = 800,
                Height = 600,
                BackColor = Color.LightGreen,
                StartPosition = FormStartPosition.Manual,
                Location = new Point(550, 100)
            };

            mainForm.Load += (_, __) =>
            {
                IntPtr handle = mainForm.Handle;
                int style = GetWindowLong(handle, GWL_EXSTYLE);
                style |= WS_EX_APPWINDOW;
                style &= ~WS_EX_TOOLWINDOW;
                SetWindowLong(handle, GWL_EXSTYLE, style);
            };

            // Create login button
            var btnLogin = new Button
            {
                Text = "Login",
                Width = 150,
                Height = 40,
                Location = new Point(325, 280)
            };

            btnLogin.Click += (s, e) => ShowLoginModalForm();

            var label = new Label
            {
                Text = "EPOS Main Window - Click Login to continue",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 200
            };

            mainForm.Controls.Add(label);
            mainForm.Controls.Add(btnLogin);

            mainForm.FormClosed += (s, e) =>
            {
                if (!serverForm.IsDisposed && context.MainForm == mainForm)
                    context.MainForm = serverForm;
            };
        }

        private static void ShowLoginModalForm()
        {
            loginModalForm = new Form
            {
                Text = "LSModalForm",
                Width = 300,
                Height = 200,
                BackColor = Color.MediumPurple,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false
            };

            loginModalForm.Load += (_, __) =>
            {
                IntPtr handle = loginModalForm.Handle;
                int style = GetWindowLong(handle, GWL_EXSTYLE);
                style |= WS_EX_APPWINDOW;
                style &= ~WS_EX_TOOLWINDOW;
                SetWindowLong(handle, GWL_EXSTYLE, style);
            };

            var btnOK = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Width = 80,
                Height = 30,
                Location = new Point(110, 120)
            };

            btnOK.Click += (s, e) =>
            {
                loginModalForm.Close();
                ShowPostLoginView();
            };

            loginModalForm.Controls.Add(new Label
            {
                Text = "Login Form\n(Click OK to login)",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 80
            });

            loginModalForm.Controls.Add(btnOK);
            loginModalForm.AcceptButton = btnOK;

            loginModalForm.ShowDialog(mainForm);
        }

        private static void ShowPostLoginView()
        {
            mainForm.Controls.Clear();

            var titleLabel = new Label
            {
                Text = "POST-LOGIN VIEW\n(EPOS Main Window)",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 100
            };

            var orderList = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 12),
                BackColor = Color.WhiteSmoke
            };

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                FlowDirection = FlowDirection.RightToLeft
            };

            var btnPay = new Button
            {
                Text = "Pay",
                Width = 100,
                Height = 40
            };
            btnPay.Click += (s, e) =>
            {
                MessageBox.Show("Payment Processed!", "POS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                orderList.Items.Clear();
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Width = 100,
                Height = 40
            };
            btnCancel.Click += (s, e) =>
            {
                orderList.Items.Clear();
            };

            var btnOrder = new Button
            {
                Text = "Order Item",
                Width = 100,
                Height = 40
            };
            btnOrder.Click += (s, e) =>
            {
                orderList.Items.Add($"Item {orderList.Items.Count + 1} - ₱{100 + orderList.Items.Count * 10}");
            };

            buttonPanel.Controls.AddRange(new Control[] { btnPay, btnCancel, btnOrder });

            mainForm.Controls.Add(titleLabel);
            mainForm.Controls.Add(orderList);
            mainForm.Controls.Add(buttonPanel);
        }
    }
}