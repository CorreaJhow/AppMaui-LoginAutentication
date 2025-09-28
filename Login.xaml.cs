namespace AppMauiLoginAutentication;

public partial class Login : ContentPage
{
    public Login()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            //Simulando uma lista de usuários para autenticação
            List<DadosUsuario> listaUsuarios = new List<DadosUsuario>
            {
                new DadosUsuario { Usuario = "admin", Senha = "admin" },
                new DadosUsuario { Usuario = "user", Senha = "user" }
            };

            //Buscando usuario inserido
            DadosUsuario usuarioDigitado = new DadosUsuario()
            {
                Usuario = txt_usuario.Text,
                Senha = txt_senha.Text,
            };

            if (listaUsuarios.Any(
                x => x.Usuario == usuarioDigitado.Usuario && x.Senha == usuarioDigitado.Senha))
            {
                await SecureStorage.Default.SetAsync("usuarioLogado", usuarioDigitado.Usuario);

                App.Current.MainPage = new Protegida();
            }
            else
            {
                throw new Exception("Usuario ou senha incorretos");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops rs", ex.Message, "Fechar");
        }
    }
}