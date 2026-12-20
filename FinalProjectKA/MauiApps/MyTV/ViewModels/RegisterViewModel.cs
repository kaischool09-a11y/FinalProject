
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class RegisterViewModel
    {
        private IDatabaseService database;

        public string Username { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

        public ICommand RegisterCommand { get; set; }

        public RegisterViewModel(IDatabaseService database)
        {
            this.database = database;

            RegisterCommand = new Command(async () =>
            {
                if (string.IsNullOrWhiteSpace(Username) ||
                    string.IsNullOrWhiteSpace(Password) ||
                    string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error", "Please fill in all fields", "OK");
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error", "Passwords do not match", "OK");
                    return;
                }

                bool exists = await database.DoesUserExistAsync(Username);

                if (exists)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error", "Username already exists", "OK");
                    return;
                }

                User newUser = new User
                {
                    Username = Username,
                    Password = Password,
                    Role = "Registered",
                    IsBlocked = false
                };

                await database.RegisterUserAsync(newUser);

                await Shell.Current.DisplayAlertAsync(
                    "Success", "Registration completed!", "OK");
            });
        }
    }
}
