using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp5
{
    public partial class MainWindow : Window
    {
        int y = 70;
        Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            int choice = rnd.Next(0, 2); 

            if (choice == 0)
            {
                Button a = new Button();
                a.Content = "Кнопка";
                a.Width = 100;
                a.Height = 25;
                Canvas.SetLeft(a, 20);
                Canvas.SetTop(a, y);
                canvas1.Children.Add(a);
            }
            else
            {
                TextBox b = new TextBox();
                b.Text = "Поле ввода";
                b.Width = 100;
                b.Height = 25;
                Canvas.SetLeft(b, 20);
                Canvas.SetTop(b, y);
                canvas1.Children.Add(b);
            }

            y = y + 60;
        }

        private void btnResize_Click(object sender, RoutedEventArgs e)
        {
            foreach (UIElement c in canvas1.Children)
            {
                if (c is TextBox)
                {
                    (c as TextBox).Height = (c as TextBox).Height * 2;
                }
            }
        }
    }
}
