using SignInWorkout.ViewModels;
using SignInWorkout.Views;

namespace SignInWorkout
{
    public partial class AppShell : Shell
    {
        public AppShell(AppShellViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
            Routing.RegisterRoute(nameof(FirstPage), typeof(FirstPage));
            Routing.RegisterRoute(nameof(SecondPage), typeof(SecondPage));
            Routing.RegisterRoute("UserDetailsPage", typeof(Views.UserDetailsPage));

            //Routing.RegisterRoute(nameof(UsersListPage), typeof(UsersListPage));
            //Routing.RegisterRoute(nameof(UserDetailsPage), typeof(UserDetailsPage));
        }
    }
}
