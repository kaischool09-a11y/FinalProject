
using ViewModels;

namespace Views;

public partial class SearchPage : ContentPage
{
    public SearchPage() : this(new SearchViewModel())
    {
    }

    public SearchPage(SearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
