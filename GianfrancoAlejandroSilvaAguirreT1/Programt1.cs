using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

public class Estudiante
{
    // Constante para la nota mínima aprobatoria (ajustable)
    private const double NotaMinimaAprobatoria = 3.0;

    public string Nombre { get; private set; }
    public List<double> Notas { get; private set; }
    public double Promedio { get; private set; }
    public string Estado { get; private set; }

    public Estudiante(string nombre, List<double> notas)
    {
        Nombre = nombre;
        Notas = notas;
        CalcularDatos();
    }

    private void CalcularDatos()
    {
        if (Notas == null || Notas.Count == 0)
        {
            Promedio = 0.0;
        }
        else
        {
            // Calcula la media aritmética de las notas
            Promedio = Notas.Average();
        }

        // Determina si aprueba o reprueba
        Estado = Promedio >= NotaMinimaAprobatoria ? "APROBADO" : "REPROBADO";
    }

    public void MostrarDetalles()
    {
        Console.WriteLine($"\n--- {Nombre} ---");
        Console.WriteLine($"Notas: {string.Join(", ", Notas)}");
        Console.WriteLine($"Promedio: {Promedio:F2}");
        Console.WriteLine($"Estado: {Estado}");
    }
}