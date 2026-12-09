using System.IO.Compression;
using AutoMailer.Configuracion;

namespace AutoMailer.Procesamiento;

public class ValidacionZip
{
    private readonly ParametrosEjecucion _parametros;

    public ValidacionZip(ParametrosEjecucion parametros)
    {
        _parametros = parametros;
    }

    public string RutaZip { get; private set; } = string.Empty;
    public string RaizAutorizada { get; private set; } = string.Empty;

    public bool Validar()
    {
        string? rutaIndicada = _parametros.RutaZip;
        if (string.IsNullOrWhiteSpace(rutaIndicada))
        {
            Console.WriteLine("Introduce la ruta del archivo ZIP:");
            rutaIndicada = Console.ReadLine();
        }

        if (string.IsNullOrWhiteSpace(rutaIndicada))
        {
            Console.WriteLine("Necesitas indicar una ruta.");
            return false;
        }

        try
        {
            RutaZip = Path.GetFullPath(rutaIndicada.Trim().Trim('"'));
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            Console.WriteLine($"La ruta indicada no es válida: {ex.Message}");
            return false;
        }

        if (!File.Exists(RutaZip))
        {
            Console.WriteLine($"El archivo no existe: {RutaZip}");
            return false;
        }

        if (!string.Equals(Path.GetExtension(RutaZip), ".zip", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("El archivo indicado no es un ZIP.");
            return false;
        }

        string destinoBase = string.IsNullOrWhiteSpace(_parametros.RutaDestino)
            ? Environment.CurrentDirectory
            : _parametros.RutaDestino;
        string carpetaEjecucion = $"{_parametros.FechaHora:yyyyMMdd_HHmmss}_{_parametros.IdEjecucion}";
        RaizAutorizada = Path.GetFullPath(Path.Combine(destinoBase, carpetaEjecucion));

        try
        {
            using ZipArchive archivoZip = ZipFile.OpenRead(RutaZip);
            foreach (ZipArchiveEntry entry in archivoZip.Entries)
            {
                if (!ValidarEntrada(entry, RaizAutorizada))
                    return false;
            }

            int archivos = archivoZip.Entries.Count(entry =>
                !entry.FullName.EndsWith('/') && !entry.FullName.EndsWith('\\'));
            Console.WriteLine($"Número de archivos: {archivos}");
            return true;
        }
        catch (InvalidDataException)
        {
            Console.WriteLine("Error: el archivo ZIP es inválido.");
            return false;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error al leer el ZIP: {ex.Message}");
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Error de permisos al leer el ZIP: {ex.Message}");
            return false;
        }
    }

    private static bool ValidarEntrada(ZipArchiveEntry entry, string raizAutorizada)
    {
        string nombreInterno = entry.FullName.Replace('\\', '/');
        if (string.IsNullOrWhiteSpace(nombreInterno) ||
            Path.IsPathRooted(nombreInterno) ||
            (nombreInterno.Length >= 2 && char.IsLetter(nombreInterno[0]) && nombreInterno[1] == ':'))
        {
            Console.WriteLine($"Error: ruta ZIP no válida: {entry.FullName}");
            return false;
        }

        string rutaCompleta = Path.GetFullPath(Path.Combine(raizAutorizada, nombreInterno));
        string relativa = Path.GetRelativePath(raizAutorizada, rutaCompleta);
        if (relativa == ".." ||
            relativa.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            relativa.StartsWith(".." + Path.AltDirectorySeparatorChar, StringComparison.Ordinal) ||
            Path.IsPathRooted(relativa))
        {
            Console.WriteLine($"Error: la ruta intenta salir de la carpeta autorizada: {entry.FullName}");
            return false;
        }

        return true;
    }
}
