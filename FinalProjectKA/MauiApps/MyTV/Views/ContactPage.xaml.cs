
using  ViewModels;

namespace Views;

public partial class ContactPage : ContentPage
{
    public ContactPage() : this(new ContactViewModel())
    {
    }

    public ContactPage(ContactViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
