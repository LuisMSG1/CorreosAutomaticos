

string ? s_carpeta;
bool b_carpetaExiste;
bool b_carpetaVacia;
string [] s_archivos;
string s_extencionArchivo;
string s_archivo;
bool b_debuger=true;


Console.WriteLine("AutoMailer\nProyecto de automatización de correos\nVersión 0.1");

Console.WriteLine("Introduce la carpeta de trabajo");
if (b_debuger)
{
    s_carpeta="C:/Users/LUIS/Desktop/Luis/programas/Correos";
    
} else
{
    s_carpeta=Console.ReadLine();
}
b_carpetaVacia=string.IsNullOrWhiteSpace(s_carpeta);
if (b_carpetaVacia)
{
    Console.WriteLine("Necesitas colocar una ruta, adios");
    return;
}

b_carpetaExiste=Directory.Exists(s_carpeta);

if (!b_carpetaExiste)
{
    Console.WriteLine($"La carpeta: {s_carpeta} no existe, adios ");
    return;
}

Console.WriteLine($"Carpeta Indicada: {s_carpeta}");

s_archivos = Directory.GetFiles(s_carpeta);
int i=0;
foreach(string s_ruta in s_archivos )
{
    s_archivo=Path.GetExtension(s_ruta);
    if (s_archivo==".zip")
    {
        i++;
        Console.WriteLine($"Archivos .zip encontrados: {s_ruta}");
    }
    Console.WriteLine($"Se encontraron: {i} zips");
}

