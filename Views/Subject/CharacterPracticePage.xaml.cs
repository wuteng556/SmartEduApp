using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class CharacterPracticePage : ContentPage, IQueryAttributable
{
    private readonly CharacterPracticeViewModel _viewModel;

    public CharacterPracticePage(CharacterPracticeViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // 接收导航参数
        if (query.ContainsKey("grade") && query["grade"] is int grade)
        {
            _viewModel.Grade = grade;
        }

        if (query.ContainsKey("difficulty") && query["difficulty"] is string difficulty)
        {
            _viewModel.Difficulty = difficulty;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 初始化ViewModel
        if (!_viewModel.IsInitialized)
        {
            await _viewModel.InitializeAsync();
        }
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        await _viewModel.OnDisappearingAsync();
    }
}
