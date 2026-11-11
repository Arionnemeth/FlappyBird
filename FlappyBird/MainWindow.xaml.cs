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
        public MainWindow()
        {
            InitializeComponent();
        }

        private DispatcherTimer gameTimer = new DispatcherTimer();
        private Random r = new Random();
        private int score = 0;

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
                    Canvas.SetTop(Bird, Math.Max(0, birdTop - 60));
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
        }

        public void GameLoop(object sender, EventArgs e)
        {
            MoveBird();
            MovePipes();
        }
        public void StartGame()
        {
            Canvas.SetTop(PipeTop, 0);

            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick -= GameLoop;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
           StartGame();
           StartButton.IsEnabled = false;
        }
    }
}