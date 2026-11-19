
using System.IO.Compression;

Console.WriteLine(
    "AutoMailer\nProyecto de automatización de correos\nVersión 0.1"
);

ProcesadorZip procesador = new ProcesadorZip();

if (procesador.ValidacionZip())
{
    procesador.ExtraccionZip();
}

public static class ConfiguracionGlobal
{
    public static bool b_debuger = true;

    public static string s_zip_b =
        "c9a58fda-6653-44b6-a98c-6c344239f572.zip";

    public static string s_zip_m = "VistaPrevia.zip";

    public static string s_fechaHora =
        DateTime.Now.ToString("yyyy_MM_dd_HHmmss");

    public static string s_idEjecucion =
        Guid.NewGuid().ToString("N");

    public static string s_rutaDestino = Path.Combine(
        "C:/Users/LUIS/Desktop/Luis/programas/CorreosAutomaticos",
        "Extraidos"
    );
}

public class ProcesadorZip
{
    private string? s_archivo;
    private string? s_ruta;
    private string? s_ext_archivo;
    private string? s_raizAutorizada;

    public bool ValidacionZip()
    {
        if (!ValidarRuta())
            return false;

        if (!BuscadorZip())
            return false;

        if (!VerificacionZip())
            return false;

        return true;
    }

    public bool ExtraccionZip()
    {
        if (string.IsNullOrWhiteSpace(s_ruta) ||
            string.IsNullOrWhiteSpace(s_raizAutorizada))
        {
            Console.WriteLine("No existe un ZIP validado para extraer.");
            return false;
        }

        try
        {
            using ZipArchive archivoZip = ZipFile.OpenRead(s_ruta);

            if (!RecorredorZip(archivoZip, s_raizAutorizada))
                return false;

            Directory.CreateDirectory(s_raizAutorizada);

            foreach (ZipArchiveEntry entry in archivoZip.Entries)
            {
                string s_nombreInterno = entry.FullName.Replace('\\', '/');

                string s_rutaCompleta = Path.GetFullPath(
                    Path.Combine(s_raizAutorizada, s_nombreInterno)
                );

                if (entry.FullName.EndsWith("/") ||
                    entry.FullName.EndsWith("\\"))
                {
                    Directory.CreateDirectory(s_rutaCompleta);
                }
                else
                {
                    string? s_directorio =
                        Path.GetDirectoryName(s_rutaCompleta);

                    if (s_directorio is not null)
                        Directory.CreateDirectory(s_directorio);

                    entry.ExtractToFile(s_rutaCompleta);
                }
            }

            Console.WriteLine(
                $"Extracción completada: {s_raizAutorizada}"
            );

            return true;
        }
        catch (InvalidDataException)
        {
            Console.WriteLine("Error: el archivo ZIP es inválido.");
            return false;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error de entrada/salida: {ex.Message}");
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Error de permisos: {ex.Message}");
            return false;
        }
    }

    private bool ValidarRuta()
    {
        Console.WriteLine("Introduce la ruta de trabajo");

        if (ConfiguracionGlobal.b_debuger)
        {
            s_archivo =
                $"C:/Users/LUIS/Desktop/Luis/programas/CorreosAutomaticos/{ConfiguracionGlobal.s_zip_b}";
        }
        else
        {
            s_archivo = Console.ReadLine();
        }

        if (string.IsNullOrWhiteSpace(s_archivo))
        {
            Console.WriteLine("Necesitas colocar una ruta.");
            return false;
        }

        if (!File.Exists(s_archivo))
        {
            Console.WriteLine($"El archivo no existe: {s_archivo}");
            return false;
        }

        s_archivo = Path.GetFullPath(s_archivo);

        Console.WriteLine($"Ruta indicada: {s_archivo}");

        return true;
    }

    private bool BuscadorZip()
    {
        s_ext_archivo = Path.GetExtension(s_archivo);

        if (!string.Equals(
            s_ext_archivo,
            ".zip",
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("El archivo indicado no es un ZIP.");
            return false;
        }

        s_ruta = s_archivo;

        Console.WriteLine(
            $"Archivo ZIP encontrado: {Path.GetFileName(s_archivo)}"
        );

        return true;
    }

    private bool VerificacionZip()
    {
        string s_nuevaCarpeta =
            $"{ConfiguracionGlobal.s_fechaHora}_{ConfiguracionGlobal.s_idEjecucion}";

        s_raizAutorizada = Path.GetFullPath(
            Path.Combine(
                ConfiguracionGlobal.s_rutaDestino,
                s_nuevaCarpeta
            )
        );

        try
        {
            using ZipArchive archivoZip = ZipFile.OpenRead(s_ruta!);

            if (!RecorredorZip(archivoZip, s_raizAutorizada))
                return false;

            int i = archivoZip.Entries.Count(
                entry => !entry.FullName.EndsWith("/") &&
                         !entry.FullName.EndsWith("\\")
            );

            Console.WriteLine($"Número de archivos: {i}");

            foreach (ZipArchiveEntry entry in archivoZip.Entries)
            {
                Console.WriteLine(entry.FullName);
            }

            return true;
        }
        catch (InvalidDataException)
        {
            Console.WriteLine("Error: el archivo ZIP es inválido.");
            return false;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error de entrada/salida: {ex.Message}");
            return false;
        }
    }

    private bool RecorredorZip(
        ZipArchive archivoZip,
        string s_raizAutorizada)
    {
        foreach (ZipArchiveEntry entry in archivoZip.Entries)
        {
            string s_nombreInterno =
                entry.FullName.Replace('\\', '/');

            if (string.IsNullOrWhiteSpace(s_nombreInterno))
            {
                Console.WriteLine(
                    "Error: el ZIP contiene una entrada sin nombre."
                );
                return false;
            }

            if (s_nombreInterno.Length >= 2 &&
                char.IsLetter(s_nombreInterno[0]) &&
                s_nombreInterno[1] == ':')
            {
                Console.WriteLine(
                    "Error: el ZIP contiene una ruta con prefijo de unidad."
                );
                return false;
            }

            if (Path.IsPathRooted(s_nombreInterno))
            {
                Console.WriteLine(
                    "Error: el ZIP contiene una ruta absoluta."
                );
                return false;
            }

            string s_rutaCompleta = Path.GetFullPath(
                Path.Combine(s_raizAutorizada, s_nombreInterno)
            );

            string s_rutaRelativa = Path.GetRelativePath(
                s_raizAutorizada,
                s_rutaCompleta
            );

            if (s_rutaRelativa == ".." ||
                s_rutaRelativa.StartsWith(
                    ".." + Path.DirectorySeparatorChar,
                    StringComparison.Ordinal) ||
                s_rutaRelativa.StartsWith(
                    ".." + Path.AltDirectorySeparatorChar,
                    StringComparison.Ordinal) ||
                Path.IsPathRooted(s_rutaRelativa))
            {
                Console.WriteLine(
                    "Error: la ruta intenta salir de la carpeta autorizada."
                );
                return false;
            }

            if (s_nombreInterno.EndsWith("/"))
            {
                Console.WriteLine($"Carpeta: {s_nombreInterno}");
            }
            else
            {
                Console.WriteLine($"Archivo: {s_nombreInterno}");
            }
        }

        return true;
    }
}
