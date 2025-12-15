using System;
using System.Diagnostics; // Para el cronómetro
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // 1. PREPARACIÓN DE DATOS
        int cantidad = 10000000; // 10 Millones de datos
        int[] datos = new int[cantidad];
        Random rnd = new Random();

        Console.WriteLine($"Generando {cantidad} números aleatorios...");
        for (int i = 0; i < cantidad; i++)
        {
            datos[i] = rnd.Next(1, cantidad * 2);
        }

        // Elegimos un número que sabemos que está al final (o lo insertamos) para el peor caso
        int objetivo = -1; // Caso: No encontrado (el peor caso para búsqueda lineal)

        // --- ESCENARIO A: SIN ORDENAR (Búsqueda Lineal) ---
        Console.WriteLine("\n--- INICIO ESCENARIO A: Búsqueda Lineal (Datos Desordenados) ---");
        Stopwatch cronometro = Stopwatch.StartNew();

        bool encontrado = false;
        for (int i = 0; i < datos.Length; i++)
        {
            if (datos[i] == objetivo) { encontrado = true; break; }
        }

        cronometro.Stop();
        Console.WriteLine($"Resultado: {(encontrado ? "Encontrado" : "No encontrado")}");
        Console.WriteLine($"Tiempo transcurrido: {cronometro.ElapsedMilliseconds} ms");


        // --- ESCENARIO B: CON ORDENAMIENTO (Búsqueda Binaria) ---
        Console.WriteLine("\n--- INICIO ESCENARIO B: Ordenando y Búsqueda Binaria ---");

        // Paso 1: Ordenar (El costo de la inversión inicial)
        Console.WriteLine("Ordenando datos (esto toma tiempo, pero se hace una sola vez)...");
        Stopwatch cronoOrden = Stopwatch.StartNew();
        Array.Sort(datos); // Usa QuickSort/IntroSort internamente
        cronoOrden.Stop();
        Console.WriteLine($"Tiempo de ordenamiento: {cronoOrden.ElapsedMilliseconds} ms");

        // Paso 2: Buscar
        Console.WriteLine("Buscando con Búsqueda Binaria...");
        Stopwatch cronoBusqueda = Stopwatch.StartNew();

        int indice = Array.BinarySearch(datos, objetivo);

        cronoBusqueda.Stop();
        Console.WriteLine($"Resultado: {(indice >= 0 ? "Encontrado" : "No encontrado")}");
        // Usamos Ticks porque es TAN rápido que en ms a veces sale 0
        Console.WriteLine($"Tiempo de búsqueda: {cronoBusqueda.ElapsedTicks} Ticks (aprox {cronoBusqueda.Elapsed.TotalMilliseconds} ms)");
    }
}