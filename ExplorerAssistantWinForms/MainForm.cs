using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ExplorerAssistant
{
    public partial class MainForm : Form
    {
        // For dragging and resizing the borderless form
        public const int WM_NCLBUTTONDOWN = 0xA1;
        private const int WM_NCHITTEST = 0x84;
        private const int HTCLIENT = 0x1;
        private const int HTCAPTION = 0x2;
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int HTTOP = 12;
        private const int HTTOPLEFT = 13;
        private const int HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15;
        private const int HTBOTTOMLEFT = 16;
        private const int HTBOTTOMRIGHT = 17;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        // Controls
        private TextBox directoryTextBox;
        private Panel titleBar;
        private Label titleLabel;
        private Button closeButton;
        private Button maximizeButton;
        private Button minimizeButton;
        private Label contentLabel;

        // Colors from WPF resources
        private readonly Color primaryBackColor = Color.FromArgb(15, 15, 15);
        private readonly Color secondaryBackColor = Color.FromArgb(26, 26, 26);
        private readonly Color foreColor = Color.FromArgb(224, 224, 224);
        private readonly Color accentColor = Color.FromArgb(0, 174, 239);
        private readonly Color buttonHoverColor = Color.FromArgb(42, 42, 42);
        private readonly Color closeButtonHoverColor = Color.FromArgb(232, 17, 35);


        public MainForm()
        {
            InitializeCustomComponents();
            SetFormPosition();
            this.DoubleBuffered = true; // Reduces flicker during resize
        }

        private void InitializeCustomComponents()
        {
            // --- Form Setup ---
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = primaryBackColor;
            this.ForeColor = foreColor;
            this.ClientSize = new Size(450, 550);
            this.MinimumSize = new Size(300, 300);
            this.Text = "Explorer Assistant";
            this.ShowInTaskbar = false;
            this.Padding = new Padding(1); // To simulate inner border

            // --- Title Bar Panel ---
            titleBar = new Panel
            {
                BackColor = secondaryBackColor,
                Dock = DockStyle.Top,
                Height = 30
            };
            titleBar.MouseDown += TitleBar_MouseDown;

            // --- Title Label ---
            titleLabel = new Label
            {
                Text = "Explorer Assistant",
                Location = new Point(10, 7),
                Font = new Font("Segoe UI", 9F),
                AutoSize = true
            };
            titleLabel.MouseDown += TitleBar_MouseDown;

            // --- Control Buttons (created via helper method) ---
            closeButton = CreateTitleBarButton("✕");
            maximizeButton = CreateTitleBarButton("🗖");
            minimizeButton = CreateTitleBarButton("—");

            // Event Handlers
            closeButton.Click += (s, e) => this.Hide();
            maximizeButton.Click += (s, e) => this.WindowState = (this.WindowState == FormWindowState.Normal) ? FormWindowState.Maximized : FormWindowState.Normal;
            minimizeButton.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            // Hover effects
            minimizeButton.MouseEnter += (s, e) => minimizeButton.BackColor = buttonHoverColor;
            minimizeButton.MouseLeave += (s, e) => minimizeButton.BackColor = secondaryBackColor;
            maximizeButton.MouseEnter += (s, e) => maximizeButton.BackColor = buttonHoverColor;
            maximizeButton.MouseLeave += (s, e) => maximizeButton.BackColor = secondaryBackColor;
            closeButton.MouseEnter += (s, e) => closeButton.BackColor = closeButtonHoverColor;
            closeButton.MouseLeave += (s, e) => closeButton.BackColor = secondaryBackColor;

            // --- Content Label ---
            contentLabel = new Label
            {
                Text = "Current Directory Contents:",
                Font = new Font("Segoe UI Light", 12F),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(15, 15, 15, 0),
                Height = 60
            };

            // --- Text Box ---
            directoryTextBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                BackColor = secondaryBackColor,
                ForeColor = foreColor,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10F),
                BorderStyle = BorderStyle.None,
                Padding = new Padding(15)
            };
            var containerPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 0, 15, 15) };
            containerPanel.Controls.Add(directoryTextBox);


            // --- Add Controls to Form ---
            // Add in reverse order of appearance because they are docked right
            titleBar.Controls.Add(minimizeButton);
            titleBar.Controls.Add(maximizeButton);
            titleBar.Controls.Add(closeButton);
            titleBar.Controls.Add(titleLabel);

            this.Controls.Add(containerPanel);
            this.Controls.Add(contentLabel);
            this.Controls.Add(titleBar);
        }

        private Button CreateTitleBarButton(string text)
        {
            return new Button
            {
                Text = text,
                Dock = DockStyle.Right,
                Width = 40,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 10F),
                FlatAppearance = { BorderSize = 0, MouseDownBackColor = Color.FromArgb(60, 60, 60), MouseOverBackColor = buttonHoverColor }
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Draw a subtle border inside the form to replicate the WPF look
            base.OnPaint(e);
            e.Graphics.DrawRectangle(new Pen(accentColor, 1), 0, 0, this.ClientSize.Width - 1, this.ClientSize.Height - 1);
        }

        public void UpdateDirectory(string path)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => directoryTextBox.Text = DirectoryPrinter.GetDirectoryString(path)));
            }
            else
            {
                directoryTextBox.Text = DirectoryPrinter.GetDirectoryString(path);
            }
        }

        private void SetFormPosition()
        {
            var screen = Screen.PrimaryScreen.WorkingArea;
            this.Left = screen.Width - this.Width - 50;
            this.Top = (screen.Height - this.Height) / 2;
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate(); // Redraw border on resize
        }


        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        // This is the magic that makes a borderless form resizable
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_NCHITTEST && (int)m.Result == HTCLIENT)
            {
                Point screenPoint = new Point(m.LParam.ToInt32());
                Point clientPoint = this.PointToClient(screenPoint);

                int gripSize = 16;
                // Check the top grip area first, as it includes corners and allows dragging the window
                if (new Rectangle(0, 0, this.ClientSize.Width, gripSize).Contains(clientPoint))
                {
                    if (clientPoint.X < gripSize) m.Result = (IntPtr)HTTOPLEFT;
                    else if (clientPoint.X > this.ClientSize.Width - gripSize) m.Result = (IntPtr)HTTOPRIGHT;
                    else m.Result = (IntPtr)HTTOP;
                    return; // Return early
                }

                // Check bottom grip area
                if (new Rectangle(0, this.ClientSize.Height - gripSize, this.ClientSize.Width, gripSize).Contains(clientPoint))
                {
                    if (clientPoint.X < gripSize) m.Result = (IntPtr)HTBOTTOMLEFT;
                    else if (clientPoint.X > this.ClientSize.Width - gripSize) m.Result = (IntPtr)HTBOTTOMRIGHT;
                    else m.Result = (IntPtr)HTBOTTOM;
                    return; // Return early
                }

                // Check left and right grip areas
                if (new Rectangle(0, 0, gripSize, this.ClientSize.Height).Contains(clientPoint))
                {
                    m.Result = (IntPtr)HTLEFT;
                    return; // Return early
                }

                if (new Rectangle(this.ClientSize.Width - gripSize, 0, gripSize, this.ClientSize.Height).Contains(clientPoint))
                {
                    m.Result = (IntPtr)HTRIGHT;
                    return; // Return early
                }
            }
        }
    }
}

