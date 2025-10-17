using DulceriaChimmy.Data;
using DulceriaChimmy.Models;
using System.Threading.Tasks;

namespace DulceriaChimmy.Views;

[QueryProperty("Item", "Item")]
public partial class Ingresar : ContentPage
{
	Usuarios usuarios;
	public Usuarios Usuario
	{
		get => BindingContext as Usuarios;
		set => BindingContext = value;
	}
	UsuariosDatabase database;
	public Ingresar(UsuariosDatabase usuariosDatabase)
	{
		InitializeComponent();
		database = usuariosDatabase;
		Usuario = new Usuarios();
	}
	public Ingresar()
	{
		InitializeComponent();
		database = new UsuariosDatabase(); // o deja nulo si no se necesita de inmediato
		Usuario = new Usuarios();
	}

	private async void Button_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(Usuario.Correo) || string.IsNullOrWhiteSpace(Usuario.Contrasenna))
		{
			await DisplayAlert("Falta de datos","Por favor coloca bien el nombre o la contraseña","ok");
			return;
		}
		var user = await database.GetUsuarioAsync(Usuario.Contrasenna, Usuario.Correo);
		if (user == null)
		{
			await DisplayAlert("Error", "El usuario no existe", "ok");
			return;
		}
		else if (user.Contrasenna != Usuario.Contrasenna || user.Correo != Usuario.Correo)
		{
			await DisplayAlert("Incorrecto", "Contraseña o Usuario equivocado", "ok");
			return;
		}
		else if (user.Contrasenna == Usuario.Contrasenna && user.Correo == Usuario.Correo)
		{
			//ir a la otra pagina
			await Navigation.PushAsync(new Catalogo());
		}
	}

	private async void Button_Clicked_1(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Registrarse());
	}
}