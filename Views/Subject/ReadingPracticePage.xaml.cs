using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class ReadingPracticePage : ContentPage, IQueryAttributable
{
    private readonly ReadingPracticeViewModel _viewModel;

    public ReadingPracticePage(ReadingPracticeViewModel viewModel)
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
