using Dsw2026Ej5.Domain;

namespace Dsw2026Ej5.Views;

public class ConsoleView
{
    private static List<VehiculoViewModel> _vehiculos = Controlador.GetVehiculos();
    public static void DibujarMenu()
    {
        string? opcion = null;
        do
        {
            LimpiarPantalla();
            DibujarLinea();
            CentrarTexto("Menú Principal - Empresa de Transporte", out int _);
            DibujarLinea();
            Console.WriteLine("Elija una opción: \n");
            Console.WriteLine("1. Listar vehículos");
            Console.WriteLine("2. Agregar vehículo");
            Console.WriteLine("3. Salir");
            Console.WriteLine("\n");
            Console.WriteLine("Ingrese su opción: ");
            opcion = Console.ReadLine();
            if (opcion == "1")
            {
                Console.WriteLine("Listando vehículos...");
                ListarVehiculos();
            }
            else if (opcion == "2")
            {
                AgregarVehiculo();
            }
        }
        while (opcion != "3");
    }
    public static void CentrarTexto(string? texto, out int usado, int? ancho = null, bool salto = true)
    {
        texto ??= string.Empty;
        ancho ??= Console.WindowWidth;
        int largo = texto.Length;
        if (largo > ancho)
        {
            largo = ancho.Value;
            texto = texto.Substring(0, ancho.Value);
        }
        int espacios = (ancho.Value - largo) / 2;
        espacios = espacios % 2 == 0 ? espacios : espacios + 1;
        string fin = salto ? "\n" : string.Empty;
        string final = new string(' ', espacios) + texto + fin;
        Console.Write(final);
        usado = final.Length;
    }
    public static void LimpiarPantalla()
    {
        Console.Clear();
    }

    public static void DibujarLinea()
    {
        var with = Console.WindowWidth;
        for (int i = 0; i < with; i++)
        {
            Console.Write("-");
        }
    }
    private static void AgregarVehiculo()
    {
        LimpiarPantalla();
        DibujarLinea();
        CentrarTexto("Agregar Vehículo", out int _);
        DibujarLinea();

        Console.Write("Patente: ");
        string patente = Console.ReadLine() ?? "";

        Console.Write("Marca: ");
        string marca = Console.ReadLine() ?? "";

        Console.Write("Modelo: ");
        string modelo = Console.ReadLine() ?? "";

        Console.Write("Año: ");
        int anio = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Capacidad de Carga: ");
        double capacidadCarga = double.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Sucursales disponibles:");
        List<string> sucursales = Controlador.GetSucursales();
        for (int i = 0; i < sucursales.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {sucursales[i]}");
        }
        Console.Write("Elija sucursal (número): ");
        int indexSucursal = int.Parse(Console.ReadLine() ?? "1") - 1;
        string codigoSucursal = sucursales[indexSucursal].Split(" - ")[0];

        Console.WriteLine("Tipo de vehículo:");
        Console.WriteLine("1. Eléctrico");
        Console.WriteLine("2. Combustible");
        Console.Write("Elija tipo (número): ");
        string opcionTipo = Console.ReadLine() ?? "1";

        VehiculoTipo tipo;
        double kwhBase = 0, kmPorLitro = 0, litrosExtra = 0;

        if (opcionTipo == "1")
        {
            tipo = VehiculoTipo.Electrico;
            Console.Write("kWh Base: ");
            kwhBase = double.Parse(Console.ReadLine() ?? "0");
        }
        else
        {
            tipo = VehiculoTipo.Combustible;
            Console.Write("Km por litro: ");
            kmPorLitro = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Litros extra: ");
            litrosExtra = double.Parse(Console.ReadLine() ?? "0");
        }

        Controlador.AgregarVehiculo(tipo, patente, marca, modelo, anio,
            capacidadCarga, codigoSucursal, kwhBase, kmPorLitro, litrosExtra);

        _vehiculos = Controlador.GetVehiculos();
        Console.WriteLine("\nVehículo agregado correctamente!");
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadLine();
    }
    private static void ListarVehiculos()
    {
        LimpiarPantalla();
        string[] columnas = { "Patente", "Vehículo", "Tipo", "Cap. Carga", "Km/l", "Año", "L.Extra", "Kms a recorrer" };
        DibujarEncabezado(columnas);
        DibjuarDatos(columnas.Length);
        DibujarLinea();
        Console.Write("\n");
        Console.Write("\n");
        Console.WriteLine("Presione una tecla para calcular el total de consumos...");
        Console.ReadLine();
        Dictionary<string, double> vehiculos = new Dictionary<string, double>();
        foreach (VehiculoViewModel vehiculo in _vehiculos)
        {
            vehiculos.Add(vehiculo.GetPatente(), vehiculo.GetKmARecorrer());
        }
        (double, double) totalConsumos = Controlador.CalcularConsumos(vehiculos);
        DibujarLinea();
        Console.WriteLine($"Total consumo Vehículos Eléctricos: {totalConsumos.Item1} kWh");
        Console.WriteLine($"Total consumo Vehículos Combustible: {totalConsumos.Item2} Litros");
        DibujarLinea();
        Console.Write("\n");
        Console.Write("\n");
        Console.WriteLine("Presione una tecla para salir...");
        Console.ReadLine();
    }
    private static void DibujarEncabezado(params string[] columnas)
    {
        DibujarLinea();
        int ancho = Console.WindowWidth / columnas.Length;

        foreach (var columna in columnas)
        {
            Console.Write("|");
            CentrarTexto(columna, out int l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
        }
        Console.Write("\n");
        DibujarLinea();
    }
    private static void DibjuarDatos(int columnas)
    {
        int ancho = Console.WindowWidth / columnas;
        foreach (var vehiculo in _vehiculos)
        {
            Console.Write("|");
            CentrarTexto(vehiculo.GetPatente(), out int l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetVehiculo(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetTipo(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetCapacidadCarga().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetKmPorLitro().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetAnio().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetLitrosExtra().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.GetKmARecorrer().ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
        }
    }
}
