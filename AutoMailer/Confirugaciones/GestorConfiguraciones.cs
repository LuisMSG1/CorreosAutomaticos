using System.Text.Json;

namespace AutoMailer.Configuracion;

public class GestorConfiguracion
{
    private readonly string _rutaConfiguracion;

    public GestorConfiguracion(string? rutaConfiguracion = null)
    {
        if (!string.IsNullOrWhiteSpace(rutaConfiguracion))
        {
            _rutaConfiguracion = Path.GetFullPath(rutaConfiguracion);
            return;
        }

        string carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AutoMailer");
        Directory.CreateDirectory(carpeta);
        _rutaConfiguracion = Path.Combine(carpeta, "config.usuario.json");
    }

    public ConfiguracionUsuario CargarUsuario()
    {
        if (!File.Exists(_rutaConfiguracion))
        {
            ConfiguracionUsuario usuarioInicial = new();
            GuardarUsuario(usuarioInicial);
            return usuarioInicial;
        }

        string json = File.ReadAllText(_rutaConfiguracion);
        ConfiguracionUsuario? usuario = JsonSerializer.Deserialize<ConfiguracionUsuario>(json);
        return usuario ?? throw new InvalidOperationException(
            "El JSON no contiene una configuración válida.");
    }

    public void GuardarUsuario(ConfiguracionUsuario usuario)
    {
        string json = JsonSerializer.Serialize(usuario, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_rutaConfiguracion, json);
    }
}
