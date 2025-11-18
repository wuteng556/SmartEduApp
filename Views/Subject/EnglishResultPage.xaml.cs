using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

/// <summary>
/// 英语学习结果页面
/// </summary>
public partial class EnglishResultPage : ContentPage
{
    public EnglishResultPage(EnglishResultViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
