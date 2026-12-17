
using  ViewModels;

namespace Views;

public partial class RecommendationsPage : ContentPage
{
    public RecommendationsPage() : this(new RecommendationsViewModel())
    {
    }

    public RecommendationsPage(RecommendationsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
