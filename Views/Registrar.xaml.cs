namespace mmorenoT2.Views;

public partial class Registrar : ContentPage
{
    public Registrar()
    {
        InitializeComponent();
    }

    private async void btnGuardar_Clicked(object sender, EventArgs e)
    {
        string usuarior = txtUsuarior.Text?.Trim() ?? "";
        string contrasenar = txtContrasenar.Text ?? "";

        if (string.IsNullOrEmpty(usuarior) || string.IsNullOrEmpty(contrasenar))
        {
            await DisplayAlertAsync("Error", "Por favor completa todos los campos.", "OK");
            return;
        }

        await Navigation.PushAsync(new vLogin(usuarior, contrasenar));
        await DisplayAlertAsync("Alerta", "Usuario guardado correctamente.", "Cerrar");
    }
}
