using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

/// <summary>
/// 英语学习主页面
/// </summary>
public partial class EnglishLearningPage : ContentPage
{
    private readonly EnglishLearningViewModel _viewModel;

    public EnglishLearningPage(EnglishLearningViewModel viewModel)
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
