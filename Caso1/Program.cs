var ventas = new ModuloVentas();
var reportes = new ModuloReportes();
var administracion = new ModuloAdministracion();

administracion.CambiarImpuesto(0.15m);

Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

public class Configuracion
{

    private static readonly Configuracion compartida = new Configuracion();
    public static Configuracion Compartida => compartida;
    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    private Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }
}

public class ModuloVentas
{
    private static readonly Configuracion config = Configuracion.Compartida;

    public decimal TotalConImpuesto(decimal importe) => importe * (1 + config.Impuesto);
}

public class ModuloReportes
{
    private static readonly Configuracion config = Configuracion.Compartida;

    public string Encabezado() => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracion
{
    private static readonly Configuracion config = Configuracion.Compartida;

    public void CambiarImpuesto(decimal nuevo) => config.Impuesto = nuevo;
}