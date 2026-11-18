using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<string> levels = new List<string> { "Esős", "Ködös", "Zsidó" };
        public MainWindow()
        {
            InitializeComponent();
            Levels.ItemsSource = levels;
        }

        
        private DispatcherTimer gameTimer = new DispatcherTimer();
        private Random r = new Random();
        private int score = 0;
        private bool isGameOver = false;


        public void MovePipes()
        {
            double pipeSpeed = 7; 
            double newPipeLeft = Canvas.GetLeft(PipeTop) - pipeSpeed;
            if (newPipeLeft + PipeTop.Width < 0)
            {
                newPipeLeft = GameCanvas.ActualWidth;
                double gapHeight = 150; 
                double pipeTopHeight = r.Next(50, (int)(GameCanvas.ActualHeight - gapHeight - 50));
                double pipeBottomHeight = GameCanvas.ActualHeight - pipeTopHeight - gapHeight;
                PipeTop.Height = pipeTopHeight;
                PipeBottom.Height = pipeBottomHeight;
                Canvas.SetTop(PipeBottom, pipeTopHeight + gapHeight);
            }
            Canvas.SetLeft(PipeTop, newPipeLeft);
            Canvas.SetLeft(PipeBottom, newPipeLeft);
            if(Canvas.GetLeft(PipeTop) + PipeTop.Width < Canvas.GetLeft(Bird) &&
               Canvas.GetLeft(PipeTop) + PipeTop.Width + pipeSpeed >= Canvas.GetLeft(Bird))
            {
                score++;
                ScoreUpdate();
            }

            if (Canvas.GetLeft(PipeTop) < Canvas.GetLeft(Bird) + Bird.Width &&
                Canvas.GetLeft(PipeTop) + PipeTop.Width > Canvas.GetLeft(Bird) &&
                (Canvas.GetTop(Bird) < Canvas.GetTop(PipeTop) + PipeTop.Height ||
                 Canvas.GetTop(Bird) + Bird.Height > Canvas.GetTop(PipeBottom)))
            {
                Death();
            }
            if(Canvas.GetTop(Bird) + Bird.Height > GameCanvas.ActualHeight || Canvas.GetTop(Bird) < 0)
            {
                Death();
            }
        }
        public void MoveBird()
        {
            double gravity = 4;
            if (Levels.SelectedItem != null && Levels.SelectedItem.ToString() == "Esős")
            {
                gravity = 6;
            }
            double birdTop = Canvas.GetTop(Bird);
            Canvas.SetTop(Bird, birdTop + gravity);
        }
        private void JumpSpaceButton(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && gameTimer.IsEnabled)
            {
                e.Handled = true;

                if (!e.IsRepeat)
                {
                    double birdTop = Canvas.GetTop(Bird);
                    Canvas.SetTop(Bird, Math.Max(0, birdTop - 50));
                }
            }

        }

        public void ScoreUpdate()
        {
            ScoreText.Text = "Score: " + score.ToString();
        }
        public void Death()
        {
            gameTimer.Stop();
            for (int i = GameCanvas.Children.Count - 1; i >= 0; i--)
            {
                if (GameCanvas.Children[i] is Rectangle raindrop &&
                    raindrop.Tag?.ToString() == "Rain")
                {
                    GameCanvas.Children.RemoveAt(i);
                }
            }
            MessageBox.Show($"Game Over! Final Score: {score}");
            score = 0;
            ScoreText.Text = "Score: " + score.ToString();

            double gapHeight = 150;
            double pipeHeight = (GameCanvas.ActualHeight - gapHeight) / 2;

            PipeTop.Height = pipeHeight;
            PipeBottom.Height = pipeHeight;

            Canvas.SetTop(PipeTop, 0);
            Canvas.SetTop(PipeBottom, pipeHeight + gapHeight);

            Canvas.SetLeft(PipeTop, GameCanvas.ActualWidth);
            Canvas.SetLeft(PipeBottom, GameCanvas.ActualWidth);

            Canvas.SetTop(Bird, 200);
            StartButton.IsEnabled = true;
            isGameOver = true;
            Levels.Visibility = Visibility.Visible;
        }

        public void RaindroppMovement()
        {
            for (int i = GameCanvas.Children.Count - 1; i >= 0; i--)
            {
                if (GameCanvas.Children[i] is Rectangle raindrop
                    && raindrop.Tag?.ToString() == "Rain")
                {
                    double newTop = Canvas.GetTop(raindrop) + 5;

                    if (newTop > GameCanvas.ActualHeight)
                    {
                        GameCanvas.Children.RemoveAt(i);
                    }
                    else
                    {
                        Canvas.SetTop(raindrop, newTop);
                    }
                }
            }

            if (r.NextDouble() < 0.3)
            {
                Rectangle raindrop = new Rectangle
                {
                    Width = 2,
                    Height = 12,
                    Fill = Brushes.DeepSkyBlue,
                    Tag = "Rain",
                    IsHitTestVisible = false
                };

                double left = r.NextDouble()
                    * (GameCanvas.ActualWidth - raindrop.Width);

                Canvas.SetLeft(raindrop, left);
                Canvas.SetTop(raindrop, -12);

                GameCanvas.Children.Add(raindrop);

                
            }
        }


        public void Fog()
        {
            Rectangle fog = new Rectangle
            {
                Width = GameCanvas.ActualWidth,
                Height = GameCanvas.ActualHeight,
                Fill = new SolidColorBrush(Color.FromArgb(128, 128, 128, 128))
            };
            Canvas.SetLeft(fog, 250 );
            Canvas.SetTop(fog, 0);
            GameCanvas.Children.Add(fog);
            if (isGameOver)
            {
                for (int i = GameCanvas.Children.Count - 1; i >= 0; i--)
                {
                    if (GameCanvas.Children[i] is Rectangle existingFog && existingFog.Fill is SolidColorBrush brush && brush.Color == Color.FromArgb(128, 128, 128, 128))
                    {
                        GameCanvas.Children.Remove(existingFog);
                    }
                }
            }
        }

        public void GameLoop(object sender, EventArgs e)
        {
            MoveBird();
            MovePipes();
            if (Levels.SelectedItem != null && Levels.SelectedItem.ToString() == "Esős")
            {
                RaindroppMovement();
            }
            if (Levels.SelectedItem != null && Levels.SelectedItem.ToString() == "Ködös")
            {
                Fog();
            }
        }
        public void StartGame()
        {
            Canvas.SetTop(PipeTop, 0);
            if (Levels.SelectedItem != null)
            {
                string selectedLevel = Levels.SelectedItem.ToString();
                switch (selectedLevel)
                {
                    case "Esős":
                        GameCanvas.Background = Brushes.LightGray;
                        Sun.Visibility = Visibility.Hidden;
                        

                        break;
                    case "Ködös":
                        GameCanvas.Background = Brushes.Gray;
                        Sun.Visibility = Visibility.Hidden;
                        break;
                    case "Zsidó":

                        Sun.Visibility = Visibility.Hidden;


                        Bird.Source = new BitmapImage(
                            new Uri(@"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\Netanjahu.png"));

                        Bird.Width = 45;
                        Bird.Height = 42;
                        Bird.Stretch = Stretch.UniformToFill;
                        Bird.ClipToBounds = true;

                        GameCanvas.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(
                                new Uri(@"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\telaviv.png")),
                            Stretch = Stretch.Fill
                        };

                        PipeTop.Fill = new ImageBrush
                        {
                            ImageSource = new BitmapImage(
                                new Uri(@"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\felsotorony.png")),

                            Stretch = Stretch.Fill,
                            ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
                            Viewbox = new Rect(0.25, 0, 0.5, 0.73)
                        };

                        PipeBottom.Fill = new ImageBrush
                        {
                            ImageSource = new BitmapImage(
                                new Uri(@"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\alsotorony.png")),

                            Stretch = Stretch.Fill,
                            ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
                            Viewbox = new Rect(0.23, 0.13, 0.54, 0.87)
                        };



                        break;
                    default:
                        GameCanvas.Background = Brushes.LightBlue;
                        break;
                }
            }
            else
            {
                GameCanvas.Background = Brushes.LightBlue;
            }
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick -= GameLoop;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

       
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
           StartGame();
           StartButton.IsEnabled = false;
            Levels.Visibility = Visibility.Hidden;
            isGameOver = false;
        }
    }
}