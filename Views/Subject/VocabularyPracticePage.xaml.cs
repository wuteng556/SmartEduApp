using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

/// <summary>
/// 词汇练习页面
/// </summary>
public partial class VocabularyPracticePage : ContentPage
{
    private readonly VocabularyPracticeViewModel _viewModel;

    public VocabularyPracticePage(VocabularyPracticeViewModel viewModel)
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
