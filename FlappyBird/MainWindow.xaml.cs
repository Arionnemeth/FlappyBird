
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FlappyBird
{
    public partial class MainWindow : Window
    {
        private List<string> levels = new List<string>
        {
          "Normál" ,"Esős", "Ködös"
        };

        private DispatcherTimer gameTimer = new DispatcherTimer();
        private Random r = new Random();

        private int score = 0;

        private bool isGameOver = false;
        private double birdVelocity = 0;
        private double gravity = 0.45;
        private double jumpStrength = -7.5;
        private double maxFallSpeed = 8;

        private ImageSource originalBirdSource;
        private Brush originalTopFill;
        private Brush originalBottomFill;
        private Brush originalBackground;
        private double originalBirdWidth;
        private double originalBirdHeight;
        private Stretch originalBirdStretch;
        private bool originalBirdClip;
        private Visibility originalSunVisibility;

        private List<(Rectangle top, Rectangle bottom)> pipes = new List<(Rectangle top, Rectangle bottom)>();
        private int pipeTimer = 0;
        public MainWindow()
        {
            InitializeComponent();

            Levels.ItemsSource = levels;

            originalBirdSource = Bird.Source;
            originalTopFill = PipeTop.Fill;
            originalBottomFill = PipeBottom.Fill;
            originalBackground = GameCanvas.Background;

            originalBirdWidth = Bird.Width;
            originalBirdHeight = Bird.Height;
            originalBirdStretch = Bird.Stretch;
            originalBirdClip = Bird.ClipToBounds;
            originalSunVisibility = Sun.Visibility;

            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick += GameLoop;
        }


        public void MoveBird()
        {
            double currentGravity = gravity;

            if (Levels.SelectedItem?.ToString() == "Esős")
            {
                currentGravity = 0.65;
            }


            birdVelocity += currentGravity;

            birdVelocity = Math.Min(
                birdVelocity, maxFallSpeed);

            double birdTop = Canvas.GetTop(Bird);

            Canvas.SetTop(
                Bird,
                birdTop + birdVelocity
            );
        }

        private void Jump()
        {
            if (!gameTimer.IsEnabled)
                return;

            birdVelocity = jumpStrength;
        }

        private void JumpSpaceButton(
            object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && gameTimer.IsEnabled)
            {
                e.Handled = true;

                if (!e.IsRepeat)
                {
                    Jump();
                }
            }
        }


        private void JumpButton_Click(
            object sender, RoutedEventArgs e)
        {
            Jump();
        }


        public void SpawnPipes()
        {
            double gap = r.Next(100, 151);
            double canvasHeight = GameCanvas.ActualHeight;

            int maxHeight = (int)(canvasHeight - gap - 50);

            if (maxHeight <= 50)
                return;

            double topHeight = r.Next(50, maxHeight);
            double bottomHeight = canvasHeight - topHeight - gap;

            Rectangle top = new Rectangle
            {
                Width = PipeTop.Width,
                Height = topHeight,
                Fill = PipeTop.Fill
            };

            Rectangle bottom = new Rectangle
            {
                Width = PipeBottom.Width,
                Height = bottomHeight,
                Fill = PipeBottom.Fill
            };

            Canvas.SetLeft(top, GameCanvas.ActualWidth);
            Canvas.SetTop(top, 0);

            Canvas.SetLeft(bottom, GameCanvas.ActualWidth);
            Canvas.SetTop(bottom, topHeight + gap);

            Panel.SetZIndex(top, -1);
            Panel.SetZIndex(bottom, -1);

            GameCanvas.Children.Add(top);
            GameCanvas.Children.Add(bottom);

            pipes.Add((top, bottom));
        }



        public void MovePipes()
        {
            double speed = 7;

            pipeTimer++;

            if (pipeTimer >= 40)
            {
                SpawnPipes();
                pipeTimer = 0;
            }

            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                Rectangle top = pipes[i].top;
                Rectangle bottom = pipes[i].bottom;

                double oldLeft = Canvas.GetLeft(top);
                double newLeft = oldLeft - speed;

                Canvas.SetLeft(top, newLeft);
                Canvas.SetLeft(bottom, newLeft);

                double birdLeft = Canvas.GetLeft(Bird);
                double birdTop = Canvas.GetTop(Bird);
                if (oldLeft + top.Width >= birdLeft &&
                    newLeft + top.Width < birdLeft)
                {
                    score++;
                    ScoreUpdate();
                }
                if (newLeft < birdLeft + Bird.Width &&
                    newLeft + top.Width > birdLeft &&
                    (birdTop < Canvas.GetTop(top) + top.Height ||
                     birdTop + Bird.Height > Canvas.GetTop(bottom)))
                {
                    Death();
                    return;
                }
                if (newLeft + top.Width < 0)
                {
                    GameCanvas.Children.Remove(top);
                    GameCanvas.Children.Remove(bottom);
                    pipes.RemoveAt(i);
                }
            }
            if (Canvas.GetTop(Bird) + Bird.Height >
                    GameCanvas.ActualHeight ||
                Canvas.GetTop(Bird) < 0)
            {
                Death();
            }
            if(score % 2 == 0 && score != 0)
            {
                speed += 1;
            }
        }

        public void ClearPipes()
        {
            foreach (var pipe in pipes)
            {
                GameCanvas.Children.Remove(pipe.top);
                GameCanvas.Children.Remove(pipe.bottom);
            }

            pipes.Clear();
        }

        public void ScoreUpdate()
        {
            ScoreText.Text = "Score: " + score;
        }

        private void RemoveEffects()
        {
            for (int i = GameCanvas.Children.Count - 1;
                 i >= 0; i--)
            {
                if (GameCanvas.Children[i] is Rectangle rect)
                {
                    string tag = rect.Tag?.ToString();

                    if (tag == "Rain" || tag == "Fog")
                    {
                        GameCanvas.Children.RemoveAt(i);
                    }
                }
            }
        }

        public void Death()
        {
            if (!gameTimer.IsEnabled)
                return;

            gameTimer.Stop();

            ClearPipes();

            ClearFog();

            birdVelocity = 0;

            RemoveEffects();

            MessageBox.Show(
                $"Game Over! Final Score: {score}"
            );

            score = 0;
            ScoreUpdate();

            double gapHeight = 150;

            double pipeHeight =
                (GameCanvas.ActualHeight - gapHeight) / 2;

            PipeTop.Height = pipeHeight;
            PipeBottom.Height = pipeHeight;

            Canvas.SetTop(PipeTop, 0);
            Canvas.SetTop(
                PipeBottom,
                pipeHeight + gapHeight
            );

            Canvas.SetLeft(
                PipeTop, GameCanvas.ActualWidth);

            Canvas.SetLeft(
                PipeBottom, GameCanvas.ActualWidth);

            Canvas.SetTop(Bird, 200);

            StartButton.IsEnabled = true;
            Levels.Visibility = Visibility.Visible;
            isGameOver = true;
        }


        public void RaindroppMovement()
        {
            for (int i = GameCanvas.Children.Count - 1;
                 i >= 0; i--)
            {
                if (GameCanvas.Children[i] is Rectangle raindrop
                    && raindrop.Tag?.ToString() == "Rain")
                {
                    double newTop =
                        Canvas.GetTop(raindrop) + 5;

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
                    Width = 20,
                    Height = 20,
                    Fill = Brushes.DeepSkyBlue,
                    Tag = "Rain",
                    IsHitTestVisible = false
                };

                double left = r.NextDouble() *
                    Math.Max(0,
                        GameCanvas.ActualWidth - raindrop.Width);

                Canvas.SetLeft(raindrop, left);
                Canvas.SetTop(raindrop, -12);

                raindrop.Fill = new ImageBrush
                {
                    ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\coin.png"
                            )
                        )
                };

                GameCanvas.Children.Add(raindrop);
            }
        }





        public void Fog()
        {
            foreach (UIElement element in GameCanvas.Children)
            {
                if (element is Rectangle rect &&
                    rect.Tag?.ToString() == "Fog")
                {
                    return;
                }
            }
            double fogStart = 110;

            Rectangle fog = new Rectangle
            {
                Width = GameCanvas.ActualWidth - fogStart,
                Height = GameCanvas.ActualHeight,
                Fill = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0.5),
                    EndPoint = new Point(1, 0.5),
                    GradientStops = new GradientStopCollection
            {
                new GradientStop(
                    Color.FromArgb(0, 37, 37, 37), 0.0),

                new GradientStop(
                    Color.FromArgb(255, 37, 37, 37), 0.45),

                new GradientStop(
                    Color.FromArgb(255, 37, 37, 37), 1.0)
            }
                },
                Tag = "Fog",
                IsHitTestVisible = false
            };
            Canvas.SetLeft(fog, fogStart);
            Canvas.SetTop(fog, 0);
            Panel.SetZIndex(fog, 100);
            GameCanvas.Children.Add(fog);
        }


        public void ClearFog()
        {
            for (int i = GameCanvas.Children.Count - 1; i >= 0; i--)
            {
                if (GameCanvas.Children[i] is Rectangle rect &&
                    rect.Tag?.ToString() == "Fog")
                {
                    GameCanvas.Children.RemoveAt(i);
                }
            }
        }

        public void GameLoop(object sender, EventArgs e)
        {
            MoveBird();
            MovePipes();

            if (!gameTimer.IsEnabled)
                return;

            if (Levels.SelectedItem?.ToString() == "Esős")
            {
                RaindroppMovement();
            }
            if (Levels.SelectedItem != null &&
    Levels.SelectedItem.ToString() == "Ködös")
            {
                Fog();
            }
        }

        public void StartGame()
        {
            isGameOver = false;
            birdVelocity = 0;
            score = 0;
            ScoreUpdate();
            ClearPipes();
            pipeTimer = 0;
            RemoveEffects();

            Canvas.SetTop(Bird, 200);
            Canvas.SetTop(PipeTop, 0);

            Bird.Source = originalBirdSource;
            Bird.Width = originalBirdWidth;
            Bird.Height = originalBirdHeight;
            Bird.Stretch = originalBirdStretch;
            Bird.ClipToBounds = originalBirdClip;

            PipeTop.Fill = originalTopFill;
            PipeBottom.Fill = originalBottomFill;

            GameCanvas.Background = originalBackground;
            Sun.Visibility = originalSunVisibility;

            string selectedLevel =
                Levels.SelectedItem?.ToString() ?? "";
            switch (selectedLevel)
            {

                case "Ködös":

                    GameCanvas.Background = Brushes.Gray;
                    Sun.Visibility = Visibility.Hidden;

                    Bird.Source = new BitmapImage(
                       new Uri(
                           @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\adolf_bacsi.png"
                       )
                   );

                    Bird.Width = 45;
                    Bird.Height = 42;
                    Bird.Stretch = Stretch.UniformToFill;
                    Bird.ClipToBounds = true;

                    GameCanvas.Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\berlin.png"
                            )
                        ),
                        Stretch = Stretch.Fill
                    };

                    PipeTop.Fill = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\felso_berlin.png"
                            )
                        ),

                        Stretch = Stretch.Fill,
                        ViewboxUnits =
                            BrushMappingMode.RelativeToBoundingBox,

                        Viewbox = new Rect(
                            0.25, 0, 0.5, 0.73
                        )
                    };

                    PipeBottom.Fill = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\also_berlin.png"
                            )
                        ),

                        Stretch = Stretch.Fill,
                        ViewboxUnits =
                            BrushMappingMode.RelativeToBoundingBox,

                        Viewbox = new Rect(
                            0.23, 0.13, 0.54, 0.87
                        )
                    };

                    Fog();

                    break;

                case "Esős":

                    Sun.Visibility = Visibility.Hidden;

                    Bird.Source = new BitmapImage(
                        new Uri(
                            @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\Netanjahu.png"
                        )
                    );

                    Bird.Width = 45;
                    Bird.Height = 42;
                    Bird.Stretch = Stretch.UniformToFill;
                    Bird.ClipToBounds = true;

                    GameCanvas.Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\telaviv.png"
                            )
                        ),
                        Stretch = Stretch.Fill
                    };

                    PipeTop.Fill = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\felsotorony.png"
                            )
                        ),

                        Stretch = Stretch.Fill,
                        ViewboxUnits =
                            BrushMappingMode.RelativeToBoundingBox,

                        Viewbox = new Rect(
                            0.25, 0, 0.5, 0.73
                        )
                    };

                    PipeBottom.Fill = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\alsotorony.png"
                            )
                        ),

                        Stretch = Stretch.Fill,
                        ViewboxUnits =
                            BrushMappingMode.RelativeToBoundingBox,

                        Viewbox = new Rect(
                            0.23, 0.13, 0.54, 0.87
                        )
                    };

                    break;

               case "Normál":     
                    
                    Sun.Visibility = Visibility.Hidden;

                    Bird.Source = new BitmapImage(
                        new Uri(
                            @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\Orban.png"
                        )
                    );
                    Bird.Width = 45;
                    Bird.Height = 42;
                    Bird.Stretch = Stretch.UniformToFill;
                    Bird.ClipToBounds = true;

                    GameCanvas.Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\budapest.png"
                            )
                        ),
                        Stretch = Stretch.Fill
                    };

                    PipeTop.Fill = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\felsomagyar.png"
                            )
                        ),

                        Stretch = Stretch.Fill,
                        ViewboxUnits =
                            BrushMappingMode.RelativeToBoundingBox,

                        Viewbox = new Rect(
                            0.25, 0, 0.5, 0.73
                        )
                    };

                    PipeBottom.Fill = new ImageBrush
                    {
                        ImageSource = new BitmapImage(
                            new Uri(
                                @"C:\Users\Arion\source\repos\FlappyBird\FlappyBird\Images\alsomagyar.png"
                            )
                        ),

                        Stretch = Stretch.Fill,
                        ViewboxUnits =
                            BrushMappingMode.RelativeToBoundingBox,

                        Viewbox = new Rect(
                            0.23, 0.13, 0.54, 0.87
                        )
                    };

                    break;
                default:

                    GameCanvas.Background = Brushes.LightBlue;
                    break;
            }
            PipeTop.Visibility = Visibility.Hidden;
            PipeBottom.Visibility = Visibility.Hidden;

            SpawnPipes();
            gameTimer.Start();
        }

        private void StartButton_Click(
            object sender, RoutedEventArgs e)
        {
            StartGame();

            StartButton.IsEnabled = false;
            Levels.Visibility = Visibility.Hidden;

            Keyboard.Focus(this);
        }
    }
}
