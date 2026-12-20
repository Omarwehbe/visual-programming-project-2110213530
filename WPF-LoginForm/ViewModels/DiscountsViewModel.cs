using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using WPF_LoginForm.Models;
using WPF_LoginForm.Repositories;

namespace WPF_LoginForm.ViewModels
{
    public class DiscountsViewModel : ViewModelBase
    {
        private readonly IGameRepository _gameRepository;
        private ObservableCollection<GameModel> _games;

        public IGameRepository GameRepository { get; set; }
        public ObservableCollection<GameModel> Games
        {
            get { return _games; }
            set { _games = value; OnPropertyChanged(nameof(Games)); }
        }
        public DiscountsViewModel()
        {
            _gameRepository = new GameRepository();
            LoadGames();
        }
        private void LoadGames()
        {
            var games = _gameRepository.GetDiscounted();
            Games = new ObservableCollection<GameModel>(games);
        }
        public void AddToOwnership(String Title)
        {
            try
            {
                string username = Thread.CurrentPrincipal.Identity.Name;
                using (var connection = GetConnection())
                {
                    connection.Open();

                    // Don't allow buying the same game twice
                    using (var check = new SqlCommand("SELECT COUNT(*) FROM [Ownership] WHERE Title = @Title AND Username = @Username", connection))
                    {
                        check.Parameters.AddWithValue("@Title", Title);
                        check.Parameters.AddWithValue("@Username", username);
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("You already own this game.", "Already in your library", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }

                    string query = "INSERT INTO [Ownership] (Title, Username) VALUES (@Title, @Username)";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", Title);
                        command.Parameters.AddWithValue("@Username", username);
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Game added to your library!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        protected SqlConnection GetConnection()
        {
            String _connectionString = "Server=(localdb)\\MSSQLLocalDB; Database=GameStoreDb; Integrated Security=true";
            return new SqlConnection(_connectionString);
        }
    }
}
