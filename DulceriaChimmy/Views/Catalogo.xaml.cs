namespace DulceriaChimmy.Views;

public partial class Catalogo : ContentPage
{
	public Catalogo()
	{
		InitializeComponent();
	}

	private async void Button_Clicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Registrarse());
	}

	private async void Button_Clicked_1(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Proximamente());
	}
}