namespace mmorenoT2.Views;

public partial class vLogin : ContentPage
{
    private readonly string[] _users = { "Carlos", "Ana", "Jose" };
    private readonly string[] _pass  = { "carlos123", "ana123", "jose123" };

    private string _usuario = "";
    private string _contrasena = "";

    public vLogin()
    {
        InitializeComponent();
    }

    public vLogin(string usuario, string contrasena)
    {
        InitializeComponent();
        _usuario = usuario;
        _contrasena = contrasena;
    }

    private async void btnIniciar_Clicked(object sender, EventArgs e)
    {
        string usuarioIngresado = txtUsuario.Text?.Trim() ?? "";
        string passIngresada = txtContrasena.Text ?? "";

        // Verificar primero el usuario registrado manualmente
        if (!string.IsNullOrEmpty(_usuario) && _usuario == usuarioIngresado && _contrasena == passIngresada)
        {
            await Navigation.PushAsync(new Home(usuarioIngresado));
            return;
        }

        // Verificar en los vectores predefinidos
        int index = -1;
        for (int i = 0; i < _users.Length; i++)
        {
            if (_users[i].Equals(usuarioIngresado, StringComparison.OrdinalIgnoreCase) && _pass[i] == passIngresada)
            {
                index = i;
                break;
            }
        }

        if (index >= 0)
            await Navigation.PushAsync(new Home(_users[index]));
        else
            await DisplayAlertAsync("ERROR", "Usuario/Contrasena Incorrectos", "OK");
    }

    private async void btnRegistro_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Registrar());
    }
}
