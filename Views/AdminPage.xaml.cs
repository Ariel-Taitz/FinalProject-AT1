using SignInWorkout.ViewModels;

namespace SignInWorkout.Views;

public partial class AdminPage : ContentPage
{
	public AdminPage()
	{
		InitializeComponent();
        BindingContext = new AdminPageViewModel();
    }
}