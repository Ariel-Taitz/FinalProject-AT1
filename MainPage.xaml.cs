using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using SignInWorkout.ViewModels;
using System.Threading.Tasks;

namespace SignInWorkout
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainPageViewModel();
        }

        //private async void TestButton_Clicked(object sender, EventArgs e)
        //{
        //    //TestLable.Text = "Main Thread";
        //    //Toast.Make("Main Thread", ToastDuration.Short, 14).Show();
        //    //string result = await Test();
        //    //TestLable.Text = $"\n{result}";
        //}
        //private async Task<string> Test()
        //{
        //    Thread.Sleep(4000);
        //    return "End Test";

        //}
    }
}
