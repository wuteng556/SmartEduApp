using SmartEduApp.ViewModels.Subject;

namespace SmartEduApp.Views.Subject;

public partial class ChineseLearningPage : ContentPage
{
    public ChineseLearningPage(ChineseLearningViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ChineseLearningViewModel viewModel && !viewModel.IsInitialized)
        {
            await viewModel.InitializeAsync();
        }
    }
}
