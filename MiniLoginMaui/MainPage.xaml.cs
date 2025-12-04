using System.Threading.Tasks;

namespace MiniLoginMaui
{
    public partial class MainPage : ContentPage
    {

        private string _currentProfile = "Administrador";
        public MainPage()
        {
            InitializeComponent();

            Feedback.Text = "Preencha seus dados para entrar";
        }

        private void OnUsernameTextChanged(object sender, TextChangedEventArgs e)
        {
            // Lógica para quando o texto do nome de usuário mudar (se necessário)

            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                Feedback.Text = "O nome de usuário não pode estar vazio.";
                Feedback.TextColor = Colors.Red;
            }
            else
            {
                Feedback.Text = $"Olá, {e.NewTextValue}! Escolha seu perfil e clique em Entrar.";
                Feedback.TextColor = Colors.Black;
            }

        }

        private void OnProfileChanged(object sender, EventArgs e)
        {
            if (PerfilPicker.SelectedIndex == -1)
            {
                _currentProfile = "Administrador";
                return;
            }
            _currentProfile = PerfilPicker.Items[PerfilPicker.SelectedIndex];

            Feedback.Text = $"Perfil selecionado: {_currentProfile}";
            Feedback.TextColor = Colors.Black;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var username = UserNameEntry.Text;
            var password = SenhaEntry.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace (password))
            {
                Feedback.Text = "Usuario e Senha sao obrigatorios.";
                Feedback.TextColor = Colors.Red;
                return;
            }

            Feedback.Text = $"Bem-vindo, {username}! Voce entrou como {_currentProfile}.";
            Feedback.TextColor = Colors.Green;

            var route = $"{nameof(HomePage)}?username={Uri.EscapeDataString(username)}&profile={Uri.EscapeDataString(_currentProfile)}";

            await Shell.Current.GoToAsync(route);
        }

    }
}
