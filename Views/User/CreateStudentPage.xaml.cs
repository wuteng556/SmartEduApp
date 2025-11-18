using SmartEduApp.ViewModels.User;

namespace SmartEduApp.Views.User;

public partial class CreateStudentPage : ContentPage
{
    private readonly CreateStudentViewModel _viewModel;

    public CreateStudentPage(CreateStudentViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_viewModel.IsInitialized)
        {
            await _viewModel.InitializeAsync();
        }

        await _viewModel.OnAppearingAsync();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        await _viewModel.OnDisappearingAsync();
    }
}
