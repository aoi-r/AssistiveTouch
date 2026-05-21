using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace AssistiveTouch
{
    public partial class MainWindow : Window
    {
        private MenuWindow? menu;

        private DispatcherTimer holdTimer;

        private bool longPressTriggered = false;

        public MainWindow()
        {
            InitializeComponent();

            Opacity = 0.6;

            holdTimer = new DispatcherTimer();

            holdTimer.Interval = TimeSpan.FromMilliseconds(150);

            holdTimer.Tick += HoldTimer_Tick;
        }

        private void TouchButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            longPressTriggered = false;

            holdTimer.Start();
        }

        private void TouchButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            holdTimer.Stop();

            if (!longPressTriggered)
            {
                ToggleMenu();
            }
        }

        private void TouchButton_MouseRightButtonDown(object sender,MouseButtonEventArgs e)
        {
            MessageBoxResult result = System.Windows.MessageBox.Show(
        "アプリを終了しますか？",
        "確認",
        MessageBoxButton.YesNo,
        MessageBoxImage.Question
    );

            if (result == MessageBoxResult.Yes)
            {
                Close();
            }
        }

        private void SnapToEdge()
        {
            var currentScreen =
                System.Windows.Forms.Screen.FromPoint(
                    new System.Drawing.Point(
                        (int)Left,
                        (int)Top));

            double screenLeft =
                currentScreen.WorkingArea.Left;

            double screenRight =
                currentScreen.WorkingArea.Right;

            double screenCenter =
                screenLeft +
                currentScreen.WorkingArea.Width / 2;

            double targetX;

            // モニタ左半分
            if (Left < screenCenter)
            {
                targetX = screenLeft - Width / 3;
            }
            // モニタ右半分
            else
            {
                targetX =
                    screenRight - Width * 2 / 3;
            }

            DoubleAnimation animation =
                new DoubleAnimation();

            animation.To = targetX;

            animation.Duration =
                TimeSpan.FromMilliseconds(200);

            animation.Completed += (s, e) =>
            {
                Left = targetX;

                BeginAnimation(Window.LeftProperty, null);
            };

            BeginAnimation(Window.LeftProperty, animation);
        }

        private void ToggleMenu()
        {
            // 既に開いてるなら閉じる
            if (menu != null)
            {
                menu.Close();
                menu = null;
                return;
            }

            // 毎回新規生成
            menu = new MenuWindow();

            // 閉じられた時に参照クリア
            menu.Closed += (s, e) =>
            {
                menu = null;
            };

            var currentScreen =
                System.Windows.Forms.Screen.FromPoint(
                    new System.Drawing.Point(
                        (int)Left,
                        (int)Top));

            double screenLeft =
                currentScreen.WorkingArea.Left;

            double screenRight =
                currentScreen.WorkingArea.Right;

            double screenHeight =
                currentScreen.WorkingArea.Bottom;

            // 左側
            if (Left < screenLeft + currentScreen.WorkingArea.Width / 2)
            {
                menu.Left = Left + Width + 10;
            }
            // 右側
            else
            {
                menu.Left = Left - menu.Width - 10;
            }

            menu.Top = Top;

            // 下にはみ出し防止
            if (menu.Top + menu.Height > screenHeight)
            {
                menu.Top =
                    screenHeight - menu.Height - 10;
            }

            menu.Show();
            menu.Activate();
        }

        private void TouchButton_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Opacity = 1.0;
        }

        private void TouchButton_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Opacity = 0.6;
        }

        private void HoldTimer_Tick(object? sender, EventArgs e)
        {
            holdTimer.Stop();

            // 左ボタン押下中のみ
            if (Mouse.LeftButton == MouseButtonState.Pressed)
            {
                longPressTriggered = true;

                DragMove();

                SnapToEdge();
            }
        }
    }
}