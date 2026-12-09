using AutoMailer.Configuracion;
using AutoMailer.Correo;
using AutoMailer.Procesamiento;
using System.Text.Json;

Console.WriteLine($"{ConfiguracionGlobal.NombreAplicacion}\nProyecto de automatización de correos\nVersión {ConfiguracionGlobal.Version}");

string carpetaConfiguracion = Path.Combine(AppContext.BaseDirectory, "ConfiguracionDesarrollo");
string rutaUsuario = Path.Combine(carpetaConfiguracion, "configuracion.json");
string rutaEjecucion = Path.Combine(carpetaConfiguracion, "desarrollo.json");

GestorConfiguracion gestorConfiguracion = new(rutaUsuario);
ConfiguracionUsuario usuario;
ParametrosEjecucion parametros;
try
{
    usuario = gestorConfiguracion.CargarUsuario();
    string jsonEjecucion = File.ReadAllText(rutaEjecucion);
    parametros = JsonSerializer.Deserialize<ParametrosEjecucion>(jsonEjecucion)
        ?? throw new InvalidOperationException("El JSON de desarrollo está vacío o no es válido.");
}
catch (Exception ex) when (ex is IOException or JsonException or InvalidOperationException)
{
    Console.WriteLine($"No se pudo cargar la configuración: {ex.Message}");
    return;
}

ValidacionZip validador = new(parametros);
if (!validador.Validar())
{
    Console.WriteLine("No se pudo validar el ZIP.");
    return;
}

Console.WriteLine("ZIP validado.");

ExtractorZip extractor = new();
if (!extractor.Extraer(validador.RutaZip, validador.RaizAutorizada))
{
    Console.WriteLine("No se pudo extraer el ZIP.");
    return;
}

Console.WriteLine("ZIP extraído.");

RenombrarArchivo renombrador = new(usuario, parametros.FechaHora);
if (!renombrador.Renombrar(validador.RaizAutorizada))
{
    Console.WriteLine("No se pudieron renombrar los archivos.");
    return;
}

Console.WriteLine("Archivos renombrados.");

EnviarCorreo enviador = new();
if (!await enviador.EnviarAsync(usuario, validador.RaizAutorizada, parametros.FechaHora))
{
    Console.WriteLine("No se pudo completar el envio del correo.");
    return;
}
