using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class CalculationPage : ContentPage
{
    private readonly CalculationViewModel _viewModel;

    public CalculationPage(CalculationViewModel viewModel)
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

    /// <summary>
    /// 数字按钮点击
    /// </summary>
    private void OnNumberClicked(object sender, EventArgs e)
    {
        if (sender is Button button)
        {
            var number = button.Text;
            _viewModel.StudentAnswer += number;
        }
    }

    /// <summary>
    /// 删除按钮点击
    /// </summary>
    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_viewModel.StudentAnswer))
        {
            _viewModel.StudentAnswer = _viewModel.StudentAnswer[..^1];
        }
    }

    /// <summary>
    /// 页面返回时的处理
    /// </summary>
    protected override bool OnBackButtonPressed()
    {
        // 拦截返回按钮，显示退出确认
        _ = _viewModel.ExitExerciseCommand.ExecuteAsync(null);
        return true; // 返回true表示已处理
    }
}
