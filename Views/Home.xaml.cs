namespace mmorenoT2.Views;

public partial class Home : ContentPage
{
    public Home(string usuario)
    {
        InitializeComponent();
        DisplayAlertAsync("BIENVENIDO", "Bienvenido, " + usuario + "!", "OK");
        lblUsuario.Text = "Usuario conectado: " + usuario;
    }

    private async void btnNotas_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new vNotas());
    }
}
