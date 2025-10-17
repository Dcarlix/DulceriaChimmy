using DulceriaChimmy.Data;
using DulceriaChimmy.Models;
using System.Threading.Tasks;

namespace DulceriaChimmy.Views;

public partial class Registrarse : ContentPage
{
	Usuarios usuarios;
	public Usuarios Usuario
	{
		get => BindingContext as Usuarios;
		set => BindingContext = value;
	}
	UsuariosDatabase database;
	public Registrarse(UsuariosDatabase usuariosDatabase)
	{
		InitializeComponent();
		database = usuariosDatabase;
		Usuario = new Usuarios();
	}
	public Registrarse()
	{
		InitializeComponent();
		database = new UsuariosDatabase(); // o deja nulo si no se necesita de inmediato
		Usuario = new Usuarios();
	}

	private async void Button_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(Usuario.Nombre) || string.IsNullOrWhiteSpace(Usuario.Correo) || string.IsNullOrWhiteSpace(Usuario.Contrasenna) || Usuario.Tel < 10000000)
		{
			await DisplayAlert("Error", "No puedes dejar un campo vacio", "ok");
			return;
		}
		await database.SaveUsuarioAsync(Usuario);
		await Navigation.PushAsync(new Ingresar());

	}

	private async void Button_Clicked_1(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Ingresar());
	}
}