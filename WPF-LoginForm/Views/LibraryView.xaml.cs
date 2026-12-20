using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPF_LoginForm.Models;
using WPF_LoginForm.ViewModels;

namespace WPF_LoginForm.Views
{
    /// <summary>
    /// Interaction logic for LibraryView.xaml
    /// </summary>
    public partial class LibraryView : UserControl
    {
        public LibraryView()
        {
            InitializeComponent();
            DataContextChanged += LibraryView_DataContextChanged;
        }

        private void LibraryView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is LibraryViewModel viewModel)
            {
                LoadGamesFromCollection(viewModel.Games);
            }
        }
        private void LoadGamesFromCollection(IEnumerable<GameModel> games)
        {
            StackPanel.Children.Clear();
            foreach (GameModel game in games)
            {
                var border = new Border
                {
                    Margin = new Thickness(0, 0, 0, 10),
                    Padding = new Thickness(5)
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var image = new Image
                {
                    Source = WPF_LoginForm.Core.ImageHelper.Load(game.ImagePath),
                    Width = 200,
                    Height = 80,
                };
                Grid.SetColumn(image, 0);
                grid.Children.Add(image);

                var label = new TextBlock
                {
                    Text = game.Title,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10, 0, 0, 0),
                    FontSize = 24,
                    Foreground = Brushes.White
                };
                Grid.SetColumn(label, 1);
                grid.Children.Add(label);

                // Play + Remove buttons side by side
                var buttonsPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 15, 0)
                };

                var modernButton = new CustomControls.ModernButton
                {
                    ButtonContent = "Play",
                    Width = 60,
                    Height = 30,
                    Margin = new Thickness(0, 0, 10, 0)
                };
                modernButton.Click += (s, e) =>
                {
                    MessageBox.Show($"Launching {label.Text}");
                };
                buttonsPanel.Children.Add(modernButton);

                var removeButton = new Button
                {
                    Content = "Remove",
                    Width = 70,
                    Height = 30,
                    Style = (Style)FindResource("RemoveButtonStyle")
                };
                removeButton.Click += (s, e) =>
                {
                    var answer = MessageBox.Show(
                        $"Remove \"{game.Title}\" from your library?",
                        "Remove game",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);
                    if (answer != MessageBoxResult.Yes) return;

                    if (DataContext is LibraryViewModel vm && vm.RemoveGame(game))
                    {
                        LoadGamesFromCollection(vm.Games);
                    }
                };
                buttonsPanel.Children.Add(removeButton);

                Grid.SetColumn(buttonsPanel, 2);
                grid.Children.Add(buttonsPanel);

                border.Child = grid;


                StackPanel.Children.Add(border);
            }
        }
    }
}
