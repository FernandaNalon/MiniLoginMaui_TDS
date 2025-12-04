using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniLoginMaui
{
    [QueryProperty(nameof(Username), "username")]
    [QueryProperty(nameof(Profile), "profile")]

    public partial class HomePage : ContentPage
    {
        public string Username { get; set; }
        public string Profile { get; set; }
    
        public HomePage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            WelcomeLabel.Text = $"Ola, {Username}!";
            ProfileLabel.Text = $"Perfil: {Profile}";
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }

    }
}
