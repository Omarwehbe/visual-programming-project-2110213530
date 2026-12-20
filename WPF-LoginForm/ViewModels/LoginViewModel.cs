using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using WPF_LoginForm.Models;
using WPF_LoginForm.Repositories;

namespace WPF_LoginForm.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private string _username;
        private SecureString _password;
        private string _errorMessage;
        private bool _isViewVisible = true;

        private bool _isRegisterMode;
        private string _regUsername;
        private string _regEmail;
        private SecureString _regPassword;
        private string _regMessage;
        private string _infoMessage;

        private IUserRepository userRepository;
        public string Username
        {
            get
            {
                return _username;
            }

            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        public SecureString Password
        {
            get
            {
                return _password;
            }

            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public string ErrorMessage
        {
            get
            {
                return _errorMessage;
            }

            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        public bool IsViewVisible
        {
            get
            {
                return _isViewVisible;
            }

            set
            {
                _isViewVisible = value;
                OnPropertyChanged(nameof(IsViewVisible));
            }
        }

        // ----- Create user (register) properties -----
        public bool IsRegisterMode
        {
            get { return _isRegisterMode; }
            set { _isRegisterMode = value; OnPropertyChanged(nameof(IsRegisterMode)); }
        }

        public string RegUsername
        {
            get { return _regUsername; }
            set { _regUsername = value; OnPropertyChanged(nameof(RegUsername)); }
        }

        public string RegEmail
        {
            get { return _regEmail; }
            set { _regEmail = value; OnPropertyChanged(nameof(RegEmail)); }
        }

        public SecureString RegPassword
        {
            get { return _regPassword; }
            set { _regPassword = value; OnPropertyChanged(nameof(RegPassword)); }
        }

        public string RegMessage
        {
            get { return _regMessage; }
            set { _regMessage = value; OnPropertyChanged(nameof(RegMessage)); }
        }

        public string InfoMessage
        {
            get { return _infoMessage; }
            set { _infoMessage = value; OnPropertyChanged(nameof(InfoMessage)); }
        }

        public ICommand LoginCommand { get; }
        public ICommand ShowRegisterCommand { get; }
        public ICommand ShowLoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public LoginViewModel()
        {
            userRepository = new UserRepository();
            LoginCommand = new ViewModelCommand(ExecuteLoginCommand, CanExecuteLoginCommand);
            ShowRegisterCommand = new ViewModelCommand(p => ShowRegister());
            ShowLoginCommand = new ViewModelCommand(p => ShowLogin());
            RegisterCommand = new ViewModelCommand(ExecuteRegisterCommand);
        }

        private void ShowRegister()
        {
            ErrorMessage = string.Empty;
            InfoMessage = string.Empty;
            RegMessage = string.Empty;
            IsRegisterMode = true;
        }

        private void ShowLogin()
        {
            RegMessage = string.Empty;
            InfoMessage = string.Empty;
            ErrorMessage = string.Empty;
            IsRegisterMode = false;
        }

        private void ExecuteRegisterCommand(object obj)
        {
            RegMessage = string.Empty;

            string user = (RegUsername ?? string.Empty).Trim();
            string email = (RegEmail ?? string.Empty).Trim();
            string pass = RegPassword == null ? string.Empty : new NetworkCredential(string.Empty, RegPassword).Password;

            if (user.Length < 3)
            {
                RegMessage = "* Username must be at least 3 characters";
                return;
            }
            if (email.Length == 0 || email.Contains(" ") || !email.Contains("@") || email.LastIndexOf('.') < email.IndexOf('@'))
            {
                RegMessage = "* Please enter a valid email";
                return;
            }
            if (pass.Length < 3)
            {
                RegMessage = "* Password must be at least 3 characters";
                return;
            }

            try
            {
                if (userRepository.GetByUsername(user) != null)
                {
                    RegMessage = "* This username is already taken";
                    return;
                }

                userRepository.Add(new UserModel { Username = user, Email = email, Password = pass });
            }
            catch (Exception ex)
            {
                RegMessage = "* Could not create user: " + ex.Message;
                return;
            }

            // Success: go back to the login page with the new username filled in
            RegUsername = string.Empty;
            RegEmail = string.Empty;
            RegPassword = null;
            Username = user;
            IsRegisterMode = false;
            ErrorMessage = string.Empty;
            InfoMessage = "Account created! You can log in now.";
        }

        private bool CanExecuteLoginCommand(object obj)
        {
            bool validData;
            if (string.IsNullOrWhiteSpace(Username) || Username.Length < 3 ||
                Password == null || Password.Length < 3)
                validData = false;
            else
                validData = true;
            return validData;
        }

        private void ExecuteLoginCommand(object obj)
        {
            var isValidUser = userRepository.AuthenticateUser(new NetworkCredential(Username, Password));
            if (isValidUser)
            {
                Thread.CurrentPrincipal = new GenericPrincipal(
                    new GenericIdentity(Username), null);
                IsViewVisible = false;
            }
            else
            {
                ErrorMessage = "* Invalid username or password";
            }
        }
    }
}
