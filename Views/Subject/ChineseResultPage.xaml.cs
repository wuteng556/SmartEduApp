using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class ChineseResultPage : ContentPage, IQueryAttributable
{
    private readonly ChineseResultViewModel _viewModel;

    public ChineseResultPage(ChineseResultViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // 接收导航参数
        if (query.ContainsKey("moduleType") && query["moduleType"] is string moduleType)
        {
            _viewModel.ModuleType = moduleType;
        }

        if (query.ContainsKey("totalQuestions") && query["totalQuestions"] is int totalQuestions)
        {
            _viewModel.TotalQuestions = totalQuestions;
        }

        if (query.ContainsKey("correctCount") && query["correctCount"] is int correctCount)
        {
            _viewModel.CorrectCount = correctCount;
        }

        if (query.ContainsKey("learningMinutes") && query["learningMinutes"] is int learningMinutes)
        {
            _viewModel.LearningMinutes = learningMinutes;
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
