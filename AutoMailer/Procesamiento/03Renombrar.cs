using AutoMailer.Configuracion;

namespace AutoMailer.Procesamiento;

public class RenombrarArchivo
{
    private readonly ConfiguracionUsuario _configuracion;
    private readonly DateTime _fecha;

    public RenombrarArchivo(ConfiguracionUsuario configuracion, DateTime? fecha = null)
    {
        _configuracion = configuracion ?? throw new ArgumentNullException(nameof(configuracion));
        _fecha = fecha ?? DateTime.Now;
    }

    public bool Renombrar(string rutaDestino)
    {
        if (!Directory.Exists(rutaDestino))
        {
            Console.WriteLine($"No existe la carpeta de extracción: {rutaDestino}");
            return false;
        }

        try
        {
            string[] archivos = Directory.GetFiles(rutaDestino, "*", SearchOption.AllDirectories);
            foreach (string archivo in archivos)
            {
                string nombreOriginal = Path.GetFileNameWithoutExtension(archivo);
                string extension = Path.GetExtension(archivo);
                bool esComplemento = nombreOriginal.Contains("COMPLEMENTO", StringComparison.OrdinalIgnoreCase);
                string plantilla = esComplemento ? _configuracion.ComplementoPago : _configuracion.FormatoFactura;
                string nuevoNombre = AplicarFormato(plantilla);
                string carpeta = Path.GetDirectoryName(archivo)!;
                string rutaNueva = ObtenerRutaDisponible(carpeta, nuevoNombre, extension, archivo);

                if (!string.Equals(archivo, rutaNueva, StringComparison.OrdinalIgnoreCase))
                {
                    File.Move(archivo, rutaNueva);
                    Console.WriteLine($"Renombrado: {Path.GetFileName(archivo)} -> {Path.GetFileName(rutaNueva)}");
                }
            }

            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Console.WriteLine($"No se pudieron renombrar los archivos: {ex.Message}");
            return false;
        }
    }

    private string AplicarFormato(string formato)
    {
        string mes = _fecha.ToString("MMMM", System.Globalization.CultureInfo.GetCultureInfo("es-MX"));
        string nombre = formato
            .Replace("{Nombre}", _configuracion.Nombre, StringComparison.OrdinalIgnoreCase)
            .Replace("{Apellido}", _configuracion.Apellido, StringComparison.OrdinalIgnoreCase)
            .Replace("{Mes}", mes, StringComparison.OrdinalIgnoreCase)
            .Replace("{Anio}", _fecha.Year.ToString(), StringComparison.OrdinalIgnoreCase);

        foreach (char caracter in Path.GetInvalidFileNameChars())
            nombre = nombre.Replace(caracter, '_');

        return nombre.Trim();
    }

    private static string ObtenerRutaDisponible(string carpeta, string nombre, string extension, string rutaOriginal)
    {
        string candidato = Path.Combine(carpeta, nombre + extension);
        if (string.Equals(candidato, rutaOriginal, StringComparison.OrdinalIgnoreCase) || !File.Exists(candidato))
            return candidato;

        for (int indice = 2; ; indice++)
        {
            candidato = Path.Combine(carpeta, $"{nombre} ({indice}){extension}");
            if (string.Equals(candidato, rutaOriginal, StringComparison.OrdinalIgnoreCase) || !File.Exists(candidato))
                return candidato;
        }
    }
}
