using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

/// <summary>
/// 句型练习页面
/// </summary>
public partial class SentencePatternPracticePage : ContentPage
{
    private readonly SentencePatternPracticeViewModel _viewModel;

    public SentencePatternPracticePage(SentencePatternPracticeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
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
