using System.Diagnostics;
using System.IO.Compression;

var canales = new Dictionary<string, CanalAviso>
{
    {"correo", new CanalCorreo()},

    {"sms", new CanalSMS()},

    {"whatsapp", new CanalWhatsapp()},

    {"telegram", new CanalTelegram()}

};


var servicio = new ServicioCitas(canales);
servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");
servicio.ConfirmarCita("Andres Vargas", "AndresVG", "fax");





public interface CanalAviso
{
    void Enviar(string contacto, string mensaje);
}

public class CanalCorreo : CanalAviso
{
    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine("Conectando al servidor...");
        Console.WriteLine($"Correo a {contacto}: {mensaje}");
    }
}

public class CanalSMS: CanalAviso
{
    public void Enviar(string contacto, string mensaje)
    {

        string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
        Console.WriteLine("Conectando al servidor");
        Console.WriteLine($"sms a {contacto}: {corto}");
    }
}

public class CanalWhatsapp: CanalAviso
{
     public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine("Conectando al servidor");
        Console.WriteLine($"Whatsapp a +591{contacto}: {mensaje}");
    }
}

public class CanalTelegram: CanalAviso
{
    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine("Conectando al servidor...");
        Console.WriteLine($"Telegram a {contacto}: {mensaje}");

    }
}

   
    

public class ServicioCitas
{


    private void EnviarAviso(string contacto, string mensaje, string canal)
    {
        if (!canales.ContainsKey(canal))
        {
            Console.WriteLine($"Error: el canal '{canal}' no esta disponible");
            return;
        }
        canales[canal].Enviar(contacto, mensaje);

    }


    private readonly Dictionary<string, CanalAviso> canales;
    public ServicioCitas(Dictionary<string, CanalAviso> canales)
    {
        this.canales = canales;
    }




    public void ConfirmarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue confirmada.";
        EnviarAviso(contacto, mensaje, canal);
    }

    public void CancelarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue cancelada.";

       EnviarAviso(contacto, mensaje, canal);
    }
}