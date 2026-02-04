using SignInWorkout.Models;
using SignInWorkout.Views;

namespace SignInWorkout
{
    public partial class App : Application
    {
        private Page _page;
        public User? CurrentUser { get; set; } = null;
        public bool IsDebugMode { get; set; } = true;
        public App(SignInPage page)
        {
            _page = page;
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //NavigationPage navPage;
            //if ((App.Current as App)!.IsDebugMode)
            //{
            //    //Navigate to Main Page
            //    User testUser = new User()
            //    {
            //        UserEmail = "Michael",
            //        UserPassword = "a",
            //        IsAdmin = true
            //    };
            //    (App.Current as App)!.CurrentUser = testUser;
            //    return new Window(new AppShell());
            //}
            return new Window(new NavigationPage(_page));
            //return new Window(navPage);
            //return new Window(new AppShell());
            // return new Window(navPage);
            //return new Window(new SignInPage());

        }
    }
}