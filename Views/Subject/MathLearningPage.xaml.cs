using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class MathLearningPage : ContentPage
{
    private readonly MathLearningViewModel _viewModel;

    public MathLearningPage(MathLearningViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
        await _viewModel.OnAppearingAsync();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        await _viewModel.OnDisappearingAsync();
    }
}
