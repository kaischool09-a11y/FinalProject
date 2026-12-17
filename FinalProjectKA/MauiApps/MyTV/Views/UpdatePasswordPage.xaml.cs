
using ViewModels;

namespace Views;

public partial class UpdatePasswordPage : ContentPage
{
    public UpdatePasswordPage() : this(new UpdatePasswordViewModel())
    {
    }

    public UpdatePasswordPage(UpdatePasswordViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
