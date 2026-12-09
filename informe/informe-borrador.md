# Aplicación de patrones de diseño

Actividad 02 — Borrador parcial

Autor: [nombre y apellido pendientes]
Universidad Privada Domingo Savio
Carrera: Ingeniería de Sistemas
Asignatura: Programación IV
Docente: David Serrudo Terrazas
Fecha de entrega: [pendiente de confirmar]

Repositorio del estudiante: [enlace pendiente]

Documento en elaboración. Solo se documenta el caso 1.
No es una versión lista para entregar.

<!-- pagina -->
# Caso 1. La configuración de la farmacia

## Identificación del problema

En el código original, ventas, reportes y administración crean cada uno su propio objeto Configuracion. Por ello, se muestra tres veces el mensaje de lectura y el cambio de impuesto realizado por administración no se refleja en los otros módulos.

El problema es la duplicación de un estado que debe ser compartido: cada objeto conserva su propio impuesto. En la ejecución original, reportes muestra 13 % y una venta de 100 produce 113, aunque administración haya establecido 15 %.

## Patrón elegido y justificación

Se aplica Singleton para mantener una única instancia de Configuracion y ofrecer un acceso compartido. El constructor privado impide crear configuraciones desde otras clases. Un campo estático conserva el objeto y una propiedad pública permite obtenerlo.

No es necesario que administración acceda a ventas o reportes ni les envíe avisos. Los tres módulos consultan el mismo objeto. Observer resolvería una necesidad de notificación, no la duplicación de instancias que presenta este caso.

readonly impide reemplazar la referencia guardada tras su inicialización; no impide modificar las propiedades del objeto, como Impuesto.

<!-- pagina -->
# Caso 1. Código relevante

Transcripción del archivo Caso1/Program.cs al crear este borrador.

```csharp
var ventas = new ModuloVentas();
var reportes = new ModuloReportes();
var administracion = new ModuloAdministracion();

administracion.CambiarImpuesto(0.15m);

Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

public class Configuracion
{
    private static readonly Configuracion compartida =
        new Configuracion();
    public static Configuracion Compartida => compartida;
    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    private Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }
}
```

El salto de línea en la inicialización del campo solo adapta el código al ancho de la página.

<!-- pagina -->
# Caso 1. Código de los módulos

```csharp
public class ModuloVentas
{
    private static readonly Configuracion config =
        Configuracion.Compartida;

    public decimal TotalConImpuesto(decimal importe)
        => importe * (1 + config.Impuesto);
}

public class ModuloReportes
{
    private static readonly Configuracion config =
        Configuracion.Compartida;

    public string Encabezado()
        => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracion
{
    private static readonly Configuracion config =
        Configuracion.Compartida;

    public void CambiarImpuesto(decimal nuevo)
        => config.Impuesto = nuevo;
}
```

Se conserva el código actual del estudiante, incluidos los campos estáticos de los módulos. La instancia única se mantiene en Configuracion.

<!-- pagina -->
# Caso 1. Evidencia de funcionamiento

La siguiente salida fue proporcionada por el estudiante tras ejecutar la solución:

```text
dotnet run --project Caso1

Leyendo configuración del disco...
Sucursal Central - impuesto 15%
115.00
```

El mensaje aparece una sola vez. Reportes muestra el impuesto actualizado y ventas calcula 100 × (1 + 0.15) = 115. Esto demuestra el cambio solicitado en el material de apoyo.

Captura de pantalla: pendiente de incorporar el archivo de imagen. El bloque anterior es una transcripción, no una captura.

## Diagrama de clases

Pendiente: se elaborará con el estudiante a partir del código final.

## Secciones pendientes

Caso 2: problema, justificación, código, ejecución y diagrama.
Caso 3: problema, justificación, código, ejecución y diagrama.
Completar portada y enlace al repositorio.
Revisar presentación APA 7 antes de la entrega final.

<!-- pagina -->
# Referencias

technovahosting. (s. f.). Actividad 02 – Casos de implementación. GitHub.

https://github.com/technovahosting/2026-upds-ProgramacionIV-estudiantes/blob/main/material/Material%20de%20apoyo%20-%20Criterio%202/Actividad%2002%20-%20Casos%20de%20implementaci%C3%B3n.md

Fuente de los tres casos y sus requisitos. Las explicaciones de este borrador se refieren al caso 1 del material.
