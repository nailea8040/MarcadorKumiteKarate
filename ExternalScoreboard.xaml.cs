using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfBrushes = System.Windows.Media.Brushes;
using WpfColor = System.Windows.Media.Color;

namespace KarateScoreboard
{
    public partial class ExternalScoreboard : Window
    {
        private List<Ellipse> penaltyCirclesAka;
        private List<Ellipse> penaltyCirclesAo;

        public ExternalScoreboard()
        {
            InitializeComponent();

            penaltyCirclesAka = new List<Ellipse>();
            penaltyCirclesAo = new List<Ellipse>();

            CreatePenaltyCircles(PenaltiesAkaExt, penaltyCirclesAka);
            CreatePenaltyCircles(PenaltiesAoExt, penaltyCirclesAo);

            LoadLogo();
            
            this.Focusable = true;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MoveToSecondaryMonitor();
            this.WindowState = WindowState.Maximized;
            this.Focus();
        }

        private void MoveToSecondaryMonitor()
        {
            var screens = System.Windows.Forms.Screen.AllScreens;
            
            if (screens.Length > 1)
            {
                var secondScreen = screens[1];
                this.Left = secondScreen.WorkingArea.Left;
                this.Top = secondScreen.WorkingArea.Top;
                this.Width = secondScreen.WorkingArea.Width;
                this.Height = secondScreen.WorkingArea.Height;
            }
            else
            {
                this.WindowState = WindowState.Maximized;
            }
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                this.Close();
            }
        }

        private void LoadLogo()
        {
            try
            {
                string[] possiblePaths = new[]
                {
                    "Recurso_2.png",
                    "logo.png",
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recurso_2.png"),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png"),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Recurso_2.png"),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png")
                };

                BitmapImage? logoImage = null;

                foreach (var path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        logoImage = new BitmapImage();
                        logoImage.BeginInit();
                        logoImage.UriSource = new Uri(path, UriKind.RelativeOrAbsolute);
                        logoImage.CacheOption = BitmapCacheOption.OnLoad;
                        logoImage.EndInit();
                        break;
                    }
                }

                if (logoImage != null)
                {
                    LogoTop.Source = logoImage;
                }
                else
                {
                    LogoTop.Visibility = Visibility.Collapsed;
                }
            }
            catch
            {
                LogoTop.Visibility = Visibility.Collapsed;
            }
        }

        private void CreatePenaltyCircles(StackPanel parent, List<Ellipse> circlesList)
        {
            for (int i = 0; i < 5; i++)
            {
                var canvas = new Canvas
                {
                    Width = 75,
                    Height = 75,
                    Background = WpfBrushes.Transparent,
                    Margin = new Thickness(10, 0, 10, 0)
                };

                var ellipse = new Ellipse
                {
                    Width = 65,
                    Height = 65,
                    Stroke = WpfBrushes.White,
                    StrokeThickness = 6,
                    Fill = WpfBrushes.Transparent
                };

                Canvas.SetLeft(ellipse, 5);
                Canvas.SetTop(ellipse, 5);
                canvas.Children.Add(ellipse);

                parent.Children.Add(canvas);
                circlesList.Add(ellipse);
            }
        }

        public void UpdateDisplay(int scoreAka, int scoreAo, int currentTime, string tatami,
            bool senshuAka, bool senshuAo,
            Dictionary<string, int> penaltiesAka, Dictionary<string, int> penaltiesAo)
        {
            Dispatcher.Invoke(() =>
            {
                ScoreAkaExtLabel.Text = scoreAka.ToString();
                ScoreAoExtLabel.Text = scoreAo.ToString();
                TatamiExtLabel.Text = tatami;

                int minutes = currentTime / 60;
                int seconds = currentTime % 60;
                TimerExtLabel.Text = $"{minutes}:{seconds:D2}";

                if (currentTime <= 15 && currentTime > 0)
                {
                    TimerExtLabel.Foreground = WpfBrushes.Red;
                }
                else
                {
                    TimerExtLabel.Foreground = WpfBrushes.White;
                }

                SenshuAkaLabel.Visibility = senshuAka ? Visibility.Visible : Visibility.Collapsed;
                SenshuAoLabel.Visibility = senshuAo ? Visibility.Visible : Visibility.Collapsed;

                UpdatePenaltyCircles(penaltyCirclesAka, penaltiesAka);
                UpdatePenaltyCircles(penaltyCirclesAo, penaltiesAo);
            });
        }

        private void UpdatePenaltyCircles(List<Ellipse> circles, Dictionary<string, int> penalties)
        {
            int cTotal = penalties["C1"] + penalties["C2"];
            int hcTotal = penalties["HC1"] + penalties["HC2"];
            int hTotal = penalties["H1"] + penalties["H2"];

            for (int i = 0; i < 3; i++)
            {
                if (i < cTotal)
                {
                    circles[i].Fill = new System.Windows.Media.SolidColorBrush(WpfColor.FromRgb(255, 235, 59));
                }
                else
                {
                    circles[i].Fill = WpfBrushes.Transparent;
                }
            }

            if (hcTotal > 0)
            {
                circles[3].Fill = new System.Windows.Media.SolidColorBrush(WpfColor.FromRgb(255, 235, 59));
            }
            else
            {
                circles[3].Fill = WpfBrushes.Transparent;
            }

            if (hTotal > 0)
            {
                circles[4].Fill = new System.Windows.Media.SolidColorBrush(WpfColor.FromRgb(255, 0, 0));
            }
            else
            {
                circles[4].Fill = WpfBrushes.Transparent;
            }
        }

        public void SetWinnerBlink(string winner, bool visible)
        {
            Dispatcher.Invoke(() =>
            {
                if (string.IsNullOrEmpty(winner))
                {
                    // No hay ganador, mostrar ambos
                    ScoreAkaExtLabel.Visibility = Visibility.Visible;
                    ScoreAoExtLabel.Visibility = Visibility.Visible;
                }
                else if (winner == "AKA")
                {
                    ScoreAkaExtLabel.Visibility = visible ? Visibility.Visible : Visibility.Hidden;
                    ScoreAoExtLabel.Visibility = Visibility.Visible;
                }
                else if (winner == "AO")
                {
                    ScoreAoExtLabel.Visibility = visible ? Visibility.Visible : Visibility.Hidden;
                    ScoreAkaExtLabel.Visibility = Visibility.Visible;
                }
            });
        }
    }
}
