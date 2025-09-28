
namespace AppMauiLoginAutentication
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            string? usuarioLogado = null;

            Task.Run(async () =>
            {
                usuarioLogado = await SecureStorage.Default.GetAsync("usuarioLogado");

                if (string.IsNullOrEmpty(usuarioLogado))
                {
                    MainPage = new Login();
                }
                else
                {
                    MainPage = new Protegida();
                }
            });

            MainPage = new Login();
        }

        //Reescrevendo metodo padrao de create window com propriedades especificas
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Title = "Login Authentication App";
            window.Width = 400;
            window.Height = 700;

            return window;
        }
    }
}
