using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AssistiveTouch
{
    public partial class MenuWindow : Window
    {
        [DllImport("user32.dll")]
        public static extern bool LockWorkStation();

        public MenuWindow()
        {
            InitializeComponent();

            InitTransform(btn1);
            InitTransform(btn2);
            InitTransform(btn3);
            InitTransform(btn4);
            InitTransform(btn5);
            InitTransform(btn6);
            InitTransform(btn7);
            InitTransform(btn8);
        }

        private void InitTransform(UIElement el)
        {
            var group = new TransformGroup();

            group.Children.Add(new ScaleTransform(1, 1));
            group.Children.Add(new TranslateTransform(0, 0));

            el.RenderTransform = group;
        }

        // ------------------------
        // 外クリック
        // ------------------------
        private void Window_Deactivated(object sender, EventArgs e)
        {
            Close();
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            OpenAnimation();
        }

        // ------------------------
        // 円形展開
        // ------------------------
        private void OpenAnimation()
        {
            Animate(btn1, 0, -110);
            Animate(btn2, 80, -80);
            Animate(btn3, 110, 0);
            Animate(btn4, 80, 80);
            Animate(btn5, 0, 110);
            Animate(btn6, -80, 80);
            Animate(btn7, -110, 0);
            Animate(btn8, -80, -80);
        }

        // ------------------------
        // アニメ
        // ------------------------
        private void Animate(UIElement el, double x, double y)
        {
            var group = (TransformGroup)el.RenderTransform;

            var translate = (TranslateTransform)group.Children[1];

            translate.BeginAnimation(
                TranslateTransform.XProperty,
                new DoubleAnimation
                {
                    From = 0,
                    To = x,
                    Duration = TimeSpan.FromMilliseconds(200)
                });

            translate.BeginAnimation(
                TranslateTransform.YProperty,
                new DoubleAnimation
                {
                    From = 0,
                    To = y,
                    Duration = TimeSpan.FromMilliseconds(200)
                });
        }

        // ------------------------
        // アプリ起動
        // ------------------------
        private void mail_Click(object sender, RoutedEventArgs e)
            => Process.Start("C:\\Program Files\\Mozilla Thunderbird\\thunderbird.exe");

        private void browser_Click(object sender, RoutedEventArgs e)
            => Process.Start("C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe");

        private void visualstudio_Click(object sender, RoutedEventArgs e)
            => Process.Start("C:\\Program Files\\Microsoft Visual Studio\\2022\\Professional\\Common7\\IDE\\devenv.exe");

        private void Roster_Click(object sender, RoutedEventArgs e)
            => Process.Start(new ProcessStartInfo
            {
                FileName = "http://pc-03-020/SHIZU_KINMU",
                UseShellExecute = true
            });

        private void groupware_click(object sender, RoutedEventArgs e)
            => Process.Start(new ProcessStartInfo
            {
                FileName = "https://niconsul.com/seed-777/ni/niware/portal/?portal=24",
                UseShellExecute = true
            });

        private void LLM_Click(object sender, RoutedEventArgs e)
            => Process.Start(new ProcessStartInfo
            {
                FileName = "C:\\Program Files\\WindowsApps\\OpenAI.ChatGPT-Desktop_1.2026.133.0_x64__2p2nqsd0c76g0\\app\\ChatGPT.exe",
                UseShellExecute = true
            });

        private void lock_Click(object sender, RoutedEventArgs e)
            => LockWorkStation();

        private void teams_Click(object sender, RoutedEventArgs e)
            => Process.Start(new ProcessStartInfo
            {
                FileName = "C:\\Program Files\\WindowsApps\\MSTeams_26093.415.4620.1935_x64__8wekyb3d8bbwe\\ms-teams.exe",
                UseShellExecute = true
            });

        private void backlog_Click(object sender, RoutedEventArgs e)
            => Process.Start(new ProcessStartInfo
            {
                FileName = "https://itiinc.backlog.jp/dashboard",
                UseShellExecute = true
            });
    }
}