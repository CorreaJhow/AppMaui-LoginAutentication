using System.Runtime.CompilerServices;

namespace AppMauiLoginAutentication;

public partial class Protegida : ContentPage
{
	public Protegida()
	{
		InitializeComponent();

		string? usuarioLogado = null;

		Task.Run(async () =>
		{
			usuarioLogado = await SecureStorage.Default.GetAsync("usuarioLogado");
		
			if(string.IsNullOrEmpty(usuarioLogado))
			{
				//Redirecionar para tela de login
				
				await DisplayAlert("Ops", "Usuário não autenticado, redirecionando para tela de login", "Ok");

                MainThread.BeginInvokeOnMainThread(() =>
				{
					App.Current.MainPage = new Login();
				});

				return;
            }

            lbl_boasVindas.Text = $"Bem vindo {usuarioLogado}";
        });
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		bool confirmacao = await DisplayAlert("Certeza?", "Deseja realmente sair?", "Sim", "Não");

		if (confirmacao) 
		{
			SecureStorage.Default.Remove("usuarioLogado");
            App.Current.MainPage = new Login();
        }
	}
}