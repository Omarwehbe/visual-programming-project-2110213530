using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WPF_LoginForm.Models;
using WPF_LoginForm.Repositories;

namespace WPF_LoginForm.ViewModels
{
    public class LibraryViewModel : ViewModelBase
    {
        private readonly GameRepository _gameRepository;
        private readonly string _username;

        public ObservableCollection<GameModel> Games { get; }

        public LibraryViewModel(string username)
        {
            _username = username;
            _gameRepository = new GameRepository();
            Games = new ObservableCollection<GameModel>(_gameRepository.GetGameByOwner(username));
        }

        // Deletes the game from this user's library. Returns true if it worked.
        public bool RemoveGame(GameModel game)
        {
            try
            {
                _gameRepository.RemoveFromOwnership(_username, game.Title);
                foreach (var g in Games.Where(x => x.Title == game.Title).ToList())
                    Games.Remove(g);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not remove the game: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}
