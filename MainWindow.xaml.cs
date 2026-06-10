using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfBrushes = System.Windows.Media.Brushes;
using WpfMessageBox = System.Windows.MessageBox;
using WpfMessageBoxButton = System.Windows.MessageBoxButton;
using WpfMessageBoxImage = System.Windows.MessageBoxImage;
using WpfMessageBoxResult = System.Windows.MessageBoxResult;

namespace KarateScoreboard
{
    public partial class MainWindow : Window
    {
        private int scoreAo = 0;
        private int scoreAka = 0;
        private int matchTime = 90;
        private int currentTime = 90;
        private bool timerRunning = false;
        private DispatcherTimer timer;
        private DispatcherTimer koTimer;
        private int koTime = 10;
        private bool koTimerRunning = false;
        private int winnerKumiteByPoints = 8;

        // Timer para parpadeo del ganador
        private DispatcherTimer blinkTimer;
        private bool isBlinking = false;
        private bool blinkState = true;

        // Timer para parpadeo de Hansoku
        private DispatcherTimer hansokuBlinkTimer;
        private bool isHansokuBlinking = false;
        private bool hansokuBlinkState = true;
        private string hansokuCompetitor = "";

        private Dictionary<string, int> penaltiesAo;
        private Dictionary<string, int> penaltiesAka;
        private Dictionary<string, int> techniquesAo;
        private Dictionary<string, int> techniquesAka;

        private List<Ellipse> penaltyCirclesAka;
        private List<Ellipse> penaltyCirclesAo;

        private ExternalScoreboard? externalWindow;

        public MainWindow()
        {
            InitializeComponent();

            penaltiesAo = new Dictionary<string, int>
            {
                { "C1", 0 }, { "K1", 0 }, { "HC1", 0 }, { "H1", 0 },
                { "C2", 0 }, { "K2", 0 }, { "HC2", 0 }, { "H2", 0 }
            };

            penaltiesAka = new Dictionary<string, int>
            {
                { "C1", 0 }, { "K1", 0 }, { "HC1", 0 }, { "H1", 0 },
                { "C2", 0 }, { "K2", 0 }, { "HC2", 0 }, { "H2", 0 }
            };

            techniquesAo = new Dictionary<string, int>
            {
                { "Ippon", 0 }, { "Waza-ari", 0 }, { "Yuko", 0 }
            };

            techniquesAka = new Dictionary<string, int>
            {
                { "Ippon", 0 }, { "Waza-ari", 0 }, { "Yuko", 0 }
            };

            penaltyCirclesAka = new List<Ellipse>();
            penaltyCirclesAo = new List<Ellipse>();

            CreatePenaltyCircles(PenaltiesAka, penaltyCirclesAka, "AKA", "#cc0000");
            CreatePenaltyCircles(PenaltiesAo, penaltyCirclesAo, "AO", "#0052cc");

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            koTimer = new DispatcherTimer();
            koTimer.Interval = TimeSpan.FromSeconds(1);
            koTimer.Tick += KoTimer_Tick;

            // Timer para parpadeo
            blinkTimer = new DispatcherTimer();
            blinkTimer.Interval = TimeSpan.FromMilliseconds(500); // Parpadea cada 0.5 segundos
            blinkTimer.Tick += BlinkTimer_Tick;

            // Timer para parpadeo de Hansoku
            hansokuBlinkTimer = new DispatcherTimer();
            hansokuBlinkTimer.Interval = TimeSpan.FromMilliseconds(500); // Parpadea cada 0.5 segundos
            hansokuBlinkTimer.Tick += HansokuBlinkTimer_Tick;

            // Agregar evento para detectar teclas (ESPACIO para pausar/reanudar)
            // Usamos PreviewKeyDown para capturar ANTES que otros elementos
            this.PreviewKeyDown += MainWindow_PreviewKeyDown;

            UpdateDisplay();
        }

        private void MainWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            // Si presionan ESPACIO, pausar/reanudar el timer
            if (e.Key == System.Windows.Input.Key.Space)
            {
                // Llamar al mismo método que el botón Start/Pause
                StartPauseTimer_Click(this, new RoutedEventArgs());
                
                // Marcar el evento como manejado para que NO afecte otros elementos
                e.Handled = true;
                
                // Evitar que se propague a los controles hijos
                return;
            }
        }

        private void BlinkTimer_Tick(object? sender, EventArgs e)
        {
            blinkState = !blinkState;
            CheckWinnerAndBlink();
        }

        private void CheckWinnerAndBlink()
        {
            int difference = Math.Abs(scoreAka - scoreAo);
            
            if (difference >= winnerKumiteByPoints)
            {
                if (!isBlinking)
                {
                    isBlinking = true;
                    blinkTimer.Start();
                }

                // Determinar quién está ganando
                string winner = scoreAka > scoreAo ? "AKA" : "AO";
                
                if (blinkState)
                {
                    // Mostrar puntuación
                    ScoreAkaLabel.Visibility = Visibility.Visible;
                    ScoreAoLabel.Visibility = Visibility.Visible;
                }
                else
                {
                    // Ocultar puntuación del ganador para parpadeo
                    if (winner == "AKA")
                    {
                        ScoreAkaLabel.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        ScoreAoLabel.Visibility = Visibility.Hidden;
                    }
                }

                // Notificar a la ventana externa
                externalWindow?.SetWinnerBlink(winner, blinkState);
            }
            else
            {
                if (isBlinking)
                {
                    isBlinking = false;
                    blinkTimer.Stop();
                    ScoreAkaLabel.Visibility = Visibility.Visible;
                    ScoreAoLabel.Visibility = Visibility.Visible;
                    externalWindow?.SetWinnerBlink("", true);
                }
            }
        }

        private void HansokuBlinkTimer_Tick(object? sender, EventArgs e)
        {
            hansokuBlinkState = !hansokuBlinkState;
            ApplyHansokuBlink();
        }

        private void StartHansokuBlink(string competitor)
        {
            hansokuCompetitor = competitor;
            isHansokuBlinking = true;
            hansokuBlinkTimer.Start();
        }

        private void StopHansokuBlink()
        {
            isHansokuBlinking = false;
            hansokuBlinkTimer.Stop();
            hansokuCompetitor = "";
            
            // Restaurar visibilidad normal
            ScoreAkaLabel.Visibility = Visibility.Visible;
            ScoreAoLabel.Visibility = Visibility.Visible;
            
            externalWindow?.SetWinnerBlink("", true);
        }

        private void ApplyHansokuBlink()
        {
            if (!isHansokuBlinking) return;

            if (hansokuBlinkState)
            {
                // Mostrar puntuación
                ScoreAkaLabel.Visibility = Visibility.Visible;
                ScoreAoLabel.Visibility = Visibility.Visible;
            }
            else
            {
                // Ocultar puntuación del competidor con Hansoku
                if (hansokuCompetitor == "AKA")
                {
                    ScoreAkaLabel.Visibility = Visibility.Hidden;
                }
                else if (hansokuCompetitor == "AO")
                {
                    ScoreAoLabel.Visibility = Visibility.Hidden;
                }
            }

            // Notificar a la ventana externa
            externalWindow?.SetWinnerBlink(hansokuCompetitor, hansokuBlinkState);
        }

        private void CreatePenaltyCircles(StackPanel parent, List<Ellipse> circlesList, string competitor, string bgColor)
        {
            var brush = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString(bgColor)!;

            for (int i = 0; i < 5; i++)
            {
                var canvas = new Canvas
                {
                    Width = 25,
                    Height = 25,
                    Background = brush,
                    Margin = new Thickness(2, 0, 2, 0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };

                var ellipse = new Ellipse
                {
                    Width = 19,
                    Height = 19,
                    Stroke = WpfBrushes.White,
                    StrokeThickness = 2,
                    Fill = brush
                };

                Canvas.SetLeft(ellipse, 3);
                Canvas.SetTop(ellipse, 3);
                canvas.Children.Add(ellipse);

                int index = i;
                canvas.MouseLeftButtonUp += (s, e) => AddPenaltyByIndex(competitor, index);

                parent.Children.Add(canvas);
                circlesList.Add(ellipse);
            }
        }

        private void AddPenaltyByIndex(string competitor, int index)
        {
            var penalties = competitor == "AO" ? penaltiesAo : penaltiesAka;
            var circles = competitor == "AO" ? penaltyCirclesAo : penaltyCirclesAka;
            var bgColor = competitor == "AO" ? 
                (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#0052cc")! :
                (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#cc0000")!;
            
            // Cada círculo maneja su propia penalización independientemente
            if (index == 0) // Primera C
            {
                if (penalties["C1"] == 0)
                {
                    penalties["C1"] = 1;
                    circles[0].Fill = WpfBrushes.Yellow;
                }
                else
                {
                    penalties["C1"] = 0;
                    circles[0].Fill = bgColor;
                }
            }
            else if (index == 1) // Segunda C
            {
                if (penalties["K1"] == 0)
                {
                    penalties["K1"] = 1;
                    circles[1].Fill = WpfBrushes.Yellow;
                }
                else
                {
                    penalties["K1"] = 0;
                    circles[1].Fill = bgColor;
                }
            }
            else if (index == 2) // Tercera C
            {
                if (penalties["C2"] == 0)
                {
                    penalties["C2"] = 1;
                    circles[2].Fill = WpfBrushes.Yellow;
                }
                else
                {
                    penalties["C2"] = 0;
                    circles[2].Fill = bgColor;
                }
            }
            else if (index == 3) // HC
            {
                if (penalties["HC1"] == 0)
                {
                    penalties["HC1"] = 1;
                    circles[3].Fill = WpfBrushes.Yellow;
                }
                else
                {
                    penalties["HC1"] = 0;
                    circles[3].Fill = bgColor;
                }
            }
            else if (index == 4) // H (Hansoku)
            {
                if (penalties["H1"] == 0)
                {
                    penalties["H1"] = 1;
                    circles[4].Fill = WpfBrushes.Red;
                    
                    // Iniciar parpadeo de puntos
                    StartHansokuBlink(competitor);
                    
                    var otherCompetitor = competitor == "AO" ? "AKA" : "AO";
                    WpfMessageBox.Show($"{competitor} receives Hansoku!\n{otherCompetitor} wins by disqualification.",
                        "Hansoku", WpfMessageBoxButton.OK, WpfMessageBoxImage.Warning);
                }
                else
                {
                    penalties["H1"] = 0;
                    circles[4].Fill = bgColor;
                    
                    // Detener parpadeo de puntos
                    StopHansokuBlink();
                }
            }

            UpdateDisplay();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (currentTime > 0)
            {
                currentTime--;
                UpdateDisplay();
            }
            else
            {
                timer.Stop();
                timerRunning = false;
                StartButton.Content = "Start";
                WpfMessageBox.Show("Time's up!", "Match Ended", WpfMessageBoxButton.OK, WpfMessageBoxImage.Information);
            }
        }

        private void KoTimer_Tick(object? sender, EventArgs e)
        {
            if (koTime > 0)
            {
                koTime--;
                TimerLabel.Text = $"0:{koTime:D2}";
            }
            else
            {
                koTimer.Stop();
                koTimerRunning = false;
                WpfMessageBox.Show("KO Timer finished!", "KO", WpfMessageBoxButton.OK, WpfMessageBoxImage.Warning);
            }
        }

        private void AddTechnique(string competitor, string technique)
        {
            int points = technique switch
            {
                "Ippon" => 3,
                "Waza-ari" => 2,
                "Yuko" => 1,
                _ => 0
            };

            if (competitor == "AO")
            {
                techniquesAo[technique]++;
                scoreAo += points;
            }
            else
            {
                techniquesAka[technique]++;
                scoreAka += points;
            }

            UpdateDisplay();
        }

        private void UpdatePenaltyCircles()
        {
            var bgAka = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#cc0000")!;
            var bgAo = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#0052cc")!;

            UpdatePenaltyCircleSet(penaltyCirclesAka, penaltiesAka, bgAka);
            UpdatePenaltyCircleSet(penaltyCirclesAo, penaltiesAo, bgAo);
        }

        private void UpdatePenaltyCircleSet(List<Ellipse> circles, Dictionary<string, int> penalties, System.Windows.Media.SolidColorBrush bgColor)
        {
            int cTotal = penalties["C1"] + penalties["C2"];
            int hcTotal = penalties["HC1"] + penalties["HC2"];
            int hTotal = penalties["H1"] + penalties["H2"];

            for (int i = 0; i < 3; i++)
            {
                if (i < cTotal)
                {
                    circles[i].Fill = WpfBrushes.Yellow;
                }
                else
                {
                    circles[i].Fill = bgColor;
                }
            }

            if (hcTotal > 0)
            {
                circles[3].Fill = WpfBrushes.Yellow;
            }
            else
            {
                circles[3].Fill = bgColor;
            }

            if (hTotal > 0)
            {
                circles[4].Fill = WpfBrushes.Red;
            }
            else
            {
                circles[4].Fill = bgColor;
            }
        }

        private void SubtractPoint(string competitor)
        {
            if (competitor == "AO" && scoreAo > 0)
            {
                scoreAo--;
            }
            else if (competitor == "AKA" && scoreAka > 0)
            {
                scoreAka--;
            }

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            ScoreAoLabel.Text = scoreAo.ToString();
            ScoreAkaLabel.Text = scoreAka.ToString();

            if (!koTimerRunning)
            {
                int minutes = currentTime / 60;
                int seconds = currentTime % 60;
                TimerLabel.Text = $"{minutes}:{seconds:D2}";
            }

            if (currentTime <= 15 && currentTime > 0)
            {
                TimerLabel.Foreground = WpfBrushes.Red;
            }
            else
            {
                TimerLabel.Foreground = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#0a0e27")!;
            }

            // Verificar ganador por diferencia de puntos
            CheckWinnerAndBlink();

            externalWindow?.UpdateDisplay(scoreAka, scoreAo, currentTime, FieldNumberInput.Text,
                SenshuAkaCheck.IsChecked ?? false, SenshuAoCheck.IsChecked ?? false,
                penaltiesAka, penaltiesAo);
        }

        private void AddIpponAka_Click(object sender, RoutedEventArgs e) => AddTechnique("AKA", "Ippon");
        private void AddWazaariAka_Click(object sender, RoutedEventArgs e) => AddTechnique("AKA", "Waza-ari");
        private void AddYukoAka_Click(object sender, RoutedEventArgs e) => AddTechnique("AKA", "Yuko");
        private void AddIpponAo_Click(object sender, RoutedEventArgs e) => AddTechnique("AO", "Ippon");
        private void AddWazaariAo_Click(object sender, RoutedEventArgs e) => AddTechnique("AO", "Waza-ari");
        private void AddYukoAo_Click(object sender, RoutedEventArgs e) => AddTechnique("AO", "Yuko");

        private void SubtractPointAka_Click(object sender, RoutedEventArgs e) => SubtractPoint("AKA");
        private void SubtractPointAo_Click(object sender, RoutedEventArgs e) => SubtractPoint("AO");

        private void SenshuChanged(object sender, RoutedEventArgs e) => UpdateDisplay();

        private void StartPauseTimer_Click(object sender, RoutedEventArgs e)
        {
            if (!timerRunning)
            {
                timer.Start();
                timerRunning = true;
                StartButton.Content = "Pause";
                StartButton.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#ff9800")!;
            }
            else
            {
                timer.Stop();
                timerRunning = false;
                StartButton.Content = "Start";
                StartButton.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#00c853")!;
            }
        }

        private void KoTimer_Click(object sender, RoutedEventArgs e)
        {
            if (!koTimerRunning)
            {
                koTime = 10;
                koTimer.Start();
                koTimerRunning = true;
                timer.Stop();
                timerRunning = false;
                StartButton.Content = "Start";
            }
        }

        private void ResetTimer_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            koTimer.Stop();
            timerRunning = false;
            koTimerRunning = false;
            
            if (int.TryParse(MatchTimeInput.Text, out int time))
            {
                matchTime = time;
            }
            currentTime = matchTime;
            StartButton.Content = "Start";
            StartButton.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#00c853")!;
            UpdateDisplay();
        }

        private void ExtraTime_Click(object sender, RoutedEventArgs e)
        {
            currentTime += 60; // Botón "Extra time" agrega 1 minuto exacto (60 segundos)
            UpdateDisplay();
        }

        private void AddOneSecond_Click(object sender, RoutedEventArgs e)
        {
            currentTime += 1; // Flecha ▲ aumenta 1 segundo
            UpdateDisplay();
        }

        private void SubtractTime_Click(object sender, RoutedEventArgs e)
        {
            if (currentTime >= 30)
            {
                currentTime -= 30; // Resta 30 segundos (si lo necesitas)
                UpdateDisplay();
            }
        }

        private void SubtractOneSecond_Click(object sender, RoutedEventArgs e)
        {
            if (currentTime > 0)
            {
                currentTime -= 1; // Flecha ▼ resta 1 segundo
                UpdateDisplay();
            }
        }

        private void SetTime60_Click(object sender, RoutedEventArgs e)
        {
            matchTime = 60;
            currentTime = 60;
            MatchTimeInput.Text = "60";
            UpdateDisplay();
        }

        private void SetFieldNumber_Click(object sender, RoutedEventArgs e)
        {
            UpdateDisplay();
        }

        private void ResetMatch_Click(object sender, RoutedEventArgs e)
        {
            var result = WpfMessageBox.Show("Are you sure you want to reset the match?",
                "Reset Match", WpfMessageBoxButton.YesNo, WpfMessageBoxImage.Question);

            if (result == WpfMessageBoxResult.Yes)
            {
                scoreAo = 0;
                scoreAka = 0;
                currentTime = matchTime;
                timer.Stop();
                koTimer.Stop();
                timerRunning = false;
                koTimerRunning = false;
                StartButton.Content = "Start";
                StartButton.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFromString("#00c853")!;

                // Detener parpadeos
                StopHansokuBlink();
                if (isBlinking)
                {
                    isBlinking = false;
                    blinkTimer.Stop();
                    ScoreAkaLabel.Visibility = Visibility.Visible;
                    ScoreAoLabel.Visibility = Visibility.Visible;
                }

                foreach (var key in penaltiesAo.Keys.ToList())
                    penaltiesAo[key] = 0;
                foreach (var key in penaltiesAka.Keys.ToList())
                    penaltiesAka[key] = 0;

                foreach (var key in techniquesAo.Keys.ToList())
                    techniquesAo[key] = 0;
                foreach (var key in techniquesAka.Keys.ToList())
                    techniquesAka[key] = 0;

                SenshuAkaCheck.IsChecked = false;
                SenshuAoCheck.IsChecked = false;

                UpdatePenaltyCircles();
                UpdateDisplay();
            }
        }

        private void OpenExternalDisplay_Click(object sender, RoutedEventArgs e)
        {
            if (externalWindow == null || !externalWindow.IsVisible)
            {
                externalWindow = new ExternalScoreboard();
                externalWindow.Show();
                UpdateDisplay();
            }
            else
            {
                externalWindow.Activate();
            }
        }

        private void CloseExternalDisplay_Click(object sender, RoutedEventArgs e)
        {
            externalWindow?.Close();
            externalWindow = null;
        }

        private void ToggleSetup_Click(object sender, RoutedEventArgs e)
        {
            if (SetupPanel.Visibility == Visibility.Collapsed)
            {
                SetupPanel.Visibility = Visibility.Visible;
                this.Height = 700;
            }
            else
            {
                SetupPanel.Visibility = Visibility.Collapsed;
                this.Height = 550;
            }
        }

        private void WinnerKumiteBy_Changed(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(WinnerKumiteByInput.Text, out int points))
            {
                winnerKumiteByPoints = points;
                CheckWinnerAndBlink();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            blinkTimer?.Stop();
            hansokuBlinkTimer?.Stop();
            externalWindow?.Close();
        }
    }
}
