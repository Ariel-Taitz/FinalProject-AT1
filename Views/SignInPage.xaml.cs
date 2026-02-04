using SignInWorkout.Helper;
using SignInWorkout.Models;
using SignInWorkout.Service;
using SignInWorkout.ViewModels;
using static System.Net.Mime.MediaTypeNames;

namespace SignInWorkout.Views;

public partial class SignInPage : ContentPage
{

    public SignInPage(SignInViewModel vm)
    {
        InitializeComponent();
        vm.Navigation = this.Navigation;
        BindingContext = vm;
    }
}