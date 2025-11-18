using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class PoemLearningPage : ContentPage
{
    private readonly PoemLearningViewModel _viewModel;

    public PoemLearningPage(PoemLearningViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        await _viewModel.OnDisappearingAsync();
    }
}
