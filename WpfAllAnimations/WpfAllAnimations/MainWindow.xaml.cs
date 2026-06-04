using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Controls;

namespace WpfAllAnimations
{
    public partial class MainWindow : Window
    {
        private DoubleAnimation? _ellipseAnimation;
        private Storyboard? _ellipseStoryboard;

        public MainWindow()
        {
            InitializeComponent();

            _ellipseAnimation = new DoubleAnimation
            {
                From = 0,
                To = 450,
                Duration = new Duration(System.TimeSpan.FromSeconds(3)),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            _ellipseStoryboard = new Storyboard();
            Storyboard.SetTarget(_ellipseAnimation, movingEllipse);
            Storyboard.SetTargetProperty(_ellipseAnimation, new PropertyPath("(Canvas.Left)"));
            _ellipseStoryboard.Children.Add(_ellipseAnimation);
        }

        private void BtnStartAnim_Click(object sender, RoutedEventArgs e)
        {
            _ellipseStoryboard?.Begin();
        }

        private void BtnPauseAnim_Click(object sender, RoutedEventArgs e)
        {
            _ellipseStoryboard?.Pause();
        }

        private void BtnStopAnim_Click(object sender, RoutedEventArgs e)
        {
            _ellipseStoryboard?.Stop();
            Canvas.SetLeft(movingEllipse, 0);
        }

        private void BtnStartKeyFrame_Click(object sender, RoutedEventArgs e)
        {
            var leftAnimation = new DoubleAnimationUsingKeyFrames();
            leftAnimation.Duration = new Duration(System.TimeSpan.FromSeconds(4));
            leftAnimation.RepeatBehavior = RepeatBehavior.Forever;
            leftAnimation.AutoReverse = true;

            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(0, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(0))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(150, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(1))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(300, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(2))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(450, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(3))));
            leftAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(250, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(4))));

            var topAnimation = new DoubleAnimationUsingKeyFrames();
            topAnimation.Duration = new Duration(System.TimeSpan.FromSeconds(4));
            topAnimation.RepeatBehavior = RepeatBehavior.Forever;
            topAnimation.AutoReverse = true;

            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(0, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(0))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(80, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(1))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(50, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(2))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(150, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(3))));
            topAnimation.KeyFrames.Add(new SplineDoubleKeyFrame(200, KeyTime.FromTimeSpan(System.TimeSpan.FromSeconds(4))));

            var storyboard = new Storyboard();
            Storyboard.SetTarget(leftAnimation, keyFrameEllipse);
            Storyboard.SetTargetProperty(leftAnimation, new PropertyPath("(Canvas.Left)"));
            storyboard.Children.Add(leftAnimation);

            Storyboard.SetTarget(topAnimation, keyFrameEllipse);
            Storyboard.SetTargetProperty(topAnimation, new PropertyPath("(Canvas.Top)"));
            storyboard.Children.Add(topAnimation);

            storyboard.Begin();
        }

        // Задание 6: Показать/скрыть меню
        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            if (dropdownMenu.Visibility == Visibility.Collapsed)
            {
                dropdownMenu.Visibility = Visibility.Visible;
                toggleMenu.Content = "▲ Скрыть меню";
            }
            else
            {
                dropdownMenu.Visibility = Visibility.Collapsed;
                toggleMenu.Content = "▼ Показать меню";
            }
        }
    }
}