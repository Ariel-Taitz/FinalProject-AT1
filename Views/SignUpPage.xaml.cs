using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using SignInWorkout.Helper;
using SignInWorkout.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;

namespace SignInWorkout.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
        //BindingContext = viewModel;
    }
}