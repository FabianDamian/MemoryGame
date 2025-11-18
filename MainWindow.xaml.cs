using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MemoryGame
{
    public partial class MainWindow : Window
    {
        Button firstCard = null;
        Button secondCard = null;

        bool canClick = true;
        int moves = 0;
        int matched = 0;

        List<string> symbols = new List<string>()
        {
            "🐶","🐶","🐱","🐱",
            "🍎","🍎","🌈","🌈",
            "⭐","⭐","💎","💎",
            "🔥","🔥","🎁","🎁"
        };

        public MainWindow()
        {
            InitializeComponent();
            StartGame();
        }

        private void StartGame()
        {
            Board.Children.Clear();
            moves = 0;
            matched = 0;

            MovesText.Text = "0";
            WinScreen.Visibility = Visibility.Hidden;

            Random rand = new Random();
            var shuffled = symbols.OrderBy(x => rand.Next()).ToList();

            foreach (var symbol in shuffled)
            {
                Button card = new Button();
                card.Style = (Style)FindResource("CardStyle");
                card.Tag = symbol;
                card.Content = "";
                card.Background = new SolidColorBrush(Color.FromRgb(60, 60, 90));
                card.Click += Card_Click;

                Board.Children.Add(card);
            }
        }

        private async void Card_Click(object sender, RoutedEventArgs e)
        {
            if (!canClick) return;

            Button clicked = sender as Button;

            if (clicked.Content.ToString() != "") return;

            await Flip(clicked, true);

            if (firstCard == null)
            {
                firstCard = clicked;
                return;
            }

            secondCard = clicked;
            canClick = false;

            moves++;
            MovesText.Text = moves.ToString();


            // ✔ PARA
            if (firstCard.Tag.ToString() == secondCard.Tag.ToString())
            {
                matched++;

                PlayFlash(firstCard);
                PlayFlash(secondCard);

                firstCard = null;
                secondCard = null;
                canClick = true;

                if (matched == symbols.Count / 2)
                    ShowWinAnimation();

                return;
            }

            // ❌ NIE PASUJĄ
            await Task.Delay(500);

            await Flip(firstCard, false);
            await Flip(secondCard, false);

            firstCard = null;
            secondCard = null;
            canClick = true;
        }


        // ✔ animacja flip (połowa w XAML, połowa tu)
        private async Task Flip(Button card, bool show)
        {
            await Task.Delay(150); // czekamy aż XAML zwęzi kartę

            if (show)
            {
                card.Content = card.Tag.ToString();
                card.Background = new SolidColorBrush(Color.FromRgb(255, 150, 50));
            }
            else
            {
                card.Content = "";
                card.Background = new SolidColorBrush(Color.FromRgb(60, 60, 90));
            }
        }

        // ✔ efekt BŁYSKU przy trafieniu pary
        private void PlayFlash(Button card)
        {
            Storyboard flash = (Storyboard)FindResource("FlashEffect");
            Border border = (Border)card.Template.FindName("Border", card);

            flash.Begin(border);
        }

        // ✔ animacja wygranej
        private void ShowWinAnimation()
        {
            WinScreen.Visibility = Visibility.Visible;
            WinText.Text = $"🏆 WYGRAŁEŚ!\nWykonałeś {moves} ruchów";

            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(500));
            WinText.BeginAnimation(OpacityProperty, fade);

            DoubleAnimation pulse = new DoubleAnimation(1, 1.2,
                TimeSpan.FromMilliseconds(700))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            WinText.RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, pulse);
            WinText.RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, pulse);

            canClick = false;
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }
    }
}
