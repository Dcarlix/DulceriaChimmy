namespace DulceriaChimmy.Views;

public partial class Proximamente : ContentPage
{
	public Proximamente()
	{
		InitializeComponent();
	}

	private async void Button_Clicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Catalogo());
	}
}