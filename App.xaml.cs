
namespace AppMauiLoginAutentication
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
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
