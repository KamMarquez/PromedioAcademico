using System;
using System.Collections.Generic;
using System.Text;

namespace PromedioAcademico.Models
{
	public class Promedio
	{
	 public double Calificacion1 { get; set; }
	 public double Calificacion2 { get; set; }
	 public double Calificacion3 { get; set; }

	 public double CalcularPromedio()
		{
			return (Calificacion1 + Calificacion2 + Calificacion3) / 3;
		}

	}
}
