using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class MathResultPage : ContentPage
{
    public MathResultPage(MathResultViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    /// <summary>
    /// 禁用返回按钮
    /// </summary>
    protected override bool OnBackButtonPressed()
    {
        // 返回true表示已处理，阻止默认返回行为
        return true;
    }
}
