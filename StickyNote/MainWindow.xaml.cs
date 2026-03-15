using System;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace StickyNote
{
    public partial class MainWindow : Window
    {
        private string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.yaml");
        private System.Windows.Forms.NotifyIcon notifyIcon;

        public MainWindow()
        {
            InitializeComponent();
            InitTrayIcon();
        }

        private void InitTrayIcon()
        {
            notifyIcon = new System.Windows.Forms.NotifyIcon();
            notifyIcon.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
            notifyIcon.Text = "我的极客便利贴";

            // 【核心修改 1】：刚启动时，托盘图标是隐藏的！不占位置！
            notifyIcon.Visible = false;

            // 双击托盘图标，唤醒窗口
            notifyIcon.DoubleClick += (s, e) =>
            {
                this.Show();
                this.WindowState = WindowState.Normal;
                // 【核心修改 2】：窗口出来了，托盘图标就功成身退，再次隐藏
                notifyIcon.Visible = false;
            };

            // 右键菜单保留，万一需要从右下角直接退出呢
            System.Windows.Forms.ContextMenuStrip menu = new System.Windows.Forms.ContextMenuStrip();
            menu.Items.Add("彻底退出", null, (s, e) =>
            {
                File.WriteAllText(savePath, NoteTextBox.Text);
                notifyIcon.Dispose();
                System.Windows.Application.Current.Shutdown();
            });
            notifyIcon.ContextMenuStrip = menu;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (File.Exists(savePath))
            {
                NoteTextBox.Text = File.ReadAllText(savePath);
            }
        }

        // ==========================================
        // 【核心修改 3】：点 — 最小化时的全新逻辑
        // ==========================================
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            File.WriteAllText(savePath, NoteTextBox.Text); // 潜水前也习惯性存个档，防丢失
            notifyIcon.Visible = true; // 让右下角的小图标显形
            this.Hide();               // 桌面上的窗口消失
        }

        // ==========================================
        // 【核心修改 4】：点 ✕ 关闭时的全新逻辑
        // ==========================================
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            File.WriteAllText(savePath, NoteTextBox.Text); // 临死前存个档
            notifyIcon.Dispose(); // 销毁托盘图标，打扫战场
            System.Windows.Application.Current.Shutdown(); // 真正关闭整个软件！
        }
    }
}