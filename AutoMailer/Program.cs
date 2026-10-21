

using System.IO.Compression;

string ? s_archivo;
bool b_archivoExiste;
bool b_rutaVacia;
bool b_debuger=true;
string s_ext_archivo;
string ? s_ruta;
string s_zip_b="c9a58fda-6653-44b6-a98c-6c344239f572.zip";
string s_zip_m="VistaPrevia.zip";

Console.WriteLine("AutoMailer\nProyecto de automatización de correos\nVersión 0.1");

Console.WriteLine("Introduce la ruta de trabajo");
if (b_debuger)
{
    s_archivo=$"C:/Users/LUIS/Desktop/Luis/programas/CorreosAutomaticos/{s_zip_b}";
    
} else
{
    s_archivo=Console.ReadLine();
}
b_rutaVacia=string.IsNullOrWhiteSpace(s_archivo);
if (b_rutaVacia)
{
    Console.WriteLine("Necesitas colocar una ruta, adios");
    return;
}

b_archivoExiste=File.Exists(s_archivo);

if (!b_archivoExiste)
{
    Console.WriteLine($"El archivo: {s_archivo} no existe, adios ");
    return;
}

Console.WriteLine($"Ruta Indicada: {s_archivo}");

s_ext_archivo = Path.GetExtension(s_archivo);
s_ruta=s_archivo;
s_archivo =Path.GetFileName(s_archivo);

bool b_zip = string.Equals(s_ext_archivo,".zip",StringComparison.OrdinalIgnoreCase);
if (!b_zip)
{
    Console.WriteLine("No se encontre nigun .zip");
    return;
}
    
Console.WriteLine($"Archivos .zip encontrados: {s_archivo}");
try {
    using ZipArchive archivoZip= ZipFile.OpenRead(s_ruta);
    int i=0;
    foreach (ZipArchiveEntry entry in archivoZip.Entries)
    {
        Console.WriteLine($"Nombre archivo: {entry.FullName}");
        i++;
    }
    Console.WriteLine($"Numero de archivos: {i}");
    } catch (InvalidDataException)
    {
        Console.WriteLine($"Error zip que no puede caminar (invalido)");
        return;
    }



