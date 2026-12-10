var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);
var compras = new AreaCompras();
var panel = new PanelGerente();
var bitacora = new Bitacora();
var proveedor = new AvisoProveedorStock();
cemento.Suscribir(bitacora);
cemento.Suscribir(compras);
cemento.Suscribir(panel);
cemento.Vender(1);
cemento.Vender(3);
cemento.Suscribir(proveedor);
cemento.Desuscribir(panel);
cemento.Vender(1);

public class AreaCompras: ObservadorStock
{
    public void Actualizar(string producto, int stock)
        => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
}

public class PanelGerente: ObservadorStock
{
    public void Actualizar(string producto, int stock)
        => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
}

public class Bitacora: ObservadorStock
{
    public void Actualizar(string producto, int stock)
        => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} {producto} el stock restante es {stock}");
}

public class AvisoProveedorStock: ObservadorStock
{
    private readonly string correo = "proveedor@ejemplo.com";
    public void Actualizar(string producto, int stock)
    => Console.WriteLine($"[Proveedor] Correo a {correo}: quedan {stock} de {producto}. Solicitar reposición.");
}

public class Producto
{
  private readonly List<ObservadorStock> observadores =
    new List<ObservadorStock>();

    public void Suscribir(ObservadorStock observador)
    {
        observadores.Add(observador);
    }

    public void Desuscribir(ObservadorStock observador)
    {
        observadores.Remove(observador);
    }

    public string Nombre { get; }
    public int Stock { get; private set; }
    public int StockMinimo { get; }

    public Producto(string nombre, int stock, int stockMinimo)
    {
        Nombre = nombre;
        Stock = stock;
        StockMinimo = stockMinimo;
    }

    public void Vender(int cantidad)
    {
        Stock -= cantidad;
        if (Stock < StockMinimo)
        {
            foreach (ObservadorStock observador in observadores)
            {
                observador.Actualizar(Nombre, Stock);
            }
        }
    }
}
public interface ObservadorStock
{
    void Actualizar(string producto, int stock);
}