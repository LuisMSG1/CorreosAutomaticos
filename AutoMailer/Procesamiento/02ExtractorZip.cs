using System;
using System.IO;
using System.IO.Compression;

namespace AutoMailer.Procesamiento;

public class ExtractorZip
{
    public bool Extraer(string rutaZip, string rutaDestino)
    {

        try
        {
            using ZipArchive archivoZip = ZipFile.OpenRead(rutaZip);

            Directory.CreateDirectory(rutaDestino);

            foreach (ZipArchiveEntry entry in archivoZip.Entries)
            {
                if (!ExtraerEntrada(entry, rutaDestino))
                {
                    return false;
                }
            }

            Console.WriteLine($"Extracción completada: {rutaDestino}");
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
        catch  (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Error de permisos: {ex.Message}");
            return false;
        }

    }

    private bool ExtraerEntrada(ZipArchiveEntry entry, string rutaDestino)
    {
    string nombreInterno = entry.FullName.Replace('\\', '/');

    string rutaCompleta = Path.GetFullPath(
        Path.Combine(rutaDestino, nombreInterno)
    );

    if (!ValidarRutaDestino(rutaDestino, rutaCompleta))
        return false;

    if (nombreInterno.EndsWith("/"))
    {
        Directory.CreateDirectory(rutaCompleta);
    }
    else
    {
        string? directorio = Path.GetDirectoryName(rutaCompleta);

        if (directorio is not null)
            Directory.CreateDirectory(directorio);

        entry.ExtractToFile(rutaCompleta);
    }

    return true;
    }

    private bool ValidarRutaDestino(string rutaDestino, string rutaCompleta)
    {
    string rutaRelativa = Path.GetRelativePath(
        Path.GetFullPath(rutaDestino),
        rutaCompleta
    );

    if (rutaRelativa == ".." ||
        rutaRelativa.StartsWith(
            ".." + Path.DirectorySeparatorChar,
            StringComparison.Ordinal) ||
        Path.IsPathRooted(rutaRelativa))
    {
        Console.WriteLine("Error: ruta fuera del destino autorizado.");
        return false;
    }

    return true;
    }
}