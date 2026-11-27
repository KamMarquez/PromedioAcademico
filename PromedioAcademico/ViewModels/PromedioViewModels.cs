using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PromedioAcademico.Models;

namespace PromedioAcademico.ViewModels
{
	public class PromedioViewModel : INotifyPropertyChanged
	{
		private string _cal1 = "";
		private string _cal2 = "";
		private string _cal3 = "";
		private string _promedioTexto = "";
		private string _nivel = "";
		private string _mensaje = "";

		public string Cal1 { get => _cal1; set { _cal1 = value; OnPropertyChanged(); } }
		public string Cal2 { get => _cal2; set { _cal2 = value; OnPropertyChanged(); } }
		public string Cal3 { get => _cal3; set { _cal3 = value; OnPropertyChanged(); } }

		public string PromedioTexto { get => _promedioTexto; set { _promedioTexto = value; OnPropertyChanged(); } }
		public string Nivel { get => _nivel; set { _nivel = value; OnPropertyChanged(); } }
		public string Mensaje { get => _mensaje; set { _mensaje = value; OnPropertyChanged(); } }

		public ICommand CalcularCommand { get; }

		public PromedioViewModel()
		{
			CalcularCommand = new Command(Calcular);
		}

		private void Calcular()
		{
			// Limpiar para no mostrar un resultado anterior como nuevo
			PromedioTexto = "";
			Nivel = "";
			Mensaje = "";

			if (!TryLeer(Cal1, out double c1) ||
				!TryLeer(Cal2, out double c2) ||
				!TryLeer(Cal3, out double c3))
			{
				Mensaje = "Captura las tres calificaciones con números válidos.";
				return;
			}

			if (!EnRango(c1) || !EnRango(c2) || !EnRango(c3))
			{
				Mensaje = "Las calificaciones deben estar entre 0 y 10.";
				return;
			}

			var modelo = new Promedio
			{
				Calificacion1 = c1,
				Calificacion2 = c2,
				Calificacion3 = c3
			};

			double promedio = modelo.Calcular();

			Nivel = ObtenerNivel(promedio);
			PromedioTexto = promedio.ToString("F2", CultureInfo.InvariantCulture);
		}

		private static string ObtenerNivel(double promedio)
		{
			if (promedio < 7) return "No acreditado";
			if (promedio < 8) return "Suficiente";
			if (promedio < 9) return "Bueno";
			return "Excelente";
		}

		private static bool EnRango(double valor) => valor >= 0 && valor <= 10;

		private static bool TryLeer(string texto, out double valor)
		{
			valor = 0;
			if (string.IsNullOrWhiteSpace(texto)) return false;
			texto = texto.Trim().Replace(',', '.');
			return double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out valor)
				   && double.IsFinite(valor);
		}

		public event PropertyChangedEventHandler? PropertyChanged;
		private void OnPropertyChanged([CallerMemberName] string? nombre = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
		}
	}
}