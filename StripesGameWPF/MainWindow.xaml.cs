using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace StripesGameWPF
{
    public partial class MainWindow : Window
    {
        // Простой класс для работы с WPF-графикой
        class Stripe
        {
            public Rect Boundaries { get; set; }
            public Rectangle UiElement { get; set; } // Сам визуальный объект на экране
        }

        private List<Stripe> stripes = new List<Stripe>();
        private DispatcherTimer gameTimer = new DispatcherTimer();
        private Random rnd = new Random();

        private int N = 10;
        private bool isClickingAllowed = false;

        public MainWindow()
        {
            InitializeComponent();

            gameTimer.Interval = TimeSpan.FromSeconds(1);
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            double w = GameCanvas.ActualWidth;
            double h = GameCanvas.ActualHeight;
            if (w == 0 || h == 0) return;

            bool isVertical = rnd.Next(2) == 0;
            double sWidth = isVertical ? 50 : 250;
            double sHeight = isVertical ? 250 : 50;

            double x = rnd.NextDouble() * Math.Max(1, w - sWidth);
            double y = rnd.NextDouble() * Math.Max(1, h - sHeight);

            // Создаем реальный элемент интерфейса (Rectangle)
            Rectangle newShape = new Rectangle
            {
                Width = sWidth,
                Height = sHeight,
                Fill = new SolidColorBrush(Color.FromRgb((byte)rnd.Next(50, 200), (byte)rnd.Next(50, 200), (byte)rnd.Next(50, 200))),
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };

            // Ставим координаты
            Canvas.SetLeft(newShape, x);
            Canvas.SetTop(newShape, y);

            Stripe newStripe = new Stripe
            {
                Boundaries = new Rect(x, y, sWidth, sHeight),
                UiElement = newShape
            };

            stripes.Add(newStripe);
            GameCanvas.Children.Add(newShape); // Добавляем физический прямоугольник на экран (Canvas)

            // Условия игры
            if (stripes.Count >= N) isClickingAllowed = true;

            if (stripes.Count >= 2 * N)
            {
                gameTimer.Stop();
                MessageBox.Show("Вы проиграли! Слишком много полосок.");
                RestartGame();
            }
        }

        private void GameCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!isClickingAllowed) return;

            Point mousePoint = e.GetPosition(GameCanvas);

            // Ищем с конца (сверху экрана вниз)
            for (int i = stripes.Count - 1; i >= 0; i--)
            {
                if (stripes[i].Boundaries.Contains(mousePoint))
                {
                    bool isCovered = false;
                    for (int j = i + 1; j < stripes.Count; j++)
                    {
                        if (stripes[i].Boundaries.IntersectsWith(stripes[j].Boundaries))
                        {
                            isCovered = true;
                            break;
                        }
                    }

                    if (!isCovered)
                    {
                        // Удаляем картинку из графики WPF
                        GameCanvas.Children.Remove(stripes[i].UiElement);
                        // Удаляем из списка
                        stripes.RemoveAt(i);

                        if (stripes.Count == 0)
                        {
                            gameTimer.Stop();
                            MessageBox.Show("Вы выиграли!");
                            RestartGame();
                        }
                    }
                    break; // Перестаем искать
                }
            }
        }

        private void RestartGame()
        {
            stripes.Clear();
            GameCanvas.Children.Clear();
            isClickingAllowed = false;
            gameTimer.Start();
        }
    }
}