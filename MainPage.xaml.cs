namespace mmorenoT2
{
	public partial class MainPage : ContentPage
	{
		public MainPage()
		{
			InitializeComponent();
		}

		private bool TryParseNota(string texto, string nombreCampo, out double valor)
		{
			valor = 0;
			if (string.IsNullOrWhiteSpace(texto))
			{
				DisplayAlertAsync("Campo vacío", $"Por favor ingrese un valor en: {nombreCampo}", "OK");
				return false;
			}
			if (!double.TryParse(texto.Replace(',', '.'),
					System.Globalization.NumberStyles.Any,
					System.Globalization.CultureInfo.InvariantCulture,
					out valor))
			{
				DisplayAlertAsync("Dato inválido", $"El campo '{nombreCampo}' debe ser un número.", "OK");
				return false;
			}
			if (valor < 0 || valor > 10)
			{
				DisplayAlertAsync("Rango inválido", $"El campo '{nombreCampo}' debe estar entre 0 y 10.", "OK");
				return false;
			}
			return true;
		}

		private void OnCalcularClicked(object? sender, EventArgs e)
		{
			// Validar estudiante
			if (PickerEstudiante.SelectedIndex < 0)
			{
				DisplayAlertAsync("Estudiante requerido", "Por favor seleccione un estudiante.", "OK");
				return;
			}

			string nombre = PickerEstudiante.SelectedItem?.ToString() ?? "";

			// Validar y parsear notas
			if (!TryParseNota(EntryNS1.Text, "Nota Seguimiento 1", out double ns1)) return;
			if (!TryParseNota(EntryEx1.Text, "Examen 1", out double ex1)) return;
			if (!TryParseNota(EntryNS2.Text, "Nota Seguimiento 2", out double ns2)) return;
			if (!TryParseNota(EntryEx2.Text, "Examen 2", out double ex2)) return;

			// Cálculos
			double parcial1 = (ns1 * 0.3) + (ex1 * 0.2);
			double parcial2 = (ns2 * 0.3) + (ex2 * 0.2);
			double notaFinal = parcial1 + parcial2;

			// Actualizar labels en pantalla
			LblParcial1.Text = $"Nota Parcial 1: {parcial1:F2}";
			LblParcial2.Text = $"Nota Parcial 2: {parcial2:F2}";
			LblFinal.Text    = $"Nota Final: {notaFinal:F2}";

			// Estado
			string estado;
			if (notaFinal >= 7)
				estado = "✅ APROBADO";
			else if (notaFinal >= 5)
				estado = "⚠️ COMPLEMENTARIO";
			else
				estado = "❌ REPROBADO";

			var d = DatePickerFecha.Date ?? DateTime.Today;
			string fecha = $"{d.Day:D2}/{d.Month:D2}/{d.Year}";

			// DisplayAlert con resultados
			string mensaje =
				$"Nombre: {nombre}\n" +
				$"Fecha: {fecha}\n\n" +
				$"Nota Parcial 1: {parcial1:F2}\n" +
				$"Nota Parcial 2: {parcial2:F2}\n" +
				$"Nota Final: {notaFinal:F2}\n\n" +
				$"Estado: {estado}";

			DisplayAlertAsync("📋 Resultado", mensaje, "Cerrar");
		}

		private void OnLimpiarClicked(object? sender, EventArgs e)
		{
			PickerEstudiante.SelectedIndex = -1;
			EntryNS1.Text = string.Empty;
			EntryEx1.Text = string.Empty;
			EntryNS2.Text = string.Empty;
			EntryEx2.Text = string.Empty;
			DatePickerFecha.Date = DateTime.Today;
			LblParcial1.Text = "Nota Parcial 1: —";
			LblParcial2.Text = "Nota Parcial 2: —";
			LblFinal.Text    = "Nota Final: —";
		}
	}
}

