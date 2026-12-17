
using System.Windows.Input;
using Data;
using Models;

namespace ViewModels
{
    public class UpdateUserViewModel
    {
        private DatabaseService database;

        public string Username { get; set; }

        public ICommand UpdateCommand { get; set; }

        public UpdateUserViewModel(DatabaseService database)
        {
            this.database = database;

            Username = AppSession.CurrentUser.Username;

            UpdateCommand = new Command(async () =>
            {
                if (string.IsNullOrWhiteSpace(Username))
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error", "Username cannot be empty", "OK");
                    return;
                }

                var existingUser =
                    await database.GetUserByUsername(Username);

                if (existingUser != null &&
                    existingUser.UserId != AppSession.CurrentUser.UserId)
                {
                    await Shell.Current.DisplayAlertAsync(
                        "Error", "Username already exists", "OK");
                    return;
                }

                AppSession.CurrentUser.Username = Username;

                await database.UpdateUser(AppSession.CurrentUser);

                await Shell.Current.DisplayAlertAsync(
                    "Success", "Username updated successfully", "OK");
            });
        }
    }
}
